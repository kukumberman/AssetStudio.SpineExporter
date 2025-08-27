using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using AssetStudio;
using UnityAssetStudio.Exporters.Spine.Core;

namespace UnityAssetStudio.Exporters.Spine.CLI
{
    public sealed class Cli
    {
        private readonly CliOptions _options;

        private AssetBundleDependencyManager _assetBundleManager;

        public Cli(CliOptions options)
        {
            _options = options;
        }

        public void Execute()
        {
            var depsPath = Path.Combine(_options.OutputDirectoryPath, "deps.json");

            if (_options.Mode == CliMode.BuildDependencies)
            {
                new CliModeBuildDependencies(depsPath).Execute(_options.Input.ToArray());

                return;
            }

            try
            {
                _assetBundleManager = new AssetBundleDependencyManager(depsPath);
            }
            catch (Exception e)
            {
                Logger.Warning(
                    string.Format("Skipping AssetBundleDependencyManager ({0})", e.Message)
                );
                _assetBundleManager = null;
            }

            var files = GetFiles();

            foreach (var file in files)
            {
                ProcessFile(file);
            }
        }

        private readonly string[] _tempFileArray = new string[1];

        private void ProcessFile(string file)
        {
            _tempFileArray[0] = file;
            var files = IncludeDependencies(_tempFileArray);

            var assetManager = new AssetsManager();

            //var memoryBefore = GC.GetTotalMemory(true);

            assetManager.LoadFiles(files);

            var spineAssetReader = new SpineAssetReader(assetManager);
            spineAssetReader.Read();

            /*
            var memoryAfter = GC.GetTotalMemory(true);

            var memoryDifference = memoryAfter - memoryBefore;
            Logger.Info(
                string.Format(
                    "Loaded assets consumed {0} of RAM",
                    ValueFormatter.PrettyBytes(memoryDifference)
                )
            );
            */

            var skeletonAssets = spineAssetReader.GetSkeletonDataAssets();

            if (skeletonAssets.Count == 0)
            {
                goto FINALIZE;
            }

            Logger.Info(
                string.Format(
                    "Found {0} skeletons in {1}",
                    skeletonAssets.Count,
                    Path.GetFileName(file)
                )
            );

            var spineExporter = new SpineExporter(
                spineAssetReader.AssetDatabase,
                _options.AppendUnityExtension
            );

            if (_options.Mode == CliMode.PrintAssets)
            {
                var entries = skeletonAssets.Select(x => spineExporter.Read(x, false)).ToArray();

                new CliModePrintAssets().Execute(entries);
            }
            else if (_options.Mode == CliMode.SaveAssets)
            {
                new CliModeSaveAssets(_options, spineExporter).Execute(skeletonAssets);
            }

        FINALIZE:
            assetManager.Clear();
        }

        private string[] GetFiles()
        {
            var input = _options.Input as string[];

            if (input.Length == 0)
            {
                throw new ArgumentException();
            }

            if (input.Length == 1)
            {
                var files = CliUtility.GetFilesSingleArgument(input[0]);
                return files;
            }
            else
            {
                var files = CliUtility.FindFilesUsingGlob(input).ToArray();
                return files;
            }
        }

        private string[] IncludeDependencies(string[] files)
        {
            if (_assetBundleManager == null)
            {
                return files;
            }

            var list = new List<string>();

            foreach (var file in files)
            {
                var assetBundleName = Path.GetFileName(file);
                var directoryPath = Path.GetDirectoryName(file);

                var dependencyNames = _assetBundleManager.ResolveAllDependencies(assetBundleName);
                var dependencyPaths = dependencyNames.Select(x =>
                {
                    return Path.Combine(directoryPath, x);
                });

                list.Add(file);
                list.AddRange(dependencyPaths);
            }

            var hashSet = new HashSet<string>(list);

            var requiredFiles = hashSet.ToArray();

            return requiredFiles;
        }
    }
}
