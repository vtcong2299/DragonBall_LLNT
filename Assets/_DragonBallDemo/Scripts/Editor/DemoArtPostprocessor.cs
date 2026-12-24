using UnityEditor;

namespace DragonBallDemo.Editor
{
    public class DemoArtPostprocessor : AssetPostprocessor
    {
        public const string ArtRoot = "Assets/_DragonBallDemo/Art/";

        // đặt cài đặt import cho texture của demo trước khi import
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtRoot)) return;
            Apply((TextureImporter)assetImporter, assetPath);
        }

        // cài đặt texture: không mipmap, giữ alpha, nén theo loại
        public static bool Apply(TextureImporter ti, string path)
        {
            bool spine = path.StartsWith(ArtRoot + "Spine/");
            bool map = path.StartsWith(ArtRoot + "Maps/");
            var compression = spine || path.StartsWith(ArtRoot + "Icons/") ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
            int maxSize = map ? 2048 : 4096;
            bool changed = ti.textureType != TextureImporterType.Default || ti.mipmapEnabled || !ti.alphaIsTransparency || ti.npotScale != TextureImporterNPOTScale.None
                || ti.wrapMode != UnityEngine.TextureWrapMode.Clamp || ti.textureCompression != compression || ti.maxTextureSize != maxSize || !ti.sRGBTexture;
            if (!changed) return false;
            ti.textureType = TextureImporterType.Default;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.wrapMode = UnityEngine.TextureWrapMode.Clamp;
            ti.textureCompression = compression;
            ti.maxTextureSize = maxSize;
            ti.sRGBTexture = true;
            return true;
        }
    }
}
