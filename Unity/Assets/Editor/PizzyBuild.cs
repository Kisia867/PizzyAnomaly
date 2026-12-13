using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
public static class PizzyBuild
{
    public static void BuildWindows()
    {
        Directory.CreateDirectory("Assets/Resources");
        var standardShader = Shader.Find("Standard");
        if (standardShader == null) throw new Exception("Built-in Standard shader is unavailable in the Editor.");
        const string standardMaterialPath = "Assets/Resources/PizzyStandard.mat";
        var standardMaterial = AssetDatabase.LoadAssetAtPath<Material>(standardMaterialPath);
        if (standardMaterial == null)
        {
            standardMaterial = new Material(standardShader);
            AssetDatabase.CreateAsset(standardMaterial, standardMaterialPath);
        }
        else if (standardMaterial.shader != standardShader)
        {
            standardMaterial.shader = standardShader;
            EditorUtility.SetDirty(standardMaterial);
        }
        var uiShader = Shader.Find("UI/Default");
        if (uiShader == null) throw new Exception("Built-in UI shader is unavailable in the Editor.");
        const string uiMaterialPath = "Assets/Resources/PizzyUI.mat";
        var uiMaterial = AssetDatabase.LoadAssetAtPath<Material>(uiMaterialPath);
        if (uiMaterial == null) AssetDatabase.CreateAsset(new Material(uiShader), uiMaterialPath);
        else if (uiMaterial.shader != uiShader) { uiMaterial.shader = uiShader; EditorUtility.SetDirty(uiMaterial); }
        var unlitShader = Shader.Find("Unlit/Color");
        if (unlitShader != null && AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/PizzyUnlit.mat") == null)
            AssetDatabase.CreateAsset(new Material(unlitShader), "Assets/Resources/PizzyUnlit.mat");
        var particleShader = Shader.Find("Particles/Standard Unlit");
        if (particleShader == null) particleShader = Shader.Find("Unlit/Color");
        if (particleShader != null)
        {
            const string particleMaterialPath = "Assets/Resources/PizzyParticle.mat";
            var particleMaterial = AssetDatabase.LoadAssetAtPath<Material>(particleMaterialPath);
            if (particleMaterial == null) AssetDatabase.CreateAsset(new Material(particleShader), particleMaterialPath);
            else if (particleMaterial.shader != particleShader) { particleMaterial.shader = particleShader; EditorUtility.SetDirty(particleMaterial); }
        }
        const string stylePath = "Assets/Resources/PizzyMenuStyle.asset";
        var menuStyle = AssetDatabase.LoadAssetAtPath<PizzyMenuStyle>(stylePath);
        if (menuStyle == null) { menuStyle = ScriptableObject.CreateInstance<PizzyMenuStyle>(); AssetDatabase.CreateAsset(menuStyle, stylePath); }
        AssetDatabase.SaveAssets();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        new GameObject("Pizzy Anomaly Menu").AddComponent<PizzyMenuController>();
        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/MainMenu.unity");
        PlayerSettings.productName="Pizzy Anomaly";
        PlayerSettings.companyName="Pizzy Studio";
        PlayerSettings.bundleVersion="0.1.0";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone,"com.pizzystudio.pizzyanomaly");
        PlayerSettings.defaultScreenWidth=1920;
        PlayerSettings.defaultScreenHeight=1080;
        PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;
        PlayerSettings.runInBackground=true;
        var folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Pizzy Anomaly Build");
        Directory.CreateDirectory(folder);
        var output=Path.Combine(folder,"Pizzy Anomaly.exe");
        var options=new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/MainMenu.unity"},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None};
        var report=BuildPipeline.BuildPlayer(options);
        Debug.Log("PIZZY_BUILD_RESULT="+report.summary.result+" SIZE="+report.summary.totalSize+" ERRORS="+report.summary.totalErrors);
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new Exception("Pizzy build failed: "+report.summary.result);
    }
}






[executed on device: DESKTOP-J3FNV3N (ff5513bb-4770-469b-87dc-d37be3ad160a)]