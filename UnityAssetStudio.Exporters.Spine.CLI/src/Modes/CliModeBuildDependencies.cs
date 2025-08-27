using System.Collections.Generic;
using System.IO;
using AssetStudio;

namespace UnityAssetStudio.Exporters.Spine.CLI
{
    public sealed class CliModeBuildDependencies
    {
        private readonly string _outputDepsPath;

        private string[] _tempFileArray = new string[1];

        private List<AssetBundleEntry> _entries;

        public CliModeBuildDependencies(string outputDepsPath)
        {
            _outputDepsPath = outputDepsPath;
        }

        public void Execute(string[] args)
        {
            _entries = new List<AssetBundleEntry>();

            var files = CliUtility.FindFilesUsingGlob(args);

            foreach (var file in files)
            {
                ProcessFile(file);
            }

            AssetBundleDependencyManager.Serialize(_entries, _outputDepsPath);
        }

        private void ProcessFile(string file)
        {
            _tempFileArray[0] = file;

            var assetManager = new AssetsManager();
            assetManager.LoadFiles(_tempFileArray);

            foreach (var serializedFile in assetManager.assetsFileList)
            {
                var fileName = Path.GetFileName(serializedFile.originalPath);

                var entry = new AssetBundleEntry
                {
                    AssetBundleName = fileName,
                    CAB = serializedFile.fileName,
                    Dependencies = new List<string>(),
                };

                foreach (var fileIdentifier in serializedFile.m_Externals)
                {
                    var cabName = fileIdentifier.fileName;
                    entry.Dependencies.Add(cabName);
                }

                _entries.Add(entry);
            }

            assetManager.Clear();
        }
    }
}
