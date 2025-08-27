using System.Collections.Generic;
using System.Linq;
using AssetStudio;
using UnityAssetStudio.Exporters.Spine.Core;

namespace UnityAssetStudio.Exporters.Spine.CLI
{
    public sealed class CliModePrintAssets
    {
        public void Execute(IReadOnlyList<SpineExporter.Entry> entries)
        {
            var groupedByBundle = entries
                .GroupBy(x => x.AssetBundleName)
                .ToDictionary(group => group.Key, group => group.ToArray());

            foreach (var kvp in groupedByBundle)
            {
                var bundleName = kvp.Key;
                var array = kvp.Value;

                Logger.Info(
                    string.Format("Found {0} skeleton(s) in {1}", array.Length, bundleName)
                );

                foreach (var entry in array)
                {
                    PrintEntry(entry);
                }
            }
        }

        private static void PrintEntry(SpineExporter.Entry entry)
        {
            var skeletonData = entry.SkeletonData;

            var list = GetReferencedObjects(skeletonData);

            foreach (var item in list)
            {
                Logger.Info(
                    string.Format(
                        "\t{0} ({1} | m_PathID: {2})",
                        item.m_Name,
                        item.type,
                        item.m_PathID
                    )
                );
            }
        }

        private static IEnumerable<NamedObject> GetReferencedObjects(SkeletonDataAsset skeletonData)
        {
            yield return skeletonData.skeletonJSON;

            foreach (var spineAtlas in skeletonData.atlasAssets)
            {
                yield return spineAtlas.atlasFile;

                foreach (var material in spineAtlas.materials)
                {
                    var texture = SpineExporter.FindTexture(material);

                    if (texture != null)
                    {
                        yield return texture;
                    }
                }
            }
        }
    }
}
