using System;
using System.IO;
using System.Collections.Generic;
using CleanRush;

class Check {
    const float dt=1f/60;
    static int passed;
    public static byte[] Read(string name)=>File.ReadAllBytes("Assets/CleanRush/Resources/"+name+".bytes");
    static void Assert(bool ok,string label){
        if(!ok)throw new Exception(label);
        passed++;
    }
    static void Run(Game g,Pad input,float seconds) {
        for(int i=0;i<seconds*60;i++)g.Tick(input,dt);
    }
    static void Click(Game g,Canvas c,int x,int y){
        g.Tick(new Pad{MouseX=x/1280f,MouseY=y/720f,Click=true},dt);g.Compose(16f/9);g.Interface(c,16f/9);g.Dispatch();
    }
    // Find paths on a half-metre grid. Tests drive Pad exactly like the player.
    static List<V> Path(Game g,V from,V to,bool avoid=true) {
        const int n=65;
        int Id(V p)=>(int)Math.Round(p.X*2)+32+n*((int)Math.Round(p.Z*2)+32);
        V Point(int i)=>new V((i%n-32)*.5f,(i/n-32)*.5f);
        int origin=Id(from);
        int[] trace=new int[n*n];
        var queue=new Queue<int>();queue.Enqueue(origin);trace[origin]=-1;
        while(queue.Count!=0){
            int cur=queue.Dequeue();V p=Point(cur);
            if((to-p).Length<.72f){
                var path=new List<V>();while(cur!=origin){path.Add(Point(cur));cur=trace[cur]-1;}
                path.Add(Point(origin));path.Reverse();return path;
            }
            foreach(int step in new[]{1,-1,n,-n,n+1,n-1,-n+1,-n-1}){
                int next=cur+step;
                if(next<0||next>=trace.Length||trace[next]!=0)continue;
                V b=Point(next);if((b-p).Length>1||!g.Open(b,.48f))continue;
                if(avoid&&g.Traps.Exists(t=>(t.P-b).Length<1.41f))continue;
                trace[next]=cur+1;queue.Enqueue(next);
            }
        }
        throw new Exception(g.Area.Name+" unreachable "+to+" from "+from);
    }
    static void Walk(Game g,V to,bool avoid=true,bool spray=true,bool sprint=true,int fps=60) {
        var route=Path(g,g.Player,to,avoid);
        int i=0;
        for(int j=0;j<fps*30&&i<route.Count&&g.Page==Page.Playing;j++) {
            V d=route[i]-g.Player;
            if(d.Length<.24f){i++;continue;}
            g.Tick(new Pad{Turn=M.Delta(d.Bearing-g.Yaw),Walk=1,Sprint=sprint,Spray=spray},1f/fps);
            if(!g.Open(g.Player,.333f))throw new Exception("Collision "+g.Area.Name+" "+g.Player);
        }
        Assert(g.Page==Page.Clear||(g.Player-to).Length<1.2f,"Navigation stuck "+to+" from "+g.Player);
    }
    static void Campaign(int fps) {
        var g=new Game(Read,new Record());int saves=0;
        g.Persist=r=>{saves++;Assert(Record.Decode(r.Encode()).Total==r.Total,"save round trip");};
        int items=0;
        g.Tick(new Pad{Confirm=true},dt);
        for(int level=0;level<6;level++){
            Assert(g.Index==level&&g.Page==Page.Playing,"Transition "+level);
            Assert(g.Open(g.Player,.34f),"Spawn blocked");g.Tick(new Pad(),dt);
            foreach(var item in g.Finds){
                Assert(g.Open(item.P,.07f),"Trash intersects a block "+level+" "+item.P);
                Assert(!g.Traps.Exists(a=>(item.P-a.P).Length<a.Radius+.1f),"On trap");
                Path(g,g.Player,item.P);
            }
            foreach(var h in g.Hearts)Path(g,g.Player,h);
            foreach(var e in g.Enemies)if(!g.Open(e.P,.5f))throw new Exception(g.Area.Name+" bad enemy spawn "+e.P);
            foreach(var item in g.Finds){
                if(!item.Taken)Walk(g,item.P,true,true,true,fps);
                Assert(item.Taken,"Not picked up "+item.P);items++;
                g.Compose(16f/9);
                foreach(var o in g.Stage.World)if(!g.Cast.Geometry.ContainsKey(o.Mesh)&&!g.Map.Geometry.ContainsKey(o.Mesh))throw new Exception(o.Mesh);
            }
            Assert(g.Page==Page.Clear&&g.Count==g.Finds.Count&&g.Health>0,"Win "+level);
            Console.WriteLine("{0} fps | {1,-17} {2,2} collected  {3,4:F1}s  {4} hits  {5} stars",fps,g.Area.Name,g.Count,g.Elapsed,g.Hits,g.Stars);
            g.Tick(new Pad{Confirm=true},dt);
        }
        Assert(g.Page==Page.Finale&&items==78&&saves==6,"Campaign totals");
        Assert(g.Save.Next==5,"Unlock state");
        g.Tick(new Pad{Confirm=true},dt);Assert(g.Page==Page.Home,"Finish");
        var save=Record.Decode(g.Save.Encode());
        Assert(save.Total>=12,"Score restore");
        g.Begin(0);g.Tick(new Pad(),dt);
        Run(g,new Pad(),60);
        Assert(g.Page==Page.Playing,"No hard timeout");
        foreach(var f in g.Finds)if(!f.Taken)Walk(g,f.P);
        Assert(g.Save.Best[0]==save.Best[0]&&g.Save.Stars[0]==save.Stars[0],"Best retained");
    }
    static void Basics(){
        var g=new Game(Read,new Record());var c=new Canvas(Read("Metrics"));
        Assert(g.Page==Page.Home&&!g.Save.Third&&g.Save.Total==0,"Entry");
        Click(g,c,302,459);Assert(g.Page==Page.Route,"Missions menu");
        Click(g,c,630,227);Assert(g.Page==Page.Route,"Locked area");
        Click(g,c,320,227);Assert(g.Page==Page.Playing,"Start button");
        g.Tick(new Pad(),dt);
        Run(g,new Pad{Suck=true},.45f);Assert(g.Count==1,"Vacuum");
        Run(g,new Pad{Suck=true},.6f);Assert(g.Count==1,"One pickup per object");
        g.Tick(new Pad{Camera=true,Scan=true},dt);g.Compose(16f/9);
        Assert(g.Save.Third&&g.ScanTime>4&&g.Stage.Tool.Count==0,"View and scan");
        g.Tick(new Pad{Pause=true},dt);float elapsed=g.Elapsed;
        Run(g,new Pad{Walk=1},1);Assert(g.Page==Page.Pause&&g.Elapsed==elapsed,"Pause");
        Click(g,c,635,384);Assert(g.Page==Page.Guide,"Help");
        g.Tick(new Pad{Pause=true},dt);Assert(g.Page==Page.Pause,"Return");
        g.Tick(new Pad{Pause=true},dt);Assert(g.Page==Page.Playing,"Resume");
        g.Tick(new Pad{Camera=true},dt);g.Compose(16f/9);Assert(!g.Save.Third&&g.Stage.Tool.Count>0,"First person");
        g.Begin(0);g.Tick(new Pad(),dt);
        Walk(g,g.Traps[0].P,false,false);
        Assert(g.Health==4&&g.Hits==1,"Trap damage");
        Run(g,new Pad(),.5f);Assert(g.Health==4,"Grace period");
        for(int k=0;k<10*60&&g.Page==Page.Playing;k++)g.Tick(new Pad{Turn=M.Delta((g.Traps[0].P-g.Player).Bearing-g.Yaw),Walk=1},dt);
        Assert(g.Page==Page.Lost&&g.Health==0,"Death");
        g.Tick(new Pad{Confirm=true},dt);Assert(g.Page==Page.Playing&&g.Health==5&&g.Count==0&&g.Hits==0,"Retry");
        g.Tick(new Pad(),dt);Walk(g,new V(-3,-8.2f),true,false);
        g.Tick(new Pad{Turn=M.Delta((g.Traps[0].P-g.Player).Bearing-g.Yaw),Jump=true,Walk=1,Sprint=true},dt);
        Run(g,new Pad{Walk=1,Sprint=true},.51f);Assert(g.Hits==0&&g.Height>0,"Jump across trap");
        g.Begin(3);g.Tick(new Pad(),dt);Run(g,new Pad{Strafe=1},1.55f);Assert(g.Player.X<-3,"Cannot walk through river");
        Assert(Record.Decode("invalid").Total==0,"Damaged save");
        Assert(g.Open(new V(0,8),.4f)&&!g.Dry(new V(0,1),.4f),"Bridge");
    }
    static void Enemies(){
        for(int i=0;i<6;i++){
            var g=new Game(Read,new Record());g.Begin(i);g.Tick(new Pad(),dt);
            var enemy=g.Enemies[0];
            // Isolate the first enemy for the deterministic warning and stun test.
            g.Enemies.RemoveRange(1,g.Enemies.Count-1);
            enemy.P=enemy.Home=g.Player+new V(0,2.1f);
            g.Tick(new Pad(),dt);Assert(enemy.Mood==Mood.Ready,"Telegraph "+i);
            Run(g,new Pad(),1.41f);
            Assert(g.Health==4,"Enemy did not damage "+i);
            g.Tick(new Pad{Spray=true,Turn=(enemy.P-g.Player).Bearing},dt);
            Assert(enemy.Mood==Mood.Dizzy&&g.SprayDelay>0,"Water stun "+i);
            Run(g,new Pad(),2);Assert(g.Health==4,"Stun duration");
            Run(g,new Pad(),2);Assert(enemy.Mood!=Mood.Dizzy,"Recovery");
        }
    }
    static void Feedback(){
        var g=new Game(Read,new Record());
        var bank=new Sounds();
        foreach(Cue cue in Enum.GetValues(typeof(Cue))){
            Assert(bank.Clips.ContainsKey(cue)&&Array.Exists(bank.Clips[cue],a=>Math.Abs(a)>.001f),"Missing sound "+cue);
            Assert(Array.TrueForAll(bank.Clips[cue],a=>Math.Abs(a)<=1),"Clipped cue");
        }
        Assert(bank.Music.Length>Sounds.Rate*10,"Music length");
        g.Begin(0);g.Tick(new Pad(),dt);
        g.Health=3;g.Hearts[0]=g.Player;
        g.Tick(new Pad(),dt);Assert(g.Health==4&&g.Hearts.Count==1,"Healing");
        for(int j=0;j<3;j++)g.Finds[j].P=g.Player;
        g.Enemies[0].P=g.Player+new V(2,2);g.Tick(new Pad(),dt);
        Assert(g.Count==3&&g.Wave>0&&g.Enemies[0].Mood==Mood.Dizzy,"Three-item wave");
        g.Compose(16f/9);
        Assert(g.Stage.World.FindAll(o=>o.Mesh=="starfish").Count==3,"Restored beach");
        g.Tick(new Pad{Scan=true},dt);Run(g,new Pad(),5.4f);
        Assert(!g.Revealed&&g.ScanDelay>0,"Scanner duration");
        g.Tick(new Pad{Scan=true},dt);Assert(!g.Revealed,"Scan respects cooldown");
        Run(g,new Pad(),4);g.Tick(new Pad{Scan=true},dt);Assert(g.Revealed,"Scan ready");
        g.Tick(new Pad{Camera=true,Sound=true},dt);var p=Record.Decode(g.Save.Encode());
        Assert(p.Third&&p.Muted,"Preferences retained");
        g.Begin(3);g.Tick(new Pad(),dt);
        for(int k=0;k<310;k++){
            g.Tick(new Pad{Walk=k<61||k>=125?1:0,Turn=k>=61&&k<125?M.Pi/128:0},dt);
            g.Compose(16f/9);
            Assert(!g.UnderBranches(g.Stage.Eye),"Camera enters foliage");
            Assert(g.Visible(g.Player,g.Stage.Eye,.07f),"Blocked view at bridge");
        }
        Assert(g.Player.X>3,"Completed bridge crossing");
        foreach(float aspect in new[]{4f/3,16f/9,21f/9}){
            var c=new Canvas(Read("Metrics"));
            g.Home();g.Tick(new Pad(),dt);g.Compose(aspect);g.Interface(c,aspect);
            foreach(var q in c.Items)Assert(q.X>=-1&&q.X+q.W<=c.W+1&&q.Y>=-1&&q.Y+q.H<=c.H+1,"Menu clipped");
        }
    }
    static int Main(){
        try{Basics();Enemies();Feedback();Campaign(60);Campaign(30);Campaign(144);Console.WriteLine("PASS - "+passed+" checks");return 0;}
        catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}

