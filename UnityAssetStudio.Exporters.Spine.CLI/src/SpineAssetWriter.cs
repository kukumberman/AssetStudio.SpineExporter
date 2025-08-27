using System;
using System.IO;
using System.Text;
using AssetStudio;
using UnityAssetStudio.Exporters.Spine.Core;
using UnityAssetStudio.Exporters.Spine.Utility;

namespace UnityAssetStudio.Exporters.Spine.CLI
{
    public sealed class SpineAssetWriter
    {
        private readonly string _assetDirectoryPath;
        private readonly IStringSanitizer _stringSanitizer;

        public SpineAssetWriter(string assetDirectoryPath, IStringSanitizer stringSanitizer)
        {
            _assetDirectoryPath = assetDirectoryPath;
            _stringSanitizer = stringSanitizer;
        }

        public void SaveSkeletonData(ExtractedSkeletonDataAsset skeletonData)
        {
            var originalName = skeletonData.skeletonJSON.Name;
            var name = SanitizeIfNeeded(originalName);

            var skeletonPath = Path.Combine(_assetDirectoryPath, name);
            File.WriteAllBytes(skeletonPath, skeletonData.skeletonJSON.Data);

            LogExportMessage(skeletonPath);

            foreach (var spineAtlas in skeletonData.atlasAssets)
            {
                SaveSpineAtlas(spineAtlas);
            }
        }

        private void SaveSpineAtlas(ExtractedSpineAtlasAsset spineAtlas)
        {
            var originalName = spineAtlas.Atlas.Name;
            var name = SanitizeIfNeeded(originalName);

            var bytesToWrite =
                _stringSanitizer != null ? SanitizeAtlas(spineAtlas) : spineAtlas.Atlas.Data;

            var atlasPath = Path.Combine(_assetDirectoryPath, name);
            File.WriteAllBytes(atlasPath, bytesToWrite);

            LogExportMessage(atlasPath);

            foreach (var texture in spineAtlas.Textures)
            {
                SaveTexture(texture);
            }
        }

        private void SaveTexture(ExtractedTexture2D texture)
        {
            var originalName = texture.Name;
            var name = SanitizeIfNeeded(originalName);

            var texturePath = Path.Combine(_assetDirectoryPath, name);
            File.WriteAllBytes(texturePath, texture.Data);

            LogExportMessage(texturePath);
        }

        private byte[] SanitizeAtlas(ExtractedSpineAtlasAsset spineAtlas)
        {
            var originalBytes = spineAtlas.Atlas.Data;

            var sanitizedBytes = new byte[originalBytes.Length];
            Buffer.BlockCopy(originalBytes, 0, sanitizedBytes, 0, originalBytes.Length);

            foreach (var texture in spineAtlas.Textures)
            {
                var textureNameBytes = Encoding.UTF8.GetBytes(texture.Name);
                var textureSanitizedName = SanitizeIfNeeded(texture.Name);
                var textureSanitizedNameBytes = Encoding.UTF8.GetBytes(textureSanitizedName);

                sanitizedBytes = ArrayUtility.ReplaceBytes(
                    sanitizedBytes,
                    textureNameBytes,
                    textureSanitizedNameBytes
                );
            }

            return sanitizedBytes;
        }

        private string SanitizeIfNeeded(string value)
        {
            if (_stringSanitizer == null)
            {
                return value;
            }

            var idx = value.IndexOf('.');

            if (idx == -1)
            {
                return value;
            }

            var prefix = value.Substring(0, idx);
            var suffix = value.Substring(idx);

            var encoded = _stringSanitizer.Encode(prefix);

            return encoded + suffix;
        }

        private static void LogExportMessage(string path)
        {
            var text = string.Format("Saving to {0}", path);
            Logger.Info(text);
        }
    }
}
