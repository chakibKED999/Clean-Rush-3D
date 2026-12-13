using System;
using static CleanRush.M;

namespace CleanRush {
    public sealed partial class Game {
        void Burst(V pos,int count,string kind) {
            for(int i=0;i<count;i++){
                V velocity=V.Forward(Random(0,Tau))*Random(.48f,2.52f)+V.Up*Random(.85f,3.82f);
                Drops.Add(new Drop{P=pos,Velocity=velocity,Model=kind,Life=Random(.26f,.71f),Scale=Random(.04f,.109f)});
            }
        }
        void Squirt(){
            SprayDelay=.45f;Sound(Cue.Spray);
            // Broad, forgiving spray. It also works with the camera pulled back.
            Pest target=null;float best=12;
            foreach(var e in Enemies) {
                V diff=e.P-Player;float distance=diff.Length;
                if(distance>10||!Visible(Player,e.P))continue;
                float aim=V.Dot(diff.Unit,Ahead);
                if(distance>1.95f&&(aim<.878f||Pitch>.73f||Pitch<-.99f))continue;
                float cost=distance+(1-aim)*6;
                if(cost<best){target=e;best=cost;}
            }
            V start=Player+V.Up*(Height+1.22f)+Ahead.Right*.24f+Ahead*.55f;
            V end=target==null?start+Aim*9:target.P+V.Up*(.65f+target.Lift);
            for(int i=0;i<13;i++) {
                V d=(end-start)*Random(2.55f,4.1f)+new V(Random(-1.34f,1.34f),Random(-.54f,1.66f),Random(-1.34f,1.34f));
                Drops.Add(new Drop{P=start,Velocity=d,Life=.32f,Model=i%3==0?"foam":"splash",Scale=Random(.068f,.17f)});
            }
            if(target==null)return;
            if(target.Mood!=Mood.Dizzy)Sound(Cue.Stun);
            target.Timer=3.65f;target.Mood=Mood.Dizzy;
            target.Direction=(target.P-Player).Unit;target.Lift=0;
            Burst(target.P+V.Up*.83f,12,"splash");
        }
        void Advance(Pest e,float dt) {
            e.Timer-=dt;
            V delta=Player-e.P;float dist=delta.Length;
            V toward=dist>.001f?delta.Unit:V.Forward(e.Yaw);
            bool ranged=Index==5;
            float aggro=ranged?11.3f:9.15f;
            float range=Index==0?3.45f:Index==1?4.9f:Index==2?5.3f:Index==3?5.5f:Index==4?3.8f:9f;
            if(e.Mood==Mood.Dizzy){
                if(e.Timer>3.22f)e.P=Move(e.P,e.Direction*((e.Timer-3.22f)*17*dt),.5f);
                if(e.Timer<=0)e.Mood=Mood.Roam;
                return;
            }
            if(e.Mood==Mood.Recover) {
                if(e.Timer<=0)e.Mood=Mood.Roam;
                return;
            }
            if(e.Mood==Mood.Ready) {
                if(e.Timer>0)return;
                if(ranged) {
                    var p=e.P+V.Up*1.008f;
                    Drops.Add(new Drop{P=p,Velocity=e.Direction*6.55f,Hostile=true,Life=1.64f,Model="goo",Scale=.303f});
                    e.Mood=Mood.Recover;e.Timer=2.38f;return;
                }
                e.Mood=Mood.Rush;e.Timer=e.Duration;
            }
            if(e.Mood==Mood.Rush) {
                float u=Clamp(1-e.Timer/e.Duration);
                e.Lift=Index==2?Sin(u*Pi)*1.34f:Index==4?Cos(u*Pi*.5f)*.56f:0;
                float pace=Index==3?11f:Index==1?9.5f:7.45f;
                e.P=Move(e.P,e.Direction*(pace*dt),.5f);
                if((e.P-Player).Length<1.057f&&Math.Abs(Height-e.Lift)<.86f) {
                    Hit(e.P,"Right click to give them a rinse!");e.Timer=0;
                }
                if(e.Timer<=0) {e.Mood=Mood.Recover;e.Timer=1.38f;e.Lift=0;}
                return;
            }
            if(dist>aggro||!Visible(e.P,Player,.24f)){
                e.Mood=Mood.Roam;
                V wander=e.Home+V.Forward(Elapsed*.65f+e.Phase)*1.56f-e.P;
                e.P=Move(e.P,wander.Unit*(Math.Min(1.56f,wander.Length)*dt),.5f);
                e.Yaw+=Delta(wander.Bearing-e.Yaw)*dt*2.3f;return;
            }
            e.Yaw+=Delta(toward.Bearing-e.Yaw)*dt*7.82f;
            if(dist<range) {
                e.Direction=toward;
                e.Mood=Mood.Ready;e.Timer=Index==0?.82f:Index==2?.72f:.63f;
                e.Duration=Index==2?Clamp(dist/7.45f,.286f,.73f):Index==3?.709f:.681f;
                Sound(Cue.Warn);return;
            }
            e.Mood=Mood.Follow;
            if(Index==0||Index==5)toward=(toward+toward.Right*Sin(Elapsed*4+e.Phase)*.923f).Unit;
            float speed=Index==0?1.89f:Index==2?2.49f:2.23f;
            e.P=Move(e.P,toward*(speed*dt),.5f);
        }
    }
}

