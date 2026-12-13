using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.IO;
using static CleanRush.M;

namespace CleanRush.Desktop {
    // Small compatibility-profile backend for Windows machines without Unity installed.
    unsafe class OpenGL : IDisposable {
        const string Lib="opengl32.dll";
        [StructLayout(LayoutKind.Sequential)]
        struct PixelFormatInfo {
            public ushort size,version;
            public uint flags;
            public byte pixelType,colorBits,redBits,redShift,greenBits,greenShift,blueBits,blueShift,alphaBits,alphaShift;
            public byte accumBits,aRed,aGreen,aBlue,aAlpha,depth,stencil,aux,layer,pad;
            public uint mask,visible,damage;
        }
        [DllImport("user32.dll")]static extern IntPtr GetDC(IntPtr wnd);
        [DllImport("user32.dll")]static extern int ReleaseDC(IntPtr wnd,IntPtr dc);
        [DllImport("gdi32.dll")]static extern int ChoosePixelFormat(IntPtr dc,ref PixelFormatInfo p);
        [DllImport("gdi32.dll")]static extern bool SetPixelFormat(IntPtr dc,int index,ref PixelFormatInfo p);
        [DllImport("gdi32.dll")]static extern bool SwapBuffers(IntPtr dc);
        [DllImport(Lib)]static extern IntPtr wglCreateContext(IntPtr dc);
        [DllImport(Lib,CharSet=CharSet.Ansi,ExactSpelling=true)]static extern IntPtr wglGetProcAddress(string proc);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        delegate int ChooseSamples(IntPtr dc,int[] attributes,IntPtr values,uint max,out int format,out uint count);
        // Windows requires an active context to obtain the multi-sample chooser.
        static int SmoothFormat(IntPtr target,ref PixelFormatInfo info){
            using(var probe=new System.Windows.Forms.Form()){
                IntPtr dc=GetDC(probe.Handle),rc=IntPtr.Zero;
                try {
                    int ix=ChoosePixelFormat(dc,ref info);
                    if(ix==0||!SetPixelFormat(dc,ix,ref info))return 0;
                    rc=wglCreateContext(dc);
                    if(rc==IntPtr.Zero||!wglMakeCurrent(dc,rc))return 0;
                    IntPtr address=wglGetProcAddress("wglChoosePixelFormatARB");
                    if(address.ToInt64()<=3)return 0;
                    var choose=Marshal.GetDelegateForFunctionPointer<ChooseSamples>(address);
                    foreach(int samples in new[]{4,2}) {
                        var keys=new[]{0x2001,1,0x2010,1,0x2011,1,0x2013,0x202B,0x2014,24,0x2022,24,0x2041,1,0x2042,samples,0};
                        if(choose(target,keys,IntPtr.Zero,1,out int id,out uint count)!=0&&count>0)return id;
                    }
                    return 0;
                } finally {
                    if(rc!=IntPtr.Zero){wglMakeCurrent(IntPtr.Zero,IntPtr.Zero);wglDeleteContext(rc);}
                    ReleaseDC(probe.Handle,dc);
                }
            }
        }
        [DllImport(Lib)]static extern bool wglMakeCurrent(IntPtr dc,IntPtr rc);
        [DllImport(Lib)]static extern bool wglDeleteContext(IntPtr rc);
        [DllImport(Lib)]static extern void glClear(uint flags);
        [DllImport(Lib)]static extern void glClearColor(float r,float g,float b,float a);
        [DllImport(Lib)]static extern void glViewport(int x,int y,int w,int h);
        [DllImport(Lib)]static extern void glEnable(uint cap);
        [DllImport(Lib)]static extern void glDisable(uint cap);
        [DllImport(Lib)]static extern void glMatrixMode(uint mode);
        [DllImport(Lib)]static extern void glLoadIdentity();
        [DllImport(Lib)]static extern void glPushMatrix();
        [DllImport(Lib)]static extern void glPopMatrix();
        [DllImport(Lib)]static extern void glTranslatef(float x,float y,float z);
        [DllImport(Lib)]static extern void glScalef(float x,float y,float z);
        [DllImport(Lib)]static extern void glRotatef(float a,float x,float y,float z);
        [DllImport(Lib)]static extern void glFrustum(double left,double right,double bottom,double top,double near,double far);
        [DllImport(Lib)]static extern void glOrtho(double left,double right,double bottom,double top,double near,double far);
        [DllImport(Lib)]static extern void glEnableClientState(uint cap);
        [DllImport(Lib)]static extern void glDisableClientState(uint cap);
        [DllImport(Lib)]static extern void glVertexPointer(int size,uint type,int stride,IntPtr ptr);
        [DllImport(Lib)]static extern void glColorPointer(int size,uint type,int stride,IntPtr ptr);
        [DllImport(Lib)]static extern void glDrawArrays(uint mode,int first,int count);
        [DllImport(Lib)]static extern uint glGenLists(int count);
        [DllImport(Lib)]static extern void glNewList(uint list,uint mode);
        [DllImport(Lib)]static extern void glEndList();
        [DllImport(Lib)]static extern void glCallList(uint list);
        [DllImport(Lib)]static extern void glDeleteLists(uint list,int count);
        [DllImport(Lib)]static extern void glBegin(uint primitive);
        [DllImport(Lib)]static extern void glEnd();
        [DllImport(Lib)]static extern void glVertex2f(float x,float y);
        [DllImport(Lib)]static extern void glColor4ub(byte r,byte g,byte b,byte a);
        [DllImport(Lib)]static extern void glTexCoord2f(float x,float y);
        [DllImport(Lib)]static extern void glBindTexture(uint target,uint id);
        [DllImport(Lib)]static extern void glTexParameteri(uint target,uint key,int value);
        [DllImport(Lib)]static extern void glTexImage2D(uint target,int level,int internalFormat,int width,int height,int border,uint format,uint type,IntPtr data);
        [DllImport(Lib)]static extern void glBlendFunc(uint source,uint dest);
        [DllImport(Lib)]static extern void glFogf(uint key,float f);
        [DllImport(Lib)]static extern void glFogfv(uint key,float[] p);
        [DllImport(Lib)]static extern void glReadPixels(int x,int y,int w,int h,uint format,uint type,IntPtr p);
        [DllImport(Lib)]static extern IntPtr glGetString(uint name);
        [DllImport(Lib)]static extern uint glGetError();
        [DllImport(Lib)]static extern void glDepthMask(byte enabled);
        const uint Texture=3553,Depth=2929,Blend=3042,Fog=2912,Quads=7;
        IntPtr win,dc,context;
        readonly Dictionary<string,uint> ids=new Dictionary<string,uint>();
        public string Device => Marshal.PtrToStringAnsi(glGetString(7937));
        public OpenGL(IntPtr window,Game game,byte[] atlas) {
            win=window;dc=GetDC(win);
            var info=new PixelFormatInfo{size=(ushort)sizeof(PixelFormatInfo),version=1,flags=37,colorBits=32,depth=24};
            int format=SmoothFormat(dc,ref info);
            if(format==0)format=ChoosePixelFormat(dc,ref info);
            if(format==0||!SetPixelFormat(dc,format,ref info))throw new Exception("No OpenGL pixel format.");
            context=wglCreateContext(dc);
            if(!wglMakeCurrent(dc,context))throw new Exception("Could not open the 3D display.");
            glBindTexture(Texture,1);
            glTexParameteri(Texture,10241,9729);glTexParameteri(Texture,10240,9729);
            using(var b=new Bitmap(new MemoryStream(atlas))){
                var bits=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
                glTexImage2D(Texture,0,6408,b.Width,b.Height,0,32993,5121,bits.Scan0);
                b.UnlockBits(bits);
            }
            glEnable(Blend);glBlendFunc(770,771);
            glFogf(2917,9729);glFogf(2915,14);glFogf(2916,63);
            Upload(game.Cast);Upload(game.Map);game.OnLevel=(i,map)=>Upload(map);
        }
        void Upload(Pack p) {
            foreach(var item in p.Geometry){
                if(ids.TryGetValue(item.Key,out uint old))glDeleteLists(old,1);
                uint id=glGenLists(1);ids[item.Key]=id;
                byte[] a=item.Value;
                if(item.Key=="shadow") for(int i=15;i<a.Length;i+=16)a[i]=65;
                fixed(byte* start=a){
                    glEnableClientState(32884);glEnableClientState(32886);
                    glVertexPointer(3,5126,16,(IntPtr)start);glColorPointer(4,5121,16,(IntPtr)(start+12));
                    glNewList(id,4864);glDrawArrays(4,0,a.Length/16);glEndList();
                    glDisableClientState(32884);glDisableClientState(32886);
                }
            }
        }
        public void Dispose(){
            wglMakeCurrent(IntPtr.Zero,IntPtr.Zero);wglDeleteContext(context);ReleaseDC(win,dc);
        }
        static void Color(uint c){glColor4ub((byte)(c>>24),(byte)(c>>16),(byte)(c>>8),(byte)c);}
        static void Vertex(float x,float y,float u,float v){glTexCoord2f(u,v);glVertex2f(x,y);}
        static void Flat(float w,float h) {
            glMatrixMode(5889);glLoadIdentity();glOrtho(0,w,h,0,-1,1);
            glMatrixMode(5888);glLoadIdentity();glDisable(Depth);
        }
        static void Perspective(float aspect,float fov) {
            glMatrixMode(5889);glLoadIdentity();
            double top=.045*Math.Tan(fov*.5/Deg);
            glFrustum(-aspect*top,aspect*top,-top,top,.045,165);
            glMatrixMode(5888);glLoadIdentity();glScalef(1,1,-1);glEnable(Depth);
        }
        void Draw(List<Instance> set) {
            foreach(var o in set) {
                glPushMatrix();glTranslatef(o.P.X,o.P.Y,o.P.Z);
                if(o.Rotation.Y!=0)glRotatef(o.Rotation.Y*Deg,0,1,0);
                if(o.Rotation.X!=0)glRotatef(o.Rotation.X*Deg,1,0,0);
                if(o.Rotation.Z!=0)glRotatef(o.Rotation.Z*Deg,0,0,1);
                glScalef(o.Scale.X,o.Scale.Y,o.Scale.Z);
                if(o.Mesh=="shadow")glDepthMask(0);
                glCallList(ids[o.Mesh]);
                if(o.Mesh=="shadow")glDepthMask(1);
                glPopMatrix();
            }
        }
        public void Render(Frame f,Canvas ui,int width,int height,string screenshot=null) {
            float aspect=(float)width/height;
            glViewport(0,0,width,height);glClearColor(.35f,.72f,.92f,1);glClear(16640);
            Flat(1,1);
            float horizon=Clamp(.57f+.93f*f.Pitch,.03f,1.58f);
            glBegin(Quads);
            Color((f.Zenith<<8)|255);glVertex2f(0,0);glVertex2f(1,0);
            Color((f.Horizon<<8)|255);glVertex2f(1,horizon);glVertex2f(0,horizon);
            glVertex2f(0,horizon);glVertex2f(1,horizon);glVertex2f(1,1);glVertex2f(0,1);glEnd();
            Perspective(aspect,f.Fov);
            glRotatef(f.Pitch*Deg,1,0,0);glRotatef(-f.Yaw*Deg,0,1,0);
            glTranslatef(-f.Eye.X,-f.Eye.Y,-f.Eye.Z);
            Draw(f.Sky);glClear(256);
            glFogfv(2918,new[]{(f.Horizon>>16)/255f,((f.Horizon>>8)&255)/255f,(f.Horizon&255)/255f,1});
            glEnable(Fog);Draw(f.World);glDisable(Fog);
            if(f.Tool.Count>0){glClear(256);Perspective(aspect,f.Fov);Draw(f.Tool);}
            Flat(ui.W,ui.H);glEnable(Texture);glBegin(Quads);
            foreach(var q in ui.Items){
                Color(q.Color);float x=q.X,y=q.Y,r=x+q.W,b=y+q.H;
                if(q.Angle==0) {
                    Vertex(x,y,q.U,q.V);Vertex(r,y,q.R,q.V);Vertex(r,b,q.R,q.B);Vertex(x,b,q.U,q.B);
                } else {
                    float co=Cos(q.Angle)*q.W*.5f,si=Sin(q.Angle)*q.H*.5f;x+=q.W*.5f;y+=q.H*.5f;
                    Vertex(x-co+si,y-si-co,q.U,q.V);Vertex(x+co+si,y+si-co,q.R,q.V);
                    Vertex(x+co-si,y+si+co,q.R,q.B);Vertex(x-co-si,y-si+co,q.U,q.B);
                }
            }
            glEnd();glDisable(Texture);
            if(screenshot!=null){
                uint error=glGetError();if(error!=0)throw new Exception("OpenGL "+error);
                using(var image=new Bitmap(width,height,PixelFormat.Format24bppRgb)) {
                    var data=image.LockBits(new Rectangle(0,0,width,height),ImageLockMode.WriteOnly,PixelFormat.Format24bppRgb);
                    glReadPixels(0,0,width,height,32992,5121,data.Scan0);image.UnlockBits(data);
                    image.RotateFlip(RotateFlipType.RotateNoneFlipY);image.Save(screenshot,ImageFormat.Png);
                }
            }
            SwapBuffers(dc);
        }
    }
}

