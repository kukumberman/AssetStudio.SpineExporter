using System;
using System.Collections.Generic;
using System.Linq;
using AssetStudio;
using AssetStudioObject = AssetStudio.Object;

namespace UnityAssetStudio.Exporters.Spine.Core
{
    public sealed class AssetDatabase
    {
        private Dictionary<string, List<PPtr<AssetStudioObject>>> _containerNameToAssetListMap;
        private Dictionary<AssetStudioObject, string> _assetToContainerNameMap;

        public AssetDatabase()
        {
            _containerNameToAssetListMap = new Dictionary<string, List<PPtr<AssetStudioObject>>>();
            _assetToContainerNameMap = new Dictionary<AssetStudioObject, string>();
        }

        public void AddPptr(PPtr<AssetStudioObject> pptr, string key)
        {
            if (!_containerNameToAssetListMap.ContainsKey(key))
            {
                _containerNameToAssetListMap.Add(key, new List<PPtr<AssetStudioObject>>());
            }

            var list = _containerNameToAssetListMap[key];

            list.Add(pptr);

            if (pptr.TryGet(out var obj))
            {
                _assetToContainerNameMap[obj] = key;
            }
        }

        public string GetContainerName(AssetStudioObject obj)
        {
            return _assetToContainerNameMap[obj];
        }

        public PPtr<AssetStudioObject> Find(string containerName, RawPptr data)
        {
            var list = _containerNameToAssetListMap[containerName];

            var item = list.First(x => x.m_PathID == data.m_PathID);

            return item;
        }
    }
}
