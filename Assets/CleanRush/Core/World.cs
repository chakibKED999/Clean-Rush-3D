using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace CleanRush {
    // World space is right, up, forward. All simulation angles are radians.
    public struct V {
        public float X, Y, Z;
        public V(float x, float y, float z) { X=x; Y=y; Z=z; }
        public V(float x, float z):this(x,0,z){}
        public static readonly V Up=new V(0,1,0);
        public float Length => (float)Math.Sqrt(X*X+Y*Y+Z*Z);
        public V Flat => new V(X,Z);
        public V Unit {get {float l=Length;return l>.0001f?this*(1/l):default;}}
        public V Right => new V(Z,-X);
        public float Bearing => (float)Math.Atan2(X,Z);
        public static V Forward(float a) => new V(M.Sin(a),M.Cos(a));
        public static float Dot(V a,V b) => a.X*b.X+a.Y*b.Y+a.Z*b.Z;
        public static V operator +(V a,V b) => new V(a.X+b.X,a.Y+b.Y,a.Z+b.Z);
        public static V operator -(V a,V b) => new V(a.X-b.X,a.Y-b.Y,a.Z-b.Z);
        public static V operator *(V a,float b) => new V(a.X*b,a.Y*b,a.Z*b);
        public static V Lerp(V a,V b,float t) => a+(b-a)*t;
        public override string ToString() => $"({X:F1}, {Y:F1}, {Z:F1})";
    }

    public static class M {
        public const float Pi = (float)Math.PI, Tau=Pi*2, Deg=180/Pi;
        public static float Sin(float t) => (float)Math.Sin(t);
        public static float Cos(float t) => (float)Math.Cos(t);
        public static float Clamp(float a,float lo=0,float hi=1) => Math.Max(lo,Math.Min(hi,a));
        public static float Delta(float angle) => (float)Math.Atan2(Sin(angle),Cos(angle));
        public static float Ease(float a) => a*a*(3-2*a);
        public static string Clock(float t) => ((int)t/60).ToString("00")+":"+((int)t%60).ToString("00");
    }

    public class Mission {
        public readonly string File,Name,Foe,Guide,Win;
        public readonly int Par;
        public readonly uint Sky,Fog;
        Mission(string file,string name,string foe,string guide,string win,int par,uint sky,uint fog) {
            File=file;Name=name;Foe=foe;Guide=guide;Win=win;Par=par;Sky=sky;Fog=fog;
        }
        public static readonly Mission[] Tour={
            new Mission("Beach","Pinch Point","crab","Crabs shuffle before they charge.","The crabs have filed a claw-plaint.",55,0x259feb,0xb1f1fb),
            new Mission("Forest","Acorn Acres","nut","Dodge the rolling acorns.","No nuts were cracked in the process.",70,0x43bdfa,0xfff4c2),
            new Mission("Jungle","Hopscotch Ruins","frog","Frogs leap to where you were. Keep moving!","The frogs have hopped off in a huff.",80,0x26bbcf,0xccffcc),
            new Mission("River","Quackwater","quack","Cross at the bridges. Ducks race in a straight line.","The ducks are back to floating in formation.",95,0x389ff6,0xa5f1ff),
            new Mission("Falls","Fizzy Falls","puff","Dodge the storm puffs. The pool slows you down.","Clear skies. A slight chance of confetti.",100,0x527ff3,0xdaedff),
            new Mission("City","Orbit Plaza","alien","Watch for purple goo from the saucers.","Earth is clean. Next stop, the moon?",110,0x805ee7,0xffbfa5)
        };
    }
    public struct Mark {
        public string Kind;
        public V P;
        public float Radius;
    }
    public class Pack {
        public readonly Dictionary<string,byte[]> Geometry = new Dictionary<string,byte[]>();
        public readonly List<Mark> Marks = new List<Mark>();
        public Pack(byte[] bytes) {
            using(var f=new BinaryReader(new GZipStream(new MemoryStream(bytes),CompressionMode.Decompress))) {
                if(new string(f.ReadChars(4))!="CR03")throw new InvalidDataException("Re-export the Blender pack.");
                int points=f.ReadInt32();
                for(int i=0;i<points;i++) {
                    string kind=f.ReadString();
                    float x=f.ReadSingle(),z=f.ReadSingle(),r=f.ReadSingle(),y=f.ReadSingle();
                    Marks.Add(new Mark{Kind=kind,P=new V(x,y,z),Radius=r});
                }
                int count=f.ReadInt32();
                for(int i=0;i<count;i++) {
                    string id=f.ReadString();int n=f.ReadInt32();
                    var data=f.ReadBytes(n*16);
                    if(data.Length!=n*16||n%3!=0) throw new InvalidDataException(id);
                    Geometry.Add(id,data);
                }
            }
        }
    }
    public class Pad {
        public float Walk, Strafe, Turn, Tilt, MouseX, MouseY;
        public bool Suck,Spray,Jump,Sprint,Scan,Camera,Pause,Confirm,Click,Back,Sound;
    }
    public enum Page { Home, Route, Guide, Playing, Pause, Clear, Lost, Finale }
    public enum Cue { Tap, Pick, Scan, Spray, Stun, Warn, Ouch, Heal, Hop, Clear, Lost, Pull }
    // Windows and Unity players share a local save. Test runs supply an in-memory Record.
    public static class ProfileStore {
        static readonly string FileName=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"CleanRush","profile.txt");
        public static Record Load() {
            try {if(File.Exists(FileName))return Record.Decode(File.ReadAllText(FileName));}
            catch(IOException){}catch(UnauthorizedAccessException){}
            return new Record();
        }
        public static void Save(Record save){
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(FileName));
                string temp=FileName+".tmp";
                File.WriteAllText(temp,save.Encode());
                if(File.Exists(FileName))File.Replace(temp,FileName,null);
                else File.Move(temp,FileName);
            } catch(IOException e) {System.Diagnostics.Debug.WriteLine(e.Message);}
              catch(UnauthorizedAccessException e){System.Diagnostics.Debug.WriteLine(e.Message);}
        }
    }
    public class Record {
        public int[] Stars = new int[6];
        public float[] Best = new float[6];
        public bool Third,Muted;
        public int Sensitivity=2;
        public int Next {
            get {for(int i=0;i<6;i++) if(Stars[i]==0)return i;return 5;}
        }
        public int Total {get {int n=0;foreach(int i in Stars)n+=i;return n;}}
        public string Encode() {
            using(var b=new MemoryStream())
            using(var w=new BinaryWriter(b)) {
                w.Write(1);w.Write(Third);w.Write(Muted);w.Write(Sensitivity);
                for(int i=0;i<6;i++){w.Write(Stars[i]);w.Write(Best[i]);}
                return Convert.ToBase64String(b.ToArray());
            }
        }
        public static Record Decode(string data) {
            if(string.IsNullOrEmpty(data))return new Record();
            try {
                var result=new Record();
                using(var r=new BinaryReader(new MemoryStream(Convert.FromBase64String(data)))) {
                    if(r.ReadInt32()!=1)return new Record();
                    result.Third=r.ReadBoolean();result.Muted=r.ReadBoolean();result.Sensitivity=r.ReadInt32();
                    if(result.Sensitivity<0||result.Sensitivity>4)return new Record();
                    for(int i=0;i<6;i++){
                        int s=r.ReadInt32();float t=r.ReadSingle();
                        if(s<0||s>3||!(t>=0&&t<1000000))return new Record();
                        result.Stars[i]=s;result.Best[i]=t;
                    }
                }
                return result;
            } catch(FormatException){} catch(EndOfStreamException){}
            return new Record();
        }
    }
}

