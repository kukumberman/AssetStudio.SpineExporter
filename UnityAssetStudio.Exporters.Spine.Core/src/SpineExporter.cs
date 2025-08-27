using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using AssetStudio;
using Newtonsoft.Json.Linq;
using AssetStudioObject = AssetStudio.Object;

namespace UnityAssetStudio.Exporters.Spine.Core
{
    public sealed class SpineExporter
    {
        public sealed class Entry
        {
            public string AssetBundleName;
            public SkeletonDataAsset SkeletonData;
            public ExtractedSkeletonDataAsset ExtractedSkeletonData;
        }

        private static readonly Dictionary<ImageFormat, string> s_ImageFormats = new Dictionary<
            ImageFormat,
            string
        >
        {
            { ImageFormat.Png, "png" },
            { ImageFormat.Jpeg, "jpeg" },
            { ImageFormat.Bmp, "bmp" },
        };

        private ImageFormat _preferredImageFormat = ImageFormat.Png;

        private readonly AssetDatabase _assetDatabase;
        private readonly bool _appendUnityExtension;

        private string _currentContainerName;

        public SpineExporter(AssetDatabase assetDatabase, bool appendUnityExtension)
        {
            _assetDatabase = assetDatabase;
            _appendUnityExtension = appendUnityExtension;
        }

        public Entry Read(MonoBehaviour monoBehaviour, bool extract)
        {
            _currentContainerName = _assetDatabase.GetContainerName(monoBehaviour);

            if (!monoBehaviour.m_Script.TryGet(out var monoScript))
            {
                throw new InvalidOperationException();
            }

            if (monoScript.m_ClassName != "SkeletonDataAsset")
            {
                throw new InvalidOperationException();
            }

            var rawSkeletonData = DeserializeMonoBehaviour<RawSkeletonDataAsset>(monoBehaviour);

            var skeletonData = ReadSkeletonData(rawSkeletonData);

            _currentContainerName = null;

            var bundlePath = monoBehaviour.assetsFile.originalPath;
            var bundleName = Path.GetFileName(bundlePath);

            var entry = new Entry
            {
                AssetBundleName = bundleName,
                SkeletonData = skeletonData,
                ExtractedSkeletonData = null,
            };

            if (extract)
            {
                entry.ExtractedSkeletonData = ExtractSkeletonData(skeletonData);
            }

            return entry;
        }

        private SkeletonDataAsset ReadSkeletonData(RawSkeletonDataAsset rawSkeletonData)
        {
            var skeletonData = new SkeletonDataAsset();

            skeletonData.name = rawSkeletonData.m_Name;
            skeletonData.atlasAssets = rawSkeletonData.atlasAssets.Select(ReadSpineAtlas).ToArray();
            skeletonData.skeletonJSON = Find<TextAsset>(rawSkeletonData.skeletonJSON);

            return skeletonData;
        }

        private SpineAtlasAsset ReadSpineAtlas(RawPptr data)
        {
            var referencedObject = Find<MonoBehaviour>(data);

            if (!referencedObject.m_Script.TryGet(out var monoScript))
            {
                throw new InvalidOperationException();
            }

            if (!IsSpineAtlas(monoScript))
            {
                throw new InvalidOperationException();
            }

            var rawSpineAtlas = DeserializeMonoBehaviour<RawSpineAtlasAsset>(referencedObject);

            var atlasAsset = new SpineAtlasAsset();

            atlasAsset.name = rawSpineAtlas.m_Name;
            atlasAsset.atlasFile = Find<TextAsset>(rawSpineAtlas.atlasFile);
            atlasAsset.materials = rawSpineAtlas.materials.Select(x => Find<Material>(x)).ToArray();

            return atlasAsset;
        }

