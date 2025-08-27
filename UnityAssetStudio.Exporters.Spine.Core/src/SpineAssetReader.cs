using System;
using System.Collections.Generic;
using AssetStudio;
using AssetStudioObject = AssetStudio.Object;

namespace UnityAssetStudio.Exporters.Spine.Core
{
    public sealed class SpineAssetReader
    {
        private readonly AssetsManager _assetsManager;

        private List<MonoBehaviour> _skeletonDataAssets;
        private AssetDatabase _assetDatabase;

        public AssetDatabase AssetDatabase => _assetDatabase;

        public SpineAssetReader(AssetsManager assetsManager)
        {
            _assetsManager = assetsManager;
        }

        public void Read()
        {
            _skeletonDataAssets = new List<MonoBehaviour>();
            _assetDatabase = new AssetDatabase();

            foreach (var serializedFile in _assetsManager.assetsFileList)
            {
                VisitSerializedFile(serializedFile);
            }
        }

        public List<MonoBehaviour> GetSkeletonDataAssets()
        {
            return new List<MonoBehaviour>(_skeletonDataAssets);
        }

        private void VisitSerializedFile(SerializedFile serializedFile)
        {
            foreach (var obj in serializedFile.Objects)
            {
                VisitObject(obj);
            }
        }

        private void VisitObject(AssetStudioObject obj)
        {
            if (obj is MonoBehaviour monoBehaviour)
            {
                VisitMonoBehaviour(monoBehaviour);
            }
            else if (obj is AssetBundle assetBundle)
            {
                VisitAssetBundle(assetBundle);
            }
            else if (obj is ResourceManager resourceManager)
            {
                VisitResourceManager(resourceManager);
            }
        }

        private void VisitMonoBehaviour(MonoBehaviour monoBehaviour)
        {
            if (monoBehaviour.m_Script.TryGet(out var monoScript))
            {
                // "Spine.Unity" namespace is not present in 2.1.25

                var matchNamespace =
                    monoScript.m_Namespace == "Spine.Unity" || monoScript.m_Namespace == "";
                var matchClassName = monoScript.m_ClassName == "SkeletonDataAsset";

                if (matchNamespace && matchClassName)
                {
                    _skeletonDataAssets.Add(monoBehaviour);
                }
            }
        }

        private void VisitAssetBundle(AssetBundle assetBundle)
        {
            foreach (var kvp in assetBundle.m_Container)
            {
                var preloadIndex = kvp.Value.preloadIndex;
                var preloadSize = kvp.Value.preloadSize;
                var preloadEnd = preloadIndex + preloadSize;

                for (int i = preloadIndex; i < preloadEnd; i++)
                {
                    var pptr = assetBundle.m_PreloadTable[i];

                    VisitPptr(pptr, kvp.Key);
                }
            }
        }

        private void VisitResourceManager(ResourceManager resourceManager)
        {
            foreach (var kvp in resourceManager.m_Container)
            {
                var pptr = kvp.Value;

                VisitPptr(pptr, kvp.Key);
            }
        }

        private void VisitPptr(PPtr<AssetStudioObject> pptr, string key)
        {
            _assetDatabase.AddPptr(pptr, key);
        }
    }
}
