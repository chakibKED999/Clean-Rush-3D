using System;
using static CleanRush.M;
using static CleanRush.Canvas;

namespace CleanRush {
    public sealed partial class Game {
        void Hud() {
            if(Flash>0){
                uint c=0xff384300|(uint)(Flash*218);
                ui.Rect(0,0,w,h,c);
            }
            ui.Box(23,21,302,83,21,0x0a334bed);
            ui.Icon(0,65,62,55,Gold);ui.Icon(3,65,62,33,Ink);
            ui.Text(Area.Name,105,47,24,Cream,0,false,151);
            ui.Text(Count+"/"+Finds.Count,307,47,19+Clamp(Pop)*7,Gold,1,true);
            ui.Box(105,71,201,12,6,0x43617aff);
            if(Count>0)ui.Box(105,71,201*Joy,12,6,Mint);
            ui.Box(25,112,179,42,19,0x0a334be6);
            for(int j=0;j<5;j++)ui.Icon(1,51+j*31,133,29,j<Health?Coral:0x536e80ff);
            ui.Box(212,112,111,42,19,0x0a334be6);
            ui.Icon(7,234,133,22,Elapsed<=Area.Par?Mint:Gold);
            ui.Text(M.Clock(Elapsed),276,132,20,Cream);
            float rx=w-107,ry=106;
            ui.Icon(0,rx,ry,169,0x0d354eea);ui.Icon(0,rx,ry,155,0x256679e9);
            ui.Icon(19,rx,ry,80,0x7cd0d54d);
            if(Index==3)for(int j=-16;j<=16;j++)
                if(Math.Abs(Math.Abs(j)-8)>2)Radar(new V(0,j),0,0x3bdde4ab,15,false);
            foreach(var trap in Traps)Radar(trap.P,0,0xff9274ad,7,false);
            foreach(var t in Finds)if(!t.Taken){
                float d=(Player-t.P).Length;
                if(Revealed||d<10)Radar(t.P,0,Gold,9,Revealed);
                if(Revealed&&d>2.6f&&Stage.Project(t.P+V.Up*1.46f,w,h,out float px,out float py)){
                    if(py<160&&(px<337||px>w-199))continue;
                    ui.Icon(8,px,py,35,Deep);ui.Icon(8,px,py,28,Gold);
                    ui.Box(px-23,py-38,46,21,9,Ink);
                    ui.Text(Math.Round(d)+"m",px,py-28,15,Cream);
                }
            }
            foreach(var e in Enemies)Radar(e.P,0,e.Mood==Mood.Dizzy?Mint:Coral,e.Mood==Mood.Ready?14:10,false);
            if(Health<5)foreach(var p in Hearts)Radar(p,1,0xffabb8ff,14,true);
            ui.Icon(15,rx,ry,22,Cream);
            ui.Icon(19,cx,cy,Vacuum>0?36:24,0x10364cbf);
            ui.Icon(19,cx,cy,Vacuum>0?32:21,0xffffffe7);
            ui.Icon(0,cx,cy,5,SprayDelay>0?Mint:Cream);
            if(NoteTime>0){
                float size=ui.Width(Note,19,true)+45;
                ui.Box(cx-size/2,h-134,size,43,20,0x08304ad9);
                ui.Text(Note,cx,h-113,19,Foam,.5f,true);
            }
            ui.Box(24,h-75,202,54,19,0x0a334bed);
            ui.Icon(9,53,h-48,34,ScanDelay>0?Cream:Mint);
            ui.Text(ScanDelay>0?"Scan in "+Math.Ceiling(ScanDelay)+"s":"Scan litter",84,h-50,19,Cream,0,true);
            ui.Box(183,h-64,31,31,8,ScanDelay>0?Cream:Mint);
            ui.Text("E",198,h-49,18,Ink);
            ui.Box(w-188,h-70,165,47,18,0x0a334bd9);
            ui.Text(Save.Third?"3rd person":"1st person",w-167,h-48,18,Cream,0,true);
            ui.Box(w-66,h-62,31,31,8,Cream);ui.Text("V",w-51,h-47,18,Ink);
            if(Index==0&&Elapsed<28){
                ui.Box(cx-258,h-68,516,43,19,0x0a334bd9);
                ui.Text("WASD  Move     LMB  Vacuum     RMB  Spray     Space  Jump",cx,h-48,17,Cream,.5f,true,490);
            }
        }
        void Radar(V p,int icon,uint color,float size,bool edge) {
            V d=(p-Player)*3.15f;
            if(d.Length>69){if(!edge)return;d=d.Unit*69;}
            ui.Icon(icon,w-107+V.Dot(d,Ahead.Right),106-V.Dot(d,Ahead),size,color);
        }
    }
}

