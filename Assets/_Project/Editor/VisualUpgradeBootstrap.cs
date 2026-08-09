using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ContainmentProtocol.Editor
{

internal sealed class VisualUpgradeStamp : ScriptableObject
{
}

public static class VisualUpgradeBootstrap
{
    private const string SettingsFolder = "Assets/_Project/Settings";
    private const string RendererPath = SettingsFolder + "/ContainmentRenderer.asset";
    private const string PipelinePath = SettingsFolder + "/ContainmentURP.asset";
    private const string StampPath = SettingsFolder + "/VisualUpgradeV3.asset";
    private const string CharacterPath = "Assets/ThirdParty/QuaterniusUniversalBaseCharacters/Models/Superhero_Male_FullBody.fbx";

    [InitializeOnLoadMethod]
    private static void ScheduleUpgrade()
    {
        EditorApplication.delayCall += ApplyUpgrade;
    }

    [MenuItem("Tools/Containment Protocol/Apply URP Visual Upgrade")]
    public static void ApplyUpgrade()
    {
        EditorApplication.delayCall -= ApplyUpgrade;
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorApplication.delayCall += ApplyUpgrade;
            return;
        }

        EnsureFolder(SettingsFolder);
        UniversalRenderPipelineAsset pipeline = EnsurePipeline();
        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = pipeline;

        if (AssetDatabase.LoadAssetAtPath<GameObject>(CharacterPath) == null)
        {
            EditorApplication.delayCall += ApplyUpgrade;
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<VisualUpgradeStamp>(StampPath) == null)
        {
            PhaseOneSceneBuilder.BuildScene();
            VisualUpgradeStamp stamp = ScriptableObject.CreateInstance<VisualUpgradeStamp>();
            stamp.name = "Visual Upgrade v3 - Human Presentation";
            AssetDatabase.CreateAsset(stamp, StampPath);
        }

        AssetDatabase.SaveAssets();
    }

    private static UniversalRenderPipelineAsset EnsurePipeline()
    {
        UniversalRenderPipelineAsset pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
        if (pipeline != null)
        {
            return pipeline;
        }

        UniversalRendererData rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
        rendererData.name = "Containment Renderer";
        AssetDatabase.CreateAsset(rendererData, RendererPath);

        pipeline = UniversalRenderPipelineAsset.Create(rendererData);
        pipeline.name = "Containment URP";
        pipeline.msaaSampleCount = 4;
        pipeline.renderScale = 1f;
        pipeline.supportsCameraDepthTexture = true;
        pipeline.supportsCameraOpaqueTexture = true;
        AssetDatabase.CreateAsset(pipeline, PipelinePath);
        return pipeline;
    }

    private static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, parts[i]);
            }
            current = next;
        }
    }
}

}
