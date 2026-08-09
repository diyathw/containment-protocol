using UnityEditor;

namespace ContainmentProtocol.Editor
{

internal sealed class ThirdPartyAssetImportSettings : AssetPostprocessor
{
    private const string CharacterFolder = "Assets/ThirdParty/QuaterniusUniversalBaseCharacters/";
    private const string AnimationFolder = "Assets/ThirdParty/QuaterniusUniversalAnimationLibrary/";
    private const string LabFolder = "Assets/ThirdParty/MilkAndBananaLabAssets/";

    private void OnPreprocessModel()
    {
        ModelImporter importer = (ModelImporter)assetImporter;
        importer.importCameras = false;
        importer.importLights = false;
        importer.materialImportMode = ModelImporterMaterialImportMode.None;

        if (assetPath.StartsWith(CharacterFolder, System.StringComparison.Ordinal) ||
            assetPath.StartsWith(AnimationFolder, System.StringComparison.Ordinal))
        {
            importer.animationType = ModelImporterAnimationType.Human;
            importer.importAnimation = true;
        }
        else if (assetPath.StartsWith(LabFolder, System.StringComparison.Ordinal))
        {
            importer.animationType = ModelImporterAnimationType.None;
            importer.importAnimation = false;
            importer.generateSecondaryUV = true;
        }
    }

    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(CharacterFolder, System.StringComparison.Ordinal))
        {
            return;
        }

        TextureImporter importer = (TextureImporter)assetImporter;
        importer.maxTextureSize = 1024;
        importer.mipmapEnabled = true;
        importer.textureCompression = TextureImporterCompression.Compressed;
        if (assetPath.IndexOf("_Normal", System.StringComparison.OrdinalIgnoreCase) >= 0)
        {
            importer.textureType = TextureImporterType.NormalMap;
        }
    }
}

}
