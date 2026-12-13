using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace CleanRush.Desktop {
    sealed class Window : Form {
        [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
        readonly HashSet<Keys> down=new HashSet<Keys>(),tap=new HashSet<Keys>();
        bool focused,locked,left,right,click;
        Rectangle last;
        Game game;
        Canvas canvas;
        OpenGL gl;
        static byte[] Read(string name) {
            using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name+".bytes")){
                if(s==null)throw new FileNotFoundException(name);
                using(var mem=new MemoryStream()){s.CopyTo(mem);return mem.ToArray();}
            }
        }
        protected override CreateParams CreateParams {
            get{var p=base.CreateParams;p.ClassStyle|=32;return p;}
        }
        protected override void OnPaintBackground(PaintEventArgs e){}
        protected override void OnPaint(PaintEventArgs e){}
        void Toggle(){
            if(FormBorderStyle!=FormBorderStyle.None){
                last=Bounds;WindowState=FormWindowState.Normal;
                var screen=Screen.FromControl(this);FormBorderStyle=FormBorderStyle.None;Bounds=screen.Bounds;
            } else {FormBorderStyle=FormBorderStyle.Sizable;Bounds=last;}
        }
        void Lock(bool state) {
            if(locked==state)return;
            locked=state;
            if(locked){Cursor.Hide();Cursor.Position=PointToScreen(new Point(ClientSize.Width/2,ClientSize.Height/2));}
            else {Cursor.Show();Cursor.Clip=Rectangle.Empty;}
        }
        public Window(bool capture) {
            Text="Clean Rush";BackColor=Color.FromArgb(18,56,75);StartPosition=FormStartPosition.CenterScreen;
            MinimumSize=new Size(820,510);AutoScaleMode=AutoScaleMode.None;
            int w=capture?1280:Math.Min(1600,Math.Min(Screen.PrimaryScreen.WorkingArea.Width-90,(Screen.PrimaryScreen.WorkingArea.Height-110)*16/9));
            ClientSize=new Size(w,w*9/16);
            game=new Game(Read,capture?new Record():ProfileStore.Load());canvas=new Canvas(Read("Metrics"));
            if(!capture)game.Persist=ProfileStore.Save;
            gl=new OpenGL(Handle,game,Read("Atlas"));
            KeyDown+=(s,e)=>{if(down.Add(e.KeyCode))tap.Add(e.KeyCode);};
            KeyUp+=(s,e)=>down.Remove(e.KeyCode);
            MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left)left=click=true;if(e.Button==MouseButtons.Right)right=true;};
            MouseUp+=(s,e)=>{if(e.Button==MouseButtons.Left)left=false;if(e.Button==MouseButtons.Right)right=false;};
            Activated+=(s,e)=>focused=true;
            Deactivate+=(s,e)=>{focused=false;Lock(false);down.Clear();tap.Clear();left=right=click=false;game.Pause();};
            FormClosing+=(s,e)=>Lock(false);
        }
        int Key(Keys key)=>down.Contains(key)?1:0;
        Pad Input(float dt) {
            var p=PointToClient(Cursor.Position);int w=ClientSize.Width,h=ClientSize.Height;
            var input=new Pad{MouseX=(float)p.X/w,MouseY=(float)p.Y/h,Click=click,Suck=left,Spray=right,
                Walk=Math.Max(Key(Keys.W),Key(Keys.Z))-Key(Keys.S),Strafe=Key(Keys.D)-Math.Max(Key(Keys.A),Key(Keys.Q)),
                Jump=tap.Contains(Keys.Space),Scan=tap.Contains(Keys.E),Camera=tap.Contains(Keys.V)||tap.Contains(Keys.C),
                Pause=tap.Contains(Keys.Escape),Confirm=tap.Contains(Keys.Enter),Sound=tap.Contains(Keys.M),
                Sprint=down.Contains(Keys.ShiftKey),Turn=(Key(Keys.Right)-Key(Keys.Left))*dt*2.3f,Tilt=(Key(Keys.Up)-Key(Keys.Down))*dt*1.6f};
            if(locked){
                input.Turn+=(p.X-w/2)*.00252f;input.Tilt-=(p.Y-h/2)*.00252f;
                Cursor.Clip=RectangleToScreen(ClientRectangle);
                Cursor.Position=PointToScreen(new Point(w/2,h/2));
            }
            if(tap.Contains(Keys.F11))Toggle();
            click=false;tap.Clear();return input;
        }
        void ShowFrame(string target=null) {
            int w=ClientSize.Width,h=ClientSize.Height;float a=(float)w/h;
            game.Compose(a);game.Interface(canvas,a);
            gl.Render(game.Stage,canvas,w,h,target);
        }
        void Loop(){
            using var audio=new Audio(game);
            Show();
            var timer=Stopwatch.StartNew();double previous=timer.Elapsed.TotalSeconds;
            while(!IsDisposed&&!game.Quit){
                Application.DoEvents();if(IsDisposed)break;
                if(!focused||WindowState==FormWindowState.Minimized){Thread.Sleep(44);previous=timer.Elapsed.TotalSeconds;continue;}
                double now=timer.Elapsed.TotalSeconds;
                float dt=(float)(now-previous);
                if(dt<.0082f){Thread.Sleep(1);continue;}
                previous=now;
                game.Tick(Input(Math.Min(dt,.075f)),dt);
                ShowFrame();game.Dispatch();audio.Pump(game.Save.Muted);Lock(game.Page==Page.Playing&&focused);
                Cursor=canvas.Pointing?Cursors.Hand:Cursors.Default;
            }
        }
        void Cards(string folder){
            Directory.CreateDirectory(folder);
            ClientSize=new Size(512,152);
            for(int i=0;i<Mission.Tour.Length;i++){
                game.Begin(i);game.Tick(new Pad(),.016f);
                game.Compose(512f/152);
                Frame f=game.Stage;
                f.Tool.Clear();
                f.Eye=i==3?new V(-5.4f,3.5f,-13.31f):i==2?new V(0,2.68f,-12.04f):new V(0,4.74f,-15.84f);
                f.Pitch=i==4?-.017f:i==2?-.023f:-.168f;f.Yaw=i==3?.492f:0;f.Fov=37;
                canvas.Begin(512f/152);
                gl.Render(f,canvas,512,152,Path.Combine(folder,game.Area.File+".png"));
            }
        }
        void CaptureFrames(string folder){
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder,"device.txt"),gl.Device);
            void Shot(string name){ShowFrame(Path.Combine(folder,name+".png"));}
            game.Tick(new Pad(),.02f);Shot("Menu");
            for(int i=0;i<6;i++){
                game.Begin(i);game.Save.Third=false;
                game.Tick(new Pad(),.02f);
                Shot(Mission.Tour[i].File);
                game.Save.Third=true;Shot(Mission.Tour[i].File+"-third");
            }
            game.Pause();Shot("Pause");
        }
        [STAThread]static int Main(string[] args){
            SetProcessDPIAware();
            bool capture=args.Length==2&&(args[0]=="--capture"||args[0]=="--cards");
            try {
                using(var window=new Window(capture)){
                    try{
                        if(!capture)window.Loop();
                        else if(args[0]=="--cards")window.Cards(args[1]);
                        else window.CaptureFrames(args[1]);
                    }
                    finally{window.Lock(false);window.gl.Dispose();}
                }
                return 0;
            } catch(Exception e) {
                if(capture)File.WriteAllText(Path.Combine(args[1],"error.txt"),e.ToString());
                else MessageBox.Show(e.Message,"Clean Rush");
                return 1;
            }
        }
    }
}

