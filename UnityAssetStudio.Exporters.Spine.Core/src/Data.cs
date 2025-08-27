using System;
using AssetStudio;

namespace UnityAssetStudio.Exporters.Spine.Core
{
    public sealed class RawPptr
    {
        public int m_FileID;
        public long m_PathID;
    }

    public sealed class RawSkeletonDataAsset
    {
        public string m_Name;
        public RawPptr[] atlasAssets;
        public RawPptr skeletonJSON;
    }

    public sealed class RawSpineAtlasAsset
    {
        public string m_Name;
        public RawPptr atlasFile;
        public RawPptr[] materials;
    }

    // https://github.com/EsotericSoftware/spine-runtimes/blob/4.2/spine-unity/Assets/Spine/Runtime/spine-unity/Asset%20Types/SkeletonDataAsset.cs
    public sealed class SkeletonDataAsset
    {
        public string name;
        public SpineAtlasAsset[] atlasAssets;
        public TextAsset skeletonJSON;
    }

    // https://github.com/EsotericSoftware/spine-runtimes/blob/4.2/spine-unity/Assets/Spine/Runtime/spine-unity/Asset%20Types/SpineAtlasAsset.cs
    public sealed class SpineAtlasAsset
    {
        public string name;
        public TextAsset atlasFile;
        public Material[] materials;
    }

    public sealed class ExtractedSkeletonDataAsset : IDisposable
    {
        public string Name;
        public ExtractedSpineAtlasAsset[] atlasAssets;
        public ExtractedTextAsset skeletonJSON;

        public void Dispose()
        {
            if (atlasAssets != null)
            {
                foreach (var item in atlasAssets)
                {
                    item.Dispose();
                }

                atlasAssets = null;
            }

            if (skeletonJSON != null)
            {
                skeletonJSON.Dispose();

                skeletonJSON = null;
            }
        }

        public string PreferredSkeletonExtension()
        {
            var firstByte = skeletonJSON.Data[0];
            var lastByte = skeletonJSON.Data[skeletonJSON.Data.Length - 1];

            if (firstByte == ((byte)'{') && lastByte == ((byte)'}'))
            {
                return "json";
            }

            return "bytes";
        }
    }

    public sealed class ExtractedSpineAtlasAsset : IDisposable
    {
        public string Name;
        public ExtractedTextAsset Atlas;
        public ExtractedTexture2D[] Textures;

        public void Dispose()
        {
            if (Atlas != null)
            {
                Atlas.Dispose();

                Atlas = null;
            }

            if (Textures != null)
            {
                foreach (var item in Textures)
                {
                    item.Dispose();
                }

                Textures = null;
            }
        }
    }

    public sealed class ExtractedTextAsset : IDisposable
    {
        public string Name;
        public byte[] Data;

        public void Dispose()
        {
            if (Data != null)
            {
                Data = null;
            }
        }
    }

    public sealed class ExtractedTexture2D : IDisposable
    {
        public string Name;
        public byte[] Data;

        public void Dispose()
        {
            if (Data != null)
            {
                Data = null;
            }
        }
    }
}
