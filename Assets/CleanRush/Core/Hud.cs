using System;
using System.Collections.Generic;
using static CleanRush.M;

namespace CleanRush {
    public struct Quad {
        public float X,Y,W,H,U,V,R,B,Angle;
        public uint Color;
    }
    // All dimensions are in virtual pixels. Both renderers use the same atlas and hit areas.
    public sealed class Canvas {
        public const uint Ink=0x10364cff, Deep=0x08273eff, Cream=0xfffbedff, Gold=0xffdf45ff,
            Coral=0xff5554ff, Mint=0x52f1c4ff, Foam=0xe5ffffFF, Clear=0x00000000;
        public readonly List<Quad> Items=new List<Quad>(500);
        public float W,H,CX,CY;
        public bool Pointing;
        readonly float[] widths=new float[192];
        public Canvas(byte[] bytes) {Buffer.BlockCopy(bytes,0,widths,0,bytes.Length);}
        public void Begin(float aspect) {
            H=Math.Max(720,1040/aspect);W=H*aspect;CX=W*.5f;CY=H*.5f;Items.Clear();Pointing=false;
        }
        public void Sprite(float x,float y,float w,float h,float u,float v,float uw,float vh,uint color=0xffffffff,float angle=0){
            if(w<=0||h<=0)return;
            Items.Add(new Quad{X=x,Y=y,W=w,H=h,U=u/2048,V=v/2048,R=(u+uw)/2048,B=(v+vh)/2048,Color=color,Angle=angle});
        }
        public void Rect(float x,float y,float w,float h,uint c){Sprite(x,y,w,h,2011,811,1,1,c);}
        public void Box(float x,float y,float w,float h,float r,uint c){
            r=Math.Min(r,Math.Min(w,h)*.5f);
            Rect(x+r,y,w-2*r,h,c);
            Rect(x,y+r,r,h-2*r,c);Rect(x+w-r,y+r,r,h-2*r,c);
            Sprite(x,y,r,r,1,647,63,63,c);Sprite(x+w-r,y,r,r,64,647,63,63,c);
            Sprite(x,y+h-r,r,r,1,710,63,63,c);Sprite(x+w-r,y+h-r,r,r,64,710,63,63,c);
        }
        public void Icon(int i,float x,float y,float size,uint color,float angle=0){
            Sprite(x-size*.5f,y-size*.5f,size,size,i%12*132,i/12*132+646,128,128,color,angle);
        }
        public float Width(string s,float size,bool body=false) {
            float w=0;
            foreach(char ch in s) w+=widths[(body?96:0)+Math.Max(0,Math.Min(95,ch-32))];
            return w*size/55;
        }
        public void Text(string s,float x,float y,float size,uint c,float align=.5f,bool body=false,float max=10000) {
            float w=Width(s,size,body);
            if(w>max){size*=max/w;w=max;}
            x-=align*w;float k=size/55;
            foreach(char ch in s) {
                int j=Math.Max(0,Math.Min(95,ch-32))+(body?96:0);
                if(ch!=' ') Sprite(x-6*k,y-36*k,82*k,80*k,(j%24)*82,(j/24)*80,82,80,c);
                x+=widths[j]*k;
            }
        }
    }
    public sealed partial class Game {
        Canvas ui;
        float w,h,cx,cy,mx,my;
        Action click;
        bool Hover(float x,float y,float width,float height) {
            bool over=mx>=x&&my>=y&&mx<x+width&&my<y+height;
            if(over)ui.Pointing=true;
            return over;
        }
        public void Interface(Canvas canvas,float aspect) {
            ui=canvas;ui.Begin(aspect);w=ui.W;h=ui.H;cx=ui.CX;cy=ui.CY;
            mx=Keys.MouseX*w;my=Keys.MouseY*h;click=null;
            if(Page==Page.Playing)Hud();
            else if(Page==Page.Home)Main();
            else if(Page==Page.Clear&&Celebration<1.35f){
                ui.Box(cx-181,52,362,73,31,Canvas.Ink);
                ui.Text("AREA CLEAN!",cx,87,41,Canvas.Gold);
            }
            else {
                ui.Rect(0,0,w,h,0x06223e8c);
                if(Page==Page.Route)Route();
                else if(Page==Page.Guide)Instructions();
                else if(Page==Page.Pause)Break();
                else if(Page==Page.Finale)Finish();
                else Result();
            }
        }
        // Dispatch clicks after rendering. A button can replace the entire world.
        public void Dispatch(){
            if(Keys.Click&&click!=null){Sound(Cue.Tap);click();}
            click=null;
        }
        void Button(string label,float x,float y,float width,float height,Action action,int symbol=-1,bool bright=false,float font=26) {
            bool hot=Hover(x,y,width,height);
            if(hot){click=action;y-=3;}
            uint bg=bright?(hot?0xffef81ff:Canvas.Gold):(hot?0x227189ff:Canvas.Ink);
            uint fg=bright?Canvas.Ink:Canvas.Cream;
            ui.Box(x-3,y-3,width+6,height+10,20,Canvas.Deep);
            ui.Box(x,y,width,height,17,bg);
            if(symbol>=0) ui.Icon(symbol,x+height*.52f,y+height*.5f,height*.53f,fg);
            ui.Text(label,x+width*.5f+(symbol<0?0:12),y+height*.49f,font,fg,.5f,false,width-(symbol<0?20:height+12));
        }
        void Round(int icon,float x,float y,Action action) {
            bool hot=Hover(x-24,y-24,48,48);
            if(hot)click=action;
            ui.Icon(0,x,y+3,51,Canvas.Deep);ui.Icon(0,x,y,50,hot?0x236f83ff:Canvas.Ink);
            ui.Icon(icon,x,y,29,hot?Canvas.Gold:Canvas.Cream);
        }
        void Main() {
            float x=w*.245f,y=cy-318;
            float logo=M.Clamp(w/1190,.85f,1);
            ui.Sprite(x-227*logo,y+(1-logo)*290+3*Sin(ClockTime*2),454*logo,290*logo,0,924,1019,652);
            string label=Save.Total==0?"PLAY":Save.Stars[5]==0?"CONTINUE":"PLAY AGAIN";
            Button(label,x-143,y+321,286,65,()=>Begin(Save.Stars[5]==0?Save.Next:0),12,true,34);
            Button("MISSIONS",x-143,y+404,286,52,()=>Page=Page.Route,11);
            Button("HOW TO PLAY",x-143,y+474,286,52,Guide,-1,false,24);
            Round(Save.Muted?6:5,w-103,47,ToggleSound);
            Round(17,w-44,47,()=>Quit=true);
            if(Save.Total>0){
                ui.Box(x-68,y+549,136,33,16,0x0c344ce9);
                ui.Icon(2,x-40,y+565,21,Canvas.Gold);
                ui.Text(Save.Total+" / 18",x+12,y+565,19,Canvas.Cream,.5f,true);
            }
        }
        void Card(float width,float height,string title) {
            float x=cx-width*.5f,y=cy-height*.5f;
            ui.Box(x-3,y+4,width+6,height+5,32,Canvas.Deep);
            ui.Box(x,y,width,height,30,Canvas.Cream);
            ui.Text(title,cx,y+50,41,Canvas.Ink);
        }
        void Route() {
            Card(904,555,"CHOOSE A MISSION");
            for(int j=0;j<6;j++) {
                int i=j;float x=cx-413+j%3*282,y=cy-181+(j/3)*174;
                bool open=j<=Save.Next;
                bool hot=open&&Hover(x,y,262,155);
                if(hot)click=()=>Begin(i);
                if(hot)y-=3;
                ui.Box(x,y,262,155,14,open?hot?0x1b7284ff:Canvas.Ink:0xdce5e5ff);
                ui.Sprite(x+8,y+8,246,73,1152,924+166*j,512,152,open?0xffffffff:0x9cabbeaf);
                ui.Box(x+15,y+15,37,24,9,Canvas.Ink);
                ui.Text("0"+(j+1),x+33,y+27,17,Canvas.Cream);
                uint color=open?Canvas.Cream:0x496573ff;
                ui.Text(Mission.Tour[j].Name,x+131,y+103,25,color,.5f,false,236);
                if(!open){
                    ui.Icon(4,x+86,y+132,19,color);
                    ui.Text(Mission.Tour[j].File.ToUpperInvariant(),x+106,y+132,15,color,0,true);
                } else {
                    StarsRow(x+57,y+133,21,Save.Stars[j]);
                    ui.Text(Save.Best[j]==0?"Ready to clean":"Best   "+BestTime(j),x+178,y+132,16,Canvas.Mint,.5f,true);
                }
            }
            Button("BACK",cx-90,cy+184,180,48,Home,13);
        }
        void StarsRow(float x,float y,float size,int score){
            for(int j=0;j<3;j++)ui.Icon(2,x+(j-1)*size*1.21f,y+(j==1?-size*.131f:0),size,j<score?Canvas.Gold:0x5c798dff);
        }
        void Instructions(){
            Card(704,612,"HOW TO PLAY");
            ui.Text("Collect every piece of litter to unlock the next stop.",cx,cy-204,22,Canvas.Ink,.5f,true);
            string[] buttons={"WASD  /  ZQSD","Mouse","Hold left click","Right click","E","Space  /  Shift","V","Esc  /  M"};
            string[] tips={"Move and pick up nearby litter","Look around","Vacuum litter in front of you","Stun a troublemaker with water","Scan for missing litter","Jump over traps  /  Sprint","Switch first and third person","Pause  /  Toggle audio"};
            for(int j=0;j<8;j++){
                float y=cy-151+j*42;
                ui.Box(cx-285,y-16,176,33,10,0xd7efeaff);
                ui.Text(buttons[j],cx-197,y,19,Canvas.Ink);
                ui.Text(tips[j],cx-86,y,19,Canvas.Ink,0,true,382);
            }
            ui.Text("Every third pickup sends out a wave that stuns nearby pests.",cx,cy+192,19,Canvas.Ink,.5f,true);
            Button("GOT IT",cx-109,cy+221,218,51,()=>Page=previous,16,true);
        }
        void Break(){
            Card(474,540,"PAUSED");
            ui.Text(Area.Name+"   /   "+M.Clock(Elapsed),cx,cy-176,22,Canvas.Ink,.5f,true);
            Button("RESUME",cx-151,cy-133,302,53,Resume,12,true);
            Button("RETRY",cx-151,cy-63,302,46,()=>Begin(Index));
            Button("HOW TO PLAY",cx-151,cy-1,302,46,Guide);
            Button("MAIN MENU",cx-151,cy+61,302,46,Home);
            ui.Text("Look speed",cx-94,cy+152,18,Canvas.Ink,.5f,true);
            Button("-",cx-21,cy+136,39,32,()=>{Save.Sensitivity=Math.Max(0,Save.Sensitivity-1);Store();});
            ui.Text((Save.Sensitivity+1).ToString(),cx+47,cy+151,23,Canvas.Ink);
            Button("+",cx+75,cy+136,39,32,()=>{Save.Sensitivity=Math.Min(4,Save.Sensitivity+1);Store();});
            Round(Save.Muted?6:5,cx+180,cy+207,ToggleSound);
            ui.Text(Save.Third?"Third person":"First person",cx-10,cy+210,19,Canvas.Ink,.5f,true);
        }
        void Result(){
            bool won=Page==Page.Clear;
            Card(602,505,won?"AREA CLEAN!":"OUT OF HEARTS");
            ui.Text(Area.Name,cx,cy-150,26,Canvas.Ink);
            if(won){
                ui.Box(cx-130,cy-114,260,80,24,Canvas.Ink);
                StarsRow(cx,cy-71,57,Stars);
                ui.Text(Area.Win,cx,cy-4,21,Canvas.Ink,.5f,true,552);
                ui.Text((NewBest?"New best   ":"Time   ")+M.Clock(Elapsed)+"     /     Goal   "+M.Clock(Area.Par)+"     /     Hits   "+Hits,cx,cy+37,19,Canvas.Ink,.5f,true);
                Button(Index==5?"FINISH TOUR":"NEXT MISSION",cx-180,cy+76,360,55,Next,12,true);
            } else {
                ui.Icon(1,cx,cy-73,84,Canvas.Coral);
                ui.Text(Count+" / "+Finds.Count+" collected",cx,cy-1,26,Canvas.Ink);
                ui.Text("Look for floating hearts when you get hurt.",cx,cy+39,20,Canvas.Ink,.5f,true);
                Button("TRY AGAIN",cx-180,cy+76,360,55,()=>Begin(Index),12,true);
            }
            Button(won?"REPLAY":"MISSIONS",cx-180,cy+155,172,47,()=>{if(won)Begin(Index);else{Home();Page=Page.Route;}},-1,false,21);
            Button("MENU",cx+8,cy+155,172,47,Home,-1,false,21);
        }
        void Finish() {
            Card(650,505,"TOUR COMPLETE!");
            ui.Text("Six clean stops. One happy planet.",cx,cy-149,24,Canvas.Ink,.5f,true);
            ui.Box(cx-128,cy-100,256,89,22,Canvas.Ink);
            ui.Icon(2,cx-79,cy-56,58,Canvas.Gold);
            ui.Text(Save.Total+" / 18",cx+34,cy-57,40,Canvas.Cream);
            ui.Text(Save.Total==18?"Perfect tour! Even the crabs are impressed.":"Replay a mission to improve your time or dodge every hit.",cx,cy+38,20,Canvas.Ink,.5f,true);
            Button("MISSIONS",cx-136,cy+80,272,55,()=>{Home();Page=Page.Route;},11,true);
            Button("MAIN MENU",cx-136,cy+158,272,46,Home);
            for(int j=0;j<44;j++) {
                float x=(j*113)%((int)w);
                if(Math.Abs(x-cx)<345)continue;
                ui.Icon(10,x,(j*127+ClockTime*83)%h,13+j%15,j%2==0?Canvas.Mint:Canvas.Gold,ClockTime);
            }
        }
    }
}

