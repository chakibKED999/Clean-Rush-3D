using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;

namespace CleanRush.EditorTools {
    public static class TourTools {
        const string ScenePath="Assets/Scenes/CleanRush.unity";

        [MenuItem("Clean Rush/Open game")]
        public static void Open() {
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            EditorSceneManager.OpenScene(ScenePath);
            Selection.activeGameObject=GameObject.Find("Clean Rush");
        }
        [MenuItem("Clean Rush/Check campaign")]
        public static void Validate(){
            if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath))throw new InvalidOperationException(ScenePath);
            foreach(string path in new[]{"RushWorld","RushAtlas"}){
                Shader s=Resources.Load<Shader>(path);
                if(!s||ShaderUtil.ShaderHasError(s))throw new InvalidOperationException("Check "+path);
            }
            var g=new Game(CleanRushGame.Read,new Record());
            var ui=new Canvas(CleanRushGame.Read("Metrics"));
            if(CleanRushGame.Read("Atlas").Length<1000)throw new InvalidOperationException("Missing atlas");
            for(int i=0;i<Mission.Tour.Length;i++){
                g.Begin(i);
                if(g.Finds.Count==0||!g.Open(g.Player,.34f))throw new InvalidOperationException(g.Area.Name+" has an invalid layout.");
                foreach(var find in g.Finds)if(!g.Open(find.P,.05f))throw new InvalidOperationException(g.Area.Name+" blocked litter at "+find.P);
                g.Compose(16f/9);g.Interface(ui,16f/9);
                foreach(var item in g.Stage.World)if(!g.Cast.Geometry.ContainsKey(item.Mesh)&&!g.Map.Geometry.ContainsKey(item.Mesh))
                    throw new InvalidOperationException("Missing "+item.Mesh);
                Debug.Log(g.Area.Name+" ready, "+g.Finds.Count+" items.");
            }
        }
        [MenuItem("Clean Rush/Build Windows x64")]
        public static void BuildWindows() {
            Validate();
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{ScenePath},locationPathName="Builds/UnityWindows/CleanRush.exe",
                target=BuildTarget.StandaloneWindows64,options=BuildOptions.None
            });
            if(report.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Unity build "+report.summary.result);
        }
    }
    [CustomEditor(typeof(CleanRushGame))]
    public sealed class RushInspector : Editor {
        Mesh preview;
        Material surface;
        Pack pack;
        int index=-1;
        void OnDisable(){
            if(preview)DestroyImmediate(preview);
            if(surface)DestroyImmediate(surface);
        }
        public override void OnInspectorGUI(){
            DrawDefaultInspector();
            EditorGUILayout.HelpBox("Play to open the campaign. Pick a mission in Entry to preview its markers in the Scene view and start there. Set Entry back to Title before building.",MessageType.Info);
            if(GUILayout.Button("Check campaign"))TourTools.Validate();
            if(GUILayout.Button("Frame level")&&SceneView.lastActiveSceneView)
                SceneView.lastActiveSceneView.Frame(new Bounds(Vector3.zero,new Vector3(36,6,36)),false);
        }
        void OnSceneGUI(){
            if(Application.isPlaying||Event.current.type!=EventType.Repaint)return;
            int level=Math.Max(0,(int)((CleanRushGame)target).entry-1);
            if(index!=level||!preview){
                if(preview)DestroyImmediate(preview);
                pack=new Pack(CleanRushGame.Read(Mission.Tour[level].File));
                preview=CleanRushGame.MakeMesh("Preview",pack.Geometry["world"]);
                if(!surface)surface=new Material(Resources.Load<Shader>("RushWorld")){hideFlags=HideFlags.HideAndDontSave};
                surface.SetFloat("_Fog",0);
                index=level;
            }
            surface.SetPass(0);Graphics.DrawMeshNow(preview,Matrix4x4.identity);
            foreach(var point in pack.Marks){
                if(point.Kind=="block"||point.Kind=="mist"||point.Kind=="canopy")continue;
                Handles.color=point.Kind=="trap"?Color.red:point.Kind=="trash"?Color.yellow:point.Kind=="enemy"?Color.magenta:Color.cyan;
                Vector3 pos=CleanRushGame.Vec(point.P)+Vector3.up*.19f;
                Handles.DrawWireDisc(pos,Vector3.up,point.Radius);
                Handles.Label(pos+Vector3.up*.35f,point.Kind);
            }
        }
    }
}