        private ExtractedSkeletonDataAsset ExtractSkeletonData(SkeletonDataAsset skeletonData)
        {
            var obj = new ExtractedSkeletonDataAsset();

            obj.Name = skeletonData.name;
            obj.atlasAssets = skeletonData.atlasAssets.Select(ExtractSpineAtlas).ToArray();
            obj.skeletonJSON = new ExtractedTextAsset
            {
                Name = skeletonData.skeletonJSON.m_Name,
                Data = skeletonData.skeletonJSON.m_Script,
            };

            if (_appendUnityExtension)
            {
                obj.skeletonJSON.Name += "." + obj.PreferredSkeletonExtension();
            }

            return obj;
        }

        private ExtractedSpineAtlasAsset ExtractSpineAtlas(SpineAtlasAsset spineAtlas)
        {
            var obj = new ExtractedSpineAtlasAsset();

            obj.Name = spineAtlas.name;

            obj.Atlas = new ExtractedTextAsset
            {
                Name = spineAtlas.atlasFile.m_Name,
                Data = spineAtlas.atlasFile.m_Script,
            };

            if (_appendUnityExtension)
            {
                obj.Atlas.Name += ".txt";
            }

            obj.Textures = spineAtlas.materials.Select(TextureFromMaterial).ToArray();

            return obj;
        }

        private ExtractedTexture2D TextureFromMaterial(Material material)
        {
            var ext = s_ImageFormats[_preferredImageFormat];

            var texture2d = FindTexture(material);

            var converter = new Texture2DConverter(texture2d);
            var bitmap = converter.ConvertToBitmap(true);
            var bytes = BitmapToBytes(bitmap, ImageFormat.Png);

            var name = string.Format("{0}.{1}", texture2d.m_Name, ext);

            return new ExtractedTexture2D { Name = name, Data = bytes, };
        }

        private T Find<T>(RawPptr data)
            where T : AssetStudioObject
        {
            var pptr = FindPptr(data);

            if (pptr.TryGet<T>(out var result))
            {
                return result;
            }

            // todo:
            // this happens with bundles in StreamingAssets directory
            // it means that this bundle has references to other bundles that are not loaded yet
            // useful data is probably stored in "catalog.json" file
            // https://discussions.unity.com/t/how-to-list-which-asset-bundles-are-referenced-in-a-catalog-json/842603/6

            throw new InvalidOperationException();
        }

        private PPtr<AssetStudioObject> FindPptr(RawPptr data)
        {
            var item = _assetDatabase.Find(_currentContainerName, data);

            return item;
        }

        private static T DeserializeMonoBehaviour<T>(MonoBehaviour monoBehaviour)
        {
            var dict = monoBehaviour.ToType();
            if (dict == null)
            {
                // https://github.com/Perfare/AssetStudio/blob/d158e864b556b5970709c2a52e47944d53aa98a2/AssetStudioGUI/AssetStudioGUIForm.cs#L951
                //var type = MonoBehaviourToTypeTree(m_MonoBehaviour);
                //dict = m_MonoBehaviour.ToType(type);
                throw new NotImplementedException();
            }

            var jsonObject = JObject.FromObject(dict);
            var data = jsonObject.ToObject<T>();
            return data;
        }

        private static byte[] BitmapToBytes(Bitmap bitmap, ImageFormat format)
        {
            using (var ms = new MemoryStream())
            {
                bitmap.Save(ms, format);
                return ms.ToArray();
            }
        }

        public static Texture2D FindTexture(Material material)
        {
            foreach (var kvp in material.m_SavedProperties.m_TexEnvs)
            {
                if (kvp.Key != "_MainTex")
                {
                    continue;
                }

                if (!kvp.Value.m_Texture.TryGet(out var texture))
                {
                    continue;
                }

                if (texture is Texture2D texture2d)
                {
                    return texture2d;
                }
            }

            return null;
        }

        private static bool IsSpineAtlas(MonoScript monoScript)
        {
            if (monoScript.m_Namespace == "" && monoScript.m_ClassName == "AtlasAsset")
            {
                return true;
            }

            if (
                monoScript.m_Namespace == "Spine.Unity"
                && monoScript.m_ClassName == "SpineAtlasAsset"
            )
            {
                return true;
            }

            return false;
        }
    }
}
