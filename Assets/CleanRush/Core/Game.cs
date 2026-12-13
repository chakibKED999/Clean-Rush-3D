using System;
using System.Collections.Generic;
using static CleanRush.M;

namespace CleanRush {
    public sealed class Find {
        public V P;
        public string Model;
        public float Phase, Pull, Collected;
        public bool Taken;
    }
    public enum Mood { Roam, Follow, Ready, Rush, Recover, Dizzy }
    public sealed class Pest {
        public V P, Home, Direction;
        public float Timer, Yaw, Phase, Lift, Duration;
        public Mood Mood;
    }
    public sealed class Drop {
        public V P, Velocity;
        public float Life, Scale;
        public string Model;
        public bool Hostile;
    }
    public sealed partial class Game {
        public Page Page {get;private set;}
        public int Index {get;private set;}
        public Mission Area => Mission.Tour[Index];
        public Record Save;
        public readonly List<Find> Finds=new List<Find>();
        public readonly List<Pest> Enemies=new List<Pest>();
        public readonly List<Mark> Blocks=new List<Mark>(),Traps=new List<Mark>(),Springs=new List<Mark>(),Canopies=new List<Mark>();
        public readonly List<Drop> Drops=new List<Drop>();
        public readonly List<V> Hearts=new List<V>();
        public V Player {get;private set;}
        public float Yaw,Pitch,Stride,Speed,Height,Elapsed,ClockTime,Safe,Flash,ScanTime,ScanDelay,SprayDelay,Vacuum,Pop;
        public int Count,Health,Hits,Stars;
        public string Note="";
        public float NoteTime,Celebration,Wave;
        public V WaveOrigin;
        public bool NewBest,Quit;
        public Action<Cue> Play;
        public Action<Record> Persist;
        public Action<int,Pack> OnLevel;
        public Pad Keys=new Pad();
        public readonly Pack Cast;
        public Pack Map {get;private set;}
        readonly Func<string,byte[]> read;
        readonly Random random = new Random(401);
        float vertical,stepSound;
        V knock;
        Page previous;
        bool suppress;
        public Game(Func<string,byte[]> loader,Record progress) {
            read=loader;Save=progress;Cast=new Pack(read("Cast"));
            Index=-1;Load(0);Page=Page.Home;
        }
        public bool Title => Page==Page.Home || Page==Page.Route || (Page==Page.Guide && previous==Page.Home);
        public V Ahead => V.Forward(Yaw);
        public V Aim => Ahead*Cos(Pitch)+V.Up*Sin(Pitch);
        public bool Pool => Index==4 && Player.Z>=5 && Math.Abs(Player.X)<6;
        public bool Revealed => ScanTime>0 || Finds.Count-Count<=3;
        public float Joy => Finds.Count==0?0:(float)Count/Finds.Count;
        public string BestTime(int i) => Save.Best[i]>0?M.Clock(Save.Best[i]):"--:--";
        float Random(float min,float max) => min+(max-min)*(float)random.NextDouble();
        void Sound(Cue cue){if(!Save.Muted)Play?.Invoke(cue);}
        void Store(){Persist?.Invoke(Save);}
        void Say(string text,float t=2) {Note=text;NoteTime=t;}
        void Load(int i) {
            if(Index!=i){
                Index=i;Map=new Pack(read(Area.File));OnLevel?.Invoke(i,Map);
            }
            Blocks.Clear();Enemies.Clear();Traps.Clear();Finds.Clear();Drops.Clear();Hearts.Clear();Springs.Clear();Canopies.Clear();
            string[] types={"can","bottle","fries","bag","cup"};
            foreach(var m in Map.Marks) switch(m.Kind) {
                case "start":Player=m.P;break;
                case "trap":Traps.Add(m);break;
                case "block":Blocks.Add(m);break;
                case "mist":Springs.Add(m);break;
                case "canopy":Canopies.Add(m);break;
                case "heal":Hearts.Add(m.P);break;
                case "trash":Finds.Add(new Find{P=m.P,Model=types[(Finds.Count+i)%5],Phase=Finds.Count*1.72f});break;
                case "enemy":Enemies.Add(new Pest{P=m.P,Home=m.P,Yaw=Pi,Phase=Enemies.Count*1.72f});break;
            }
            Yaw=0;Pitch=-.17f;Height=vertical=Elapsed=Speed=Stride=Safe=ScanTime=ScanDelay=SprayDelay=Vacuum=Pop=Flash=NoteTime=Celebration=Wave=0;
            Health=5;Count=Hits=Stars=0;knock=default;NewBest=false;
            stepSound=0;suppress=true;
        }
        public void Begin(int i) {
            Load(i);Page=Page.Playing;
            Say(Area.Guide,3.6f);
        }
        public void Home(){Load(0);Page=Page.Home;}
        public void Pause(){if(Page==Page.Playing)Page=Page.Pause;}
        void Resume(){Page=Page.Playing;suppress=true;}
        void Guide(){previous=Page;Page=Page.Guide;}
        void ToggleSound(){Save.Muted=!Save.Muted;Store();Sound(Cue.Tap);}
        void View(){Save.Third=!Save.Third;Store();Sound(Cue.Tap);}
        void Next(){
            if(Index==5)Page=Page.Finale;
            else Begin(Index+1);
        }
        public void Tick(Pad pad,float dt) {
            Keys=pad;dt=Clamp(dt,0,.075f);ClockTime+=dt;
            if(Page==Page.Clear||Page==Page.Finale)Celebration+=dt;
            if(pad.Sound)ToggleSound();
            if(pad.Pause||pad.Back) {
                switch(Page) {
                    case Page.Playing: Pause();break;
                    case Page.Pause: Resume();break;
                    case Page.Guide: Page=previous;break;
                    case Page.Home:break;
                    default:Home();break;
                }
                return;
            }
            if(Page!=Page.Playing) {
                if(pad.Confirm){
                    Sound(Cue.Tap);
                    switch(Page){
                        case Page.Home:case Page.Route:Begin(Save.Next);break;
                        case Page.Guide:Page=previous;break;
                        case Page.Pause:Resume();break;
                        case Page.Clear:Next();break;
                        case Page.Lost:Begin(Index);break;
                        case Page.Finale:Home();break;
                    }
                }
                return;
            }
            if(pad.Camera)View();
            if(!suppress) {
                float sensitivity=.6f+.2f*Save.Sensitivity;
                Yaw=Delta(Yaw+pad.Turn*sensitivity);
                Pitch=Clamp(Pitch+pad.Tilt*sensitivity,-1.22f,1.18f);
            }
            if(!pad.Suck&&!pad.Spray)suppress=false;
            if(pad.Scan&&ScanDelay<=0){
                ScanTime=5;ScanDelay=9;Sound(Cue.Scan);Say("Litter scan",1.15f);
            }
            if(pad.Jump&&Height<.001f&&vertical<=0){vertical=6.4f;Sound(Cue.Hop);}
            int steps=Math.Max(1,(int)Math.Ceiling(dt*90));
            for(int j=0;j<steps&&Page==Page.Playing;j++) Step(dt/steps);
        }
        public bool Dry(V p,float r) {
            if(Math.Abs(p.X)>16.47f-r||Math.Abs(p.Z)>16.47f-r)return false;
            if(Index==3 && Math.Abs(p.X)<2.92f+r && Math.Abs(Math.Abs(p.Z)-8)>2.11f-r)return false;
            return true;
        }
        public bool Open(V p,float r) {
            if(!Dry(p,r))return false;
            foreach(var wall in Blocks)if((p-wall.P).Flat.Length<wall.Radius+r)return false;
            return true;
        }
        public bool Visible(V from,V to,float radius=.035f) {
            V d=(to-from).Flat;float ds=V.Dot(d,d);
            foreach(var wall in Blocks) {
                V diff=(wall.P-from).Flat;
                if((diff-d*Clamp(V.Dot(d,diff)/Math.Max(.0001f,ds))).Length<wall.Radius+radius)return false;
            }
            return true;
        }
        V Move(V p,V step,float r) {
            V q=p+step.Flat;
            for(int i=0;i<2;i++) {
                foreach(var b in Blocks){
                    V diff=(q-b.P).Flat;float d=diff.Length;
                    if(d<r+b.Radius)q=b.P.Flat+diff.Unit*(r+b.Radius+.0001f);
                }
            }
            if(Dry(q,r))return q;
            V a=new V(q.X,p.Z),b2=new V(p.X,q.Z);
            return Open(a,r)?a:Open(b2,r)?b2:p;
        }
        void Step(float dt) {
            Elapsed+=dt;Wave-=dt;NoteTime-=dt;Flash-=dt;Pop-=dt;Safe-=dt;ScanTime-=dt;ScanDelay-=dt;SprayDelay-=dt;stepSound-=dt;
            V dir=Ahead*Keys.Walk+Ahead.Right*Keys.Strafe;
            float pace=(Keys.Sprint?7.55f:4.9f)*(Pool?.66f:1);
            Speed=dir.Length>.01f?pace:0;Stride+=dt*Speed*2.26f;
            Player=Move(Player,(dir.Unit*pace+knock)*dt,.34f);
            knock=knock*(1-6*dt);
            vertical-=17.4f*dt;Height+=vertical*dt;
            if(Height<0){Height=vertical=0;}
            bool pulling=Keys.Suck&&!suppress;
            Vacuum=Clamp(Vacuum+(pulling?6:-8)*dt);
            if(pulling&&stepSound<=0){Sound(Cue.Pull);stepSound=.31f;}
            if(Keys.Spray&&!suppress&&SprayDelay<=0)Squirt();
            foreach(var t in Finds) {
                if(t.Taken)continue;
                V d=t.P-Player;float distance=d.Length;
                bool vacuum=pulling&&distance<7.4f&&V.Dot(d.Unit,Ahead)>.825f&&Visible(Player,t.P);
                t.Pull=Clamp(t.Pull+(vacuum?3.25f:-3)*dt);
                if((distance<1.22f&&Height<.9f)||t.Pull>=1) {
                    t.Taken=true;t.Collected=Elapsed;Count++;Pop=.34f;Sound(Cue.Pick);
                    Burst(t.P+V.Up*.7f,9,"gold");
                    if(Count==Finds.Count){Win();return;}
                    if(Count%3==0)CleanWave(t.P);
                    if(Count+1==Finds.Count)Say("One last piece! Follow the gold marker.");
                    else if(Count==1)Say("Nice! Hold left click to pull litter closer.");
                }
            }
            for(int j=Hearts.Count-1;j>=0;j--){
                if(Health==5||(Player-Hearts[j]).Length>1.23f)continue;
                Hearts.RemoveAt(j);Health++;Sound(Cue.Heal);Say("One heart restored",1.3f);
            }
            foreach(var t in Traps) {
                if((Player-t.P).Length<t.Radius&&Height<.425f)Hit(t.P,"Jump over the red traps!");
                if(Page==Page.Lost)return;
            }
            for(int k=0;k<Enemies.Count;k++){Advance(Enemies[k],dt);if(Page==Page.Lost)return;}
            for(int k=Drops.Count-1;k>=0;k--){
                Drop d=Drops[k];d.Life-=dt;d.P+=d.Velocity*dt;
                if(!d.Hostile)d.Velocity-=V.Up*dt*5.5f;
                if(d.Hostile&&(d.P-(Player+V.Up*(Height+.8f))).Length<.88f){
                    Hit(d.P,"Space goo! Keep moving.");d.Life=0;
                }
                if(d.Life<=0||d.P.Y<.025f)Drops.RemoveAt(k);
                if(Page==Page.Lost)return;
            }
        }
        void CleanWave(V center){
            WaveOrigin=center;Wave=.64f;
            int splashed=0;
            foreach(var enemy in Enemies){
                if((enemy.P-center).Length>8.5f)continue;
                enemy.Timer=3.65f;enemy.Lift=0;enemy.Mood=Mood.Dizzy;
                enemy.Direction=(enemy.P-center).Unit;
                Burst(enemy.P+V.Up*.87f,9,"splash");splashed++;
            }
            if(splashed>0){Sound(Cue.Stun);Say("Triple clean! Nearby pests are dizzy.");}
            else Say("Triple clean! Bubble wave!",1.4f);
        }
        void Hit(V origin,string reason) {
            if(Safe>0)return;
            Hits++;Health--;Safe=1.65f;Flash=.42f;knock=(Player-origin).Flat.Unit*8.2f;
            Sound(Cue.Ouch);Say(reason,1.68f);
            if(Health==0){Page=Page.Lost;Sound(Cue.Lost);}
        }
        void Win() {
            Stars=1+(Elapsed<=Area.Par?1:0)+(Hits==0?1:0);
            Save.Stars[Index]=Math.Max(Save.Stars[Index],Stars);
            NewBest=Save.Best[Index]==0||Elapsed<Save.Best[Index];
            if(NewBest)Save.Best[Index]=Elapsed;
            Page=Page.Clear;Celebration=0;Store();Sound(Cue.Clear);
        }
    }
}

