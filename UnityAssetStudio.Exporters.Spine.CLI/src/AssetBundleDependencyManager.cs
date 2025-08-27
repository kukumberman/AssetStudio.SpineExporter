using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AssetStudio;
using Newtonsoft.Json;

namespace UnityAssetStudio.Exporters.Spine.CLI
{
    public sealed class AssetBundleDependencyManager
    {
        private IReadOnlyList<AssetBundleEntry> _entries;

        private Dictionary<string, AssetBundleEntry> _bundleMap;
        private Dictionary<string, AssetBundleEntry> _cabMap;

        private Queue<string> _queue = new Queue<string>(100);
        private HashSet<string> _visited = new HashSet<string>(100);

        public AssetBundleDependencyManager(string path)
        {
            _entries = Deserialize(path);
            BuildDict();
        }

        public AssetBundleDependencyManager(IReadOnlyList<AssetBundleEntry> entries)
        {
            _entries = entries;
            BuildDict();
        }

        public IEnumerable<string> ResolveAllDependencies(string assetBundleName)
        {
            if (!_bundleMap.TryGetValue(assetBundleName, out var entry))
            {
                throw new ArgumentException();
            }

            _queue.Clear();
            _visited.Clear();

            foreach (var item in entry.Dependencies)
            {
                _queue.Enqueue(item);
            }

            while (_queue.Count > 0)
            {
                var cab = _queue.Dequeue();

                if (_visited.Contains(cab))
                {
                    continue;
                }

                _visited.Add(cab);

                if (!_cabMap.TryGetValue(cab, out var dependencyEntry))
                {
                    Logger.Warning(
                        string.Format(
                            "Asset bundle '\"CAB\": \"{0}\"' not found while resolving {1}",
                            cab,
                            assetBundleName
                        )
                    );
                    continue;
                }

                yield return dependencyEntry.AssetBundleName;

                foreach (var item in dependencyEntry.Dependencies)
                {
                    _queue.Enqueue(item);
                }
            }
        }

        private void BuildDict()
        {
            _bundleMap = _entries.ToDictionary(x => x.AssetBundleName, x => x);
            _cabMap = _entries.ToDictionary(x => x.CAB, x => x);
        }

        public static void Serialize(IReadOnlyList<AssetBundleEntry> entries, string path)
        {
            var json = JsonConvert.SerializeObject(entries, Formatting.Indented);
            File.WriteAllText(path, json);
        }

        public static IReadOnlyList<AssetBundleEntry> Deserialize(string path)
        {
            var json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<AssetBundleEntry[]>(json);
        }
    }

    public sealed class AssetBundleEntry
    {
        public string AssetBundleName;
        public string CAB;
        public List<string> Dependencies;
    }
}
