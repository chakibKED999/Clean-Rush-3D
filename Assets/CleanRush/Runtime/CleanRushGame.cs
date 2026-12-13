using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CleanRush {
    [RequireComponent(typeof(Camera),typeof(AudioListener))]
    public sealed class CleanRushGame : MonoBehaviour {
        public enum StartAt { Title, Beach, Forest, Jungle, River, Falls, City }
        [Tooltip("Jump directly to a mission for play testing. Leave on Title for the campaign.")]
        public StartAt entry;
        bool reviewing;
        int shotIndex;
        string reviewPath;
        Camera view;
        Game game;
        Canvas canvas;
        readonly Dictionary<string,Mesh> meshes=new Dictionary<string,Mesh>();
        readonly List<MeshFilter> pool=new List<MeshFilter>();
        readonly List<MeshRenderer> renderers=new List<MeshRenderer>();
        readonly List<UnityEngine.Object> owned=new List<UnityEngine.Object>();
        readonly Dictionary<Cue,AudioClip> cues=new Dictionary<Cue,AudioClip>();
        Material world,clear,shadow,overlay;
        Mesh sky;
        AudioSource music,fx;
        int used;
        bool capture;

        public static byte[] Read(string key) {
            var asset=Resources.Load<TextAsset>(key);
            if(!asset)throw new InvalidOperationException("Missing Clean Rush pack: "+key);
            return asset.bytes;
        }
        public static Vector3 Vec(V v)=>new Vector3(v.X,v.Y,v.Z);
        public static Quaternion Rotation(V v)=>Quaternion.Euler(Vec(v)*M.Deg);
        public static Color32 ColorOf(uint c)=>new Color32((byte)(c>>24),(byte)(c>>16),(byte)(c>>8),(byte)c);
        public static Mesh MakeMesh(string name,byte[] bytes) {
            int n=bytes.Length/16;
            var p=new Vector3[n];var c=new Color32[n];var triangles=new int[n];
            for(int i=0,j=0;i<n;i++,j+=16){
                p[i]=new Vector3(BitConverter.ToSingle(bytes,j),BitConverter.ToSingle(bytes,j+4),BitConverter.ToSingle(bytes,j+8));
                c[i]=new Color32(bytes[j+12],bytes[j+13],bytes[j+14],name=="shadow"?(byte)65:(byte)255);triangles[i]=i;
            }
            var mesh=new Mesh{name=name,indexFormat=n>65534?IndexFormat.UInt32:IndexFormat.UInt16};
            mesh.vertices=p;mesh.colors32=c;mesh.triangles=triangles;mesh.RecalculateBounds();
            mesh.UploadMeshData(true);
            return mesh;
        }
        void Install(Pack pack) {
            foreach(var pair in pack.Geometry) {
                if(meshes.TryGetValue(pair.Key,out var old))Destroy(old);
                meshes[pair.Key]=MakeMesh(pair.Key,pair.Value);
            }
        }
        T Own<T>(T item) where T:UnityEngine.Object {owned.Add(item);return item;}
        Material Surface(int haze,int write,int queue){
            var mat=Own(new Material(Resources.Load<Shader>("RushWorld")));
            mat.SetFloat("_Fog",haze);mat.SetInt("_Write",write);mat.renderQueue=queue;return mat;
        }
        AudioClip Clip(string id,float[] samples) {
            var clip=Own(AudioClip.Create(id,samples.Length,1,Sounds.Rate,false));
            clip.SetData(samples,0);return clip;
        }
        void Awake(){
            view=GetComponent<Camera>();
            view.nearClipPlane=.045f;view.farClipPlane=165;view.clearFlags=CameraClearFlags.SolidColor;
            view.allowHDR=false;
            QualitySettings.antiAliasing=4;
            reviewing=Array.IndexOf(Environment.GetCommandLineArgs(),"--capture-tour")>=0;
            reviewPath=System.IO.Path.Combine(Application.dataPath,"..","Tour");
            if(reviewing)Application.runInBackground=true;
            game=new Game(Read,reviewing?new Record{Muted=true}:ProfileStore.Load());
            canvas=new Canvas(Read("Metrics"));
            if(!reviewing)game.Persist=ProfileStore.Save;
            game.OnLevel=(index,pack)=>Install(pack);
            Install(game.Cast);Install(game.Map);
            world=Surface(1,1,2000);clear=Surface(0,1,2000);shadow=Surface(1,0,3000);
            overlay=Own(new Material(Resources.Load<Shader>("RushAtlas")));
            var atlas=Own(new Texture2D(2,2,TextureFormat.RGBA32,false));
            if(!atlas.LoadImage(Read("Atlas"),true))throw new InvalidOperationException("HUD image failed to load.");
            atlas.filterMode=FilterMode.Bilinear;atlas.wrapMode=TextureWrapMode.Clamp;
            overlay.mainTexture=atlas;
            sky=Own(new Mesh{name="Sky gradient"});
            var bank=new Sounds();
            foreach(var pair in bank.Clips)cues.Add(pair.Key,Clip(pair.Key.ToString(),pair.Value));
            music=gameObject.AddComponent<AudioSource>();fx=gameObject.AddComponent<AudioSource>();
            music.clip=Clip("Low tide",bank.Music);music.loop=true;music.mute=game.Save.Muted;music.Play();
            game.Play=cue=>fx.PlayOneShot(cues[cue]);
            if(reviewing)StartCoroutine(SmokeTour());
            else if(entry!=StartAt.Title)game.Begin((int)entry-1);
        }
        static int Key(KeyCode k)=>Input.GetKey(k)?1:0;
        System.Collections.IEnumerator SmokeTour(){
            // Opt-in player render check. No profile writes, mouse capture or controller required.
            System.IO.Directory.CreateDirectory(reviewPath);
            var target=RenderTexture.GetTemporary(1280,720,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            var image=new Texture2D(1280,720,TextureFormat.RGB24,false);
            for(shotIndex=0;shotIndex<=12;shotIndex++){
                string label="Menu";
                if(shotIndex>0){
                    int level=(shotIndex-1)/2;
                    game.Begin(level);game.Save.Third=shotIndex%2==0;
                    label=game.Area.File+(game.Save.Third?"-third":"");
                }
                for(int i=0;i<4;i++)yield return null;
                yield return new WaitForEndOfFrame();
                var previous=RenderTexture.active;
                view.targetTexture=target;
                view.Render();
                RenderTexture.active=target;
                image.ReadPixels(new Rect(0,0,1280,720),0,0);
                image.Apply();
                view.targetTexture=null;RenderTexture.active=previous;
                byte[] png=image.EncodeToPNG();
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(reviewPath,label+".png"),png);
                if(png.Length<26000)Debug.LogError("Empty capture "+label);
                Debug.Log("Captured "+label);
            }
            Destroy(image);RenderTexture.ReleaseTemporary(target);
            Debug.Log("Tour captured at "+reviewPath);
            Application.Quit(0);
        }
        Pad InputState(){
            float dt=Time.unscaledDeltaTime;
            return new Pad{
                Walk=Math.Max(Key(KeyCode.W),Key(KeyCode.Z))-Key(KeyCode.S),
                Strafe=Key(KeyCode.D)-Math.Max(Key(KeyCode.A),Key(KeyCode.Q)),
                Turn=Input.GetAxisRaw("Mouse X")*.0252f+(Key(KeyCode.RightArrow)-Key(KeyCode.LeftArrow))*dt*2.3f,
                Tilt=Input.GetAxisRaw("Mouse Y")*.0252f+(Key(KeyCode.UpArrow)-Key(KeyCode.DownArrow))*dt*1.6f,
                MouseX=Input.mousePosition.x/Mathf.Max(1,Screen.width),MouseY=1-Input.mousePosition.y/Mathf.Max(1,Screen.height),
                Suck=Input.GetMouseButton(0),Spray=Input.GetMouseButton(1),Click=Input.GetMouseButtonDown(0),
                Jump=Input.GetKeyDown(KeyCode.Space),Scan=Input.GetKeyDown(KeyCode.E),Sprint=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift),
                Confirm=Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter),
                Camera=Input.GetKeyDown(KeyCode.V)||Input.GetKeyDown(KeyCode.C),Pause=Input.GetKeyDown(KeyCode.Escape),Sound=Input.GetKeyDown(KeyCode.M)
            };
        }
        void Lock(bool on){
            if(capture==on&&Cursor.lockState==(on?CursorLockMode.Locked:CursorLockMode.None))return;
            capture=on;Cursor.lockState=on?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!on;
        }
        void Update() {
            var pad=reviewing?new Pad():InputState();
            game.Tick(pad,Time.unscaledDeltaTime);
            game.Compose(view.aspect);game.Interface(canvas,view.aspect);
            if(pad.Click&&game.Page!=Page.Playing){
                game.Dispatch();
                game.Compose(view.aspect);game.Interface(canvas,view.aspect);
            }
            if(game.Quit) {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#else
                Application.Quit();
#endif
                return;
            }
            Lock(!reviewing&&game.Page==Page.Playing);
            fx.mute=music.mute=game.Save.Muted;
            Present(game.Stage);
        }
        void Draw(Mesh mesh,Material mat,Vector3 pos,Quaternion rot,Vector3 scale){
            if(used==pool.Count){
                var obj=new GameObject("Clean Rush model");
                obj.transform.SetParent(transform.parent,false);
                var renderer=obj.AddComponent<MeshRenderer>();
                renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
                renderer.lightProbeUsage=LightProbeUsage.Off;renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
                renderers.Add(renderer);pool.Add(obj.AddComponent<MeshFilter>());
            }
            var filter=pool[used];var r=renderers[used++];
            if(filter.sharedMesh!=mesh){filter.sharedMesh=mesh;filter.gameObject.name=mesh.name;}
            r.sharedMaterial=mat;r.enabled=true;
            filter.transform.SetPositionAndRotation(pos,rot);filter.transform.localScale=scale;
        }
        void Present(Frame f){
            transform.SetPositionAndRotation(Vec(f.Eye),Quaternion.Euler(-f.Pitch*M.Deg,f.Yaw*M.Deg,0));
            view.fieldOfView=f.Fov;
            Color32 bottom=ColorOf((f.Horizon<<8)|255),top=ColorOf((f.Zenith<<8)|255);
            view.backgroundColor=bottom;world.SetColor("_Haze",bottom);shadow.SetColor("_Haze",bottom);
            used=0;
            float z=128,t=Mathf.Tan(f.Fov*Mathf.Deg2Rad*.5f)*z,b=t*(1-2*M.Clamp(.57f+.93f*f.Pitch,.03f,1.58f));
            float x=t*view.aspect*1.02f;
            sky.vertices=new[]{new Vector3(-x,t,z),new Vector3(x,t,z),new Vector3(-x,b,z),new Vector3(x,b,z)};
            sky.colors32=new[]{top,top,bottom,bottom};sky.triangles=new[]{0,1,2,2,1,3};
            Draw(sky,clear,transform.position,transform.rotation,Vector3.one);
            foreach(var i in f.Sky)Draw(meshes[i.Mesh],clear,Vec(i.P),Rotation(i.Rotation),Vec(i.Scale));
            foreach(var i in f.World)Draw(meshes[i.Mesh],i.Mesh=="shadow"?shadow:world,Vec(i.P),Rotation(i.Rotation),Vec(i.Scale));
            for(int i=used;i<pool.Count;i++)renderers[i].enabled=false;
        }
        static void Vertex(float x,float y,float u,float v){GL.TexCoord2(u,1-v);GL.Vertex3(x,y,0);}
        void OnPostRender() {
            if(game==null||overlay==null)return;
            var f=game.Stage;
            if(f.Tool.Count>0) {
                GL.Clear(true,false,Color.clear);
                clear.SetPass(0);
                foreach(var i in f.Tool)
                    Graphics.DrawMeshNow(meshes[i.Mesh],transform.localToWorldMatrix*Matrix4x4.TRS(Vec(i.P),Rotation(i.Rotation),Vec(i.Scale)));
            }
            GL.PushMatrix();GL.LoadPixelMatrix(0,canvas.W,canvas.H,0);
            overlay.SetPass(0);GL.Begin(GL.QUADS);
            foreach(var q in canvas.Items){
                GL.Color(ColorOf(q.Color));
                float x=q.X+q.W*.5f,y=q.Y+q.H*.5f,c=M.Cos(q.Angle),s=M.Sin(q.Angle);
                float a=c*q.W*.5f,b=s*q.W*.5f,d=s*q.H*.5f,e=c*q.H*.5f;
                Vertex(x-a+d,y-b-e,q.U,q.V);Vertex(x+a+d,y+b-e,q.R,q.V);
                Vertex(x+a-d,y+b+e,q.R,q.B);Vertex(x-a-d,y-b+e,q.U,q.B);
            }
            GL.End();GL.PopMatrix();
        }
        void OnApplicationFocus(bool hasFocus){if(!reviewing&&!hasFocus&&game!=null){game.Pause();Lock(false);}}
        void OnDisable(){Lock(false);}
        void OnDestroy(){
            foreach(var filter in pool)if(filter)Destroy(filter.gameObject);
            foreach(var mesh in meshes.Values)Destroy(mesh);
            foreach(var asset in owned)Destroy(asset);
        }
    }
}

