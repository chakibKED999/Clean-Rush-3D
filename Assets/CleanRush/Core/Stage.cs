using System;
using System.Collections.Generic;
using static CleanRush.M;

namespace CleanRush {
    public struct Instance {
        public string Mesh;
        public V P,Rotation,Scale;
    }
    public class Frame {
        public V Eye,Forward,Right,Up;
        public float Yaw,Pitch,Fov;
        public uint Horizon,Zenith;
        public readonly List<Instance> Sky=new List<Instance>(100), World=new List<Instance>(260), Tool=new List<Instance>(5);
        public void Camera(V p,float yaw,float pitch,float fov,Mission area) {
            Eye=p;Yaw=yaw;Pitch=pitch;Fov=fov;
            Forward=V.Forward(yaw)*Cos(pitch)+V.Up*Sin(pitch);
            Right=V.Forward(yaw).Right;Up=V.Up*Cos(pitch)-V.Forward(yaw)*Sin(pitch);
            Horizon=area.Fog;Zenith=area.Sky;
            Sky.Clear();World.Clear();Tool.Clear();
        }
        public void Put(string mesh,V p,float scale=1,float yaw=0,float tilt=0,float roll=0,float stretch=1,List<Instance> pass=null) {
            (pass??World).Add(new Instance{Mesh=mesh,P=p,Rotation=new V(tilt,yaw,roll),Scale=new V(scale,scale*stretch,scale)});
        }
        public bool Project(V p,float w,float h,out float x,out float y) {
            var d=p-Eye;
            float depth=V.Dot(d,Forward);
            float zoom=h/(2*(float)Math.Tan(Fov*.5f/Deg)*Math.Max(.01f,depth));
            x=w*.5f+V.Dot(d,Right)*zoom;y=h*.5f-V.Dot(d,Up)*zoom;
            return depth>.1f&&x>18&&y>20&&x<w-18&&y<h-20;
        }
    }
    public sealed partial class Game {
        public readonly Frame Stage=new Frame();
        float boom=4.35f,boomTime=-1;
        public bool UnderBranches(V candidate) {
            foreach(var tree in Canopies){
                float height=candidate.Y-tree.P.Y;
                if(height<-.21f)continue;
                if((candidate-tree.P).Flat.Length<tree.Radius+.22f)return true;
            }
            return false;
        }
        static readonly string[] sparkles={"petal","splash","gold","foam"};
        public void Compose(float aspect) {
            var f=Stage;
            bool victory=Page==Page.Clear||Page==Page.Finale;
            float t=Title?ClockTime:Elapsed+(victory?Celebration:0);
            if(Title) {
                float menuFov=2*Deg*(float)Math.Atan(.4557f*Clamp(1.709f/aspect,1,2.5f));
                f.Camera(new V(.035f*Sin(t*.35f),1.31f,7.6f),0,.074f,menuFov,Area);
            } else if(victory) {
                float angle=Celebration*.19f;
                V pivot=new V(0,0,0);
                f.Camera(pivot-V.Forward(angle)*13.6f+V.Up*13.6f,angle,-.708f,73,Area);
            } else {
                float bob=Speed>0&&Height==0?.029f*Sin(Stride):0;
                V p=Player+V.Up*(Height+1.62f+bob);
                float look=Pitch;
                if(UnderBranches(p))p.Y=Math.Min(2.15f,p.Y);
                if(Save.Third) {
                    look=Clamp(Pitch-.17f,-1.29f,.24f);
                    V anchor=Player+V.Up*(Height+1.67f);
                    if(UnderBranches(anchor))anchor.Y=Math.Min(2.13f,anchor.Y);
                    V back=Ahead*(-Cos(look))+V.Up*(-Sin(look))+Ahead.Right*.223f;
                    float length=4.35f;
                    // Shorten the boom before it crosses a prop or city wall.
                    for(float d=.28f;d<length;d+=.11f) {
                        V candidate=anchor+back*d;
                        if(!Visible(anchor,candidate,.196f)||Math.Abs(candidate.X)>17.6f||Math.Abs(candidate.Z)>17.6f){length=Math.Max(.23f,d-.17f);break;}
                    }
                    float dt=Clamp(Elapsed-boomTime,0,.12f);
                    if(boomTime<0||Elapsed<boomTime)boom=length;
                    boomTime=Elapsed;
                    boom=Math.Min(length,boom+dt*5.2f);
                    // Under a roof or tree, lower the camera first so the hero keeps a readable size.
                    V side=boom>2.12f?Ahead.Right*Clamp(.87f-.223f*boom,0,.38f):default;
                    V arm=back*boom;
                    if(Visible(anchor,anchor+arm+side,.175f))arm+=side;
                    foreach(var tree in Canopies){
                        V axis=arm.Flat;
                        float pos=Clamp(V.Dot((tree.P-anchor).Flat,axis)/Math.Max(.01f,V.Dot(axis,axis)));
                        if((tree.P-anchor-axis*pos).Flat.Length<tree.Radius+.25f)
                            arm.Y=Math.Min(arm.Y,tree.P.Y-anchor.Y-.28f);
                    }
                    p=anchor+arm;
                }
                f.Camera(p,Yaw,look,Save.Third?65:72,Area);
            }
            Sky(t);
            f.Put("world",default);
            if(Index==0||Index==3||Index==4){
                for(int j=0;j<44;j++){
                    float x=Index==0?(j*71%47)-23:Index==3?2.48f*Sin(j*19.6f):5.72f*Sin(j*.723f);
                    float z=Index==0?17.74f+j*37%14:Index==3?18-((j*7.4f+t*1.58f)%36):6.2f+(j*1.27f)%8.5f;
                    float scale=.541f+.497f*Sin(t*2+j*2.487f);
                    f.Put("glint",new V(x,Index==4?.039f:-.17f,z),scale,Index==3?.16f:0);
                }
            }
            if(Title){
                float shift=Clamp(aspect/1.78f,.96f,1.28f);
                Hero(new V((.985f*shift-.195f),0,12.19f),Pi+.352f,1.301f,t,0,true);
                V pos=new V(2.011f*shift,0,11.708f);
                f.Put("shadow",pos+V.Up*.044f,.87f);
                Crab(pos+V.Up*(.045f+.043f*Sin(t*3.4f)),.703f,Pi+.684f,.059f*Sin(t*3.4f),1,t*4.2f,false);
                return;
            }
            foreach(var trap in Traps)f.Put("trap",trap.P+V.Up*.037f,1,t*.502f);
            foreach(var m in Springs) {
                for(int j=0;j<9;j++){
                    float u=(t*1.38f+j*.229f)%1;
                    var v=m.P+new V(Sin(247*j)*m.Radius*.51f,(1-u)*m.P.Y,-.035f);
                    f.Put("foam",v,.064f+(j%3)*.019f,stretch:5);
                }
                for(int j=0;j<12;j++) {
                    float u=(t*1.12f+j*.213f)%1;
                    f.Put("foam",m.P+new V(Sin(47*j)*m.Radius*.48f,Sin(u*Pi)*.947f,-u*1.026f),.121f*(1-u)+.032f);
                }
            }
            foreach(var item in Finds){
                if(item.Taken){
                    float age=Clamp((t-item.Collected)*2.05f);
                    string prize=Index==0?"starfish":Index==5||Index==3&&Math.Abs(item.P.X)<3?"chalk":"garden";
                    float lift=prize=="chalk"?.076f:.018f;
                    f.Put(prize,item.P+V.Up*lift,.945f*Ease(age)+.18f*Sin(age*Pi),item.Phase);
                    continue;
                }
                f.Put("grime",item.P+V.Up*.065f,.873f,item.Phase);
                float phase=item.Phase+t*2.8f;
                V point=item.P+V.Up*(.217f+.073f*Sin(phase));
                f.Put("shadow",item.P+V.Up*.069f,.396f);
                f.Put("ring",item.P+V.Up*.097f,.875f+.069f*Sin(phase),phase);
                if(item.Pull>0)point=V.Lerp(point,Player+V.Up*(Height+1.13f)+Ahead*.81f,Ease(item.Pull));
                f.Put(item.Model,point,1.084f-.502f*item.Pull,phase*.536f,-.1f,.15f*Sin(phase));
                for(int j=0;j<3;j++){
                    float a=phase+j*Tau/3;
                    f.Put("gold",point+V.Forward(a)*.43f+V.Up*(.58f+.227f*Sin(a*2)),.041f,0,0,0,1.6f);
                }
            }
            foreach(var h in Hearts){
                f.Put("heart",h+V.Up*(.488f+.109f*Sin(3*t)),1.18f,t*1.592f);
                f.Put("shadow",h+V.Up*.052f,.35f);
            }
            foreach(var e in Enemies){
                float beat=t*9+e.Phase;
                bool awake=e.Mood==Mood.Ready;
                bool dizzy=e.Mood==Mood.Dizzy;
                float hover=Index>=4?.633f+.216f*Sin(beat*.36f):.053f+.067f*Math.Abs(Sin(beat));
                float roll=awake?.159f*Sin(beat*3):.061f*Sin(beat);
                float stretch=awake?.768f:.99f+.044f*Cos(beat);
                V pos=e.P+V.Up*(hover+e.Lift);
                float spin=e.Mood==Mood.Rush&&Index==1?-e.Timer*15:0;
                f.Put("shadow",e.P+V.Up*.073f,.644f);
                if(Index==0)Crab(pos,1,e.Yaw,dizzy?.48f:roll,dizzy?.707f:stretch,beat,awake);
                else f.Put(Area.Foe,pos,1,e.Yaw,spin,dizzy?.516f:roll,dizzy?.691f:stretch);
                if(awake)f.Put("alert",pos+V.Up*1.889f,1.18f,t*4);
                if(dizzy)for(int j=0;j<6;j++)
                    f.Put(j%2==0?"splash":"foam",pos+V.Up*(1.192f+.17f*Sin(beat+j))+V.Forward(t*4+j*Tau/6)*.429f,.101f);
            }
            if(!victory)foreach(var d in Drops)f.Put(d.Model,d.P,d.Scale);
            if(Wave>0&&!victory) {
                float radius=(1-Wave/.64f)*8.5f;
                for(int j=0;j<46;j++){
                    V v=WaveOrigin+V.Forward(j*Tau/46)*radius;
                    f.Put(j%4==0?"foam":"splash",v+V.Up*(.389f+.22f*Sin(t*9+j)),.199f*Wave);
                }
            }
            if(victory) {
                Hero(Player,Yaw+Celebration*2,1.2f,t,0,true);
                for(int j=0;j<105;j++) {
                    float u=(Celebration*(.45f+.11f*(j%4))+.3253f*j)%1;
                    V p=new V((j*173%32)-16,(1-u)*15,(j*17%31)-15);
                    f.Put(sparkles[j%4],p,.087f+.067f*Sin(j),0,0,t*3,2.72f);
                }
                return;
            }
            if(ScanTime>4)for(int j=0;j<80;j++){
                var p=Player+V.Forward(Tau*j/80)*(5-ScanTime)*18;
                f.Put("splash",p+V.Up*.182f,.088f);
            }
            if(Save.Third) {
                if((f.Eye-Player).Flat.Length>2.12f)Hero(Player+V.Up*Height,Yaw,1,t,Speed,false);
            }
            if(!Save.Third||(f.Eye-Player).Flat.Length<=2.12f){
                float kick=Clamp(SprayDelay/.45f);
                V p=new V(.406f+Sin(Stride*.5f)*.013f,-.397f+.014f*Sin(Stride)+.012f*Sin(t*2),.732f-.119f*kick);
                f.Put("hoover",p,.69f,-.24f,.019f-.199f*kick,.046f*Sin(Stride*.5f),1,f.Tool);
                if(Vacuum>.02f)for(int j=0;j<10;j++){
                    float a=j*1.9f+10*t;float u=1-((t*2.4f+j*.1f)%1);
                    V v=V.Lerp(new V(.268f,-.328f,1.096f),new V(.04f,0,2.16f),u);
                    v+=new V(Cos(a),Sin(a),0)*(.074f+.177f*u);
                    f.Put("foam",v,.024f*Vacuum,pass:f.Tool);
                }
            }
        }
        void Crab(V center,float size,float yaw,float roll,float stretch,float t,bool attack) {
            Stage.Put("crab",center,size,yaw,0,roll,stretch);
            for(int i=-1;i<=1;i+=2){
                float x=i*.526f,y=.452f*stretch;
                V forward=V.Forward(yaw);
                V socket=forward.Right*(x*Cos(roll)-y*Sin(roll))+V.Up*(y*Cos(roll)+x*Sin(roll))+forward*.091f;
                float wave=attack?i*(.719f+.168f*Cos(2*t)):.312f*Sin(t+i*.55f);
                Stage.Put(i<0?"clawL":"clawR",center+socket*size,size,yaw,0,roll+wave);
            }
        }
        void Hero(V p,float yaw,float s,float t,float speed,bool pose) {
            var f=Stage;
            float beat=pose?0:Sin(Stride)*Math.Min(speed*.163f,1);
            float bounce=.028f*Sin(t*3)+.076f*Math.Abs(beat);
            V right=V.Forward(yaw).Right;
            f.Put("shadow",p.Flat+V.Up*.041f,.509f*s);
            f.Put("pip",p+V.Up*(bounce*s),s,yaw,.056f*Math.Abs(beat));
            V head=p+V.Up*((1.664f+bounce)*s);
            float a=yaw+(pose?.083f*Sin(t):0),b=pose?-.028f:-Pitch*.65f,c=pose?.136f+Sin(t*2)*.042f:.042f*beat;
            f.Put("head",head,s,a,b,c);
            V front=V.Forward(a);
            V eyes=front.Right*(-.03f*Sin(c))+V.Up*(.03f*Cos(c)*Cos(b)-.481f*Sin(b))+front*(.03f*Cos(c)*Sin(b)+.481f*Cos(b));
            f.Put("leds",head+eyes*s,s,a,b,c,Clamp(Math.Abs(t%3.8f-2.2f)*9,.12f,1));
            for(int j=-1;j<=1;j+=2)f.Put("boot",p+right*(.192f*j*s)+V.Up*((.607f+Math.Abs(beat)*.071f)*s),s,yaw,beat*j*.788f);
            f.Put("hoover",p+right*(.473f*s)+V.Forward(yaw)*(.431f*s)+V.Up*((.956f+bounce)*s),s*.704f,yaw-.168f,pose?.226f:-Pitch*.45f);
        }
        void Sky(float t) {
            var f=Stage;
            for(int j=0;j<15;j++){
                float a=j*2.4f+t*.005f;
                V center=f.Eye+V.Forward(a)*53+V.Up*(6+(j*31%15));
                for(int i=-2;i<=2;i++) {
                    float s=4.265f-.957f*Math.Abs(i);
                    f.Put("foam",center+V.Forward(a).Right*(i*2.975f),s,stretch:.61f,pass:f.Sky);
                }
            }
            if(Index!=5)for(int j=0;j<8;j++){
                float a=t*.127f+j*2.923f;
                f.Put("gull",V.Forward(a)*(17.6f+j*1.68f)+V.Up*(7.4f+Sin(t*1.69f+j)*.483f+j*.77f),.975f,a+Pi*.5f,0,.23f*Sin(t*2+j));
            }
        }
    }
}

