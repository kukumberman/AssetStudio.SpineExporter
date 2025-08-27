using System.Collections.Generic;
using System.IO;
using AssetStudio;
using UnityAssetStudio.Exporters.Spine.Core;
using UnityAssetStudio.Exporters.Spine.Utility;

namespace UnityAssetStudio.Exporters.Spine.CLI
{
    public sealed class CliModeSaveAssets
    {
        private Dictionary<string, int> _visitedNamesMap = new Dictionary<string, int>();

        private readonly CliOptions _options;
        private readonly SpineExporter _spineExporter;
        private IStringSanitizer _stringSanitizer;

        public CliModeSaveAssets(CliOptions options, SpineExporter spineExporter)
        {
            _options = options;
            _spineExporter = spineExporter;
            _stringSanitizer = _options.UseSanitizer ? new Base64StringSanitizer() : null;
        }

        public void Execute(IReadOnlyList<MonoBehaviour> skeletonAssets)
        {
            foreach (var skeletonData in skeletonAssets)
            {
                var entry = _spineExporter.Read(skeletonData, true);

                Save(entry);

                entry.ExtractedSkeletonData.Dispose();
            }
        }

        private void Save(SpineExporter.Entry entry)
        {
            var skeletonData = entry.ExtractedSkeletonData;

            var baseAbsolutePath = Path.GetFullPath(_options.OutputDirectoryPath);
            var folderName = Path.GetFileNameWithoutExtension(entry.AssetBundleName);
            var skeletonName = skeletonData.Name;

            if (_stringSanitizer != null)
            {
                skeletonName = _stringSanitizer.Encode(skeletonName);
            }

            var assetDirectoryPath = Path.Combine(
                baseAbsolutePath,
                folderName,
                GetUniqueDirectoryName(skeletonName)
            );

            if (!Directory.Exists(assetDirectoryPath))
            {
                Directory.CreateDirectory(assetDirectoryPath);
            }

            var writer = new SpineAssetWriter(assetDirectoryPath, _stringSanitizer);

            writer.SaveSkeletonData(skeletonData);
        }

        private string GetUniqueDirectoryName(string name)
        {
            if (_visitedNamesMap.TryGetValue(name, out var count))
            {
                _visitedNamesMap[name] = count + 1;

                return string.Format("{0}_{1}", name, count);
            }
            else
            {
                _visitedNamesMap.Add(name, 1);

                return name;
            }
        }
    }
}
