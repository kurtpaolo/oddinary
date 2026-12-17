using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class CrossingBuild {
    [MenuItem("Dream Game/Build Test 02L")]
    public static void Run(){
        string home=Path.GetFullPath("../Test02-Evidence/20261217-BlackShores-02L-Relief");
        string target=Environment.GetEnvironmentVariable("DG_EVIDENCE");
        string dir=target??Path.Combine(home,"Rebuilds",DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
        if(!string.Equals(Path.GetFullPath(dir),home,StringComparison.OrdinalIgnoreCase)){
            Directory.CreateDirectory(dir);
            foreach(string file in new[]{"Capture.ps1","Encode.py","Document.ps1","Play-BlackShores-02L.cmd","Proof.py","Verify.py","Bordered.ps1"})
                if(File.Exists(Path.Combine(home,file)))File.Copy(Path.Combine(home,file),Path.Combine(dir,file),false);
        }
        Directory.CreateDirectory(dir+"/Logs");
        Directory.CreateDirectory(dir+"/Player");
        string stamp=DateTime.Now.ToString("HHmmss");
        var data=AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/CrossingRenderer.asset");
        if(!data){
            data=ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(data,"Assets/CrossingRenderer.asset");
            var feature=ScriptableObject.CreateInstance<PixelFeature>();
            feature.name="DG02 | Grid, ink and atmosphere";
            AssetDatabase.AddObjectToAsset(feature,data);
            data.rendererFeatures.Add(feature);
            feature.Create();
            EditorUtility.SetDirty(data);
        }
        data.copyDepthMode=CopyDepthMode.AfterOpaques;
        data.postProcessData=AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
        EditorUtility.SetDirty(data);
        var urp=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/CrossingURP.asset");
        if(!urp){
            urp=UniversalRenderPipelineAsset.Create(data);
            AssetDatabase.CreateAsset(urp,"Assets/CrossingURP.asset");
        }
        urp.msaaSampleCount=1; urp.renderScale=1; urp.supportsHDR=false;
        urp.shadowDistance=50; urp.shadowCascadeCount=1;
        urp.shadowDepthBias=.3f; urp.shadowNormalBias=.3f;
        var so=new SerializedObject(urp);
        so.FindProperty("m_OpaqueDownsampling").intValue=0;
        so.FindProperty("m_MainLightShadowmapResolution").intValue=2048;
        so.FindProperty("m_MainLightShadowsSupported").boolValue=true;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(urp);
        GraphicsSettings.defaultRenderPipeline=urp;
        for(int j=0;j<QualitySettings.names.Length;j++){
            QualitySettings.SetQualityLevel(j,false); QualitySettings.renderPipeline=urp;
        }
        PlayerSettings.colorSpace=ColorSpace.Linear;
        PlayerSettings.companyName="Dream Game"; PlayerSettings.productName="Obsidian Shoals";
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultScreenWidth=1920; PlayerSettings.defaultScreenHeight=1080;
        PlayerSettings.runInBackground=true; PlayerSettings.resizableWindow=true;
        PlayerSettings.SplashScreen.show=false;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        new GameObject("Obsidian Shoals | Test 02L").AddComponent<Crossing>();
        const string path="Assets/Shoals.unity";
        EditorSceneManager.SaveScene(scene,path);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
        AssetDatabase.SaveAssets();
        var pkg=UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(UniversalRenderPipeline).Assembly);
        if(pkg.version!="17.3.0" || Application.unityVersion!="6000.3.30f1")throw new Exception("Version mismatch");
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{path},
            locationPathName=dir+"/Player/ObsidianShoals.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
        var s=report.summary;
        string result=$"{DateTime.Now:O}  Unity {Application.unityVersion} URP {pkg.version} {SystemInfo.graphicsDeviceName} {SystemInfo.graphicsDeviceType} {PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone)} {s.platform} {s.result} errors {s.totalErrors} warnings {s.totalWarnings} seconds {s.totalTime.TotalSeconds:F2} bytes {s.totalSize} TEMP={Path.GetTempPath()}";
        Debug.Log(result); File.WriteAllText(dir+"/Logs/summary-"+stamp+".txt",result);
        if(s.result!=BuildResult.Succeeded)throw new Exception(result);
        // The review operator runs Document.ps1 explicitly once after checking the build.
    }
}
