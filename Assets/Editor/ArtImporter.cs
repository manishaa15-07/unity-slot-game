using UnityEditor;

/// <summary>Imports the art as crisp, uncompressed sprites.</summary>
public class ArtImporter : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Art/")) return;
        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        if (assetPath.Contains("slot-symbol")) importer.filterMode = UnityEngine.FilterMode.Point;
    }
}
