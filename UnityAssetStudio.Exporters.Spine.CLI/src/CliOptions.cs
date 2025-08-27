using System.Collections.Generic;
using CommandLine;

namespace UnityAssetStudio.Exporters.Spine.CLI
{
    public sealed class CliOptions
    {
        [Option(
            'i',
            "input",
            Required = false,
            Default = null,
            HelpText = "Path entries that might consist:\n"
                + "- single folder path\n"
                + "- folder path and glob patterns\n"
                + "- single file path\n"
        )]
        public IEnumerable<string> Input { get; set; }

        [Option(
            'o',
            "output",
            Required = false,
            HelpText = "Path to directory where exported assets will be saved."
        )]
        public string OutputDirectoryPath { get; set; }

        [Option(
            "ext",
            Required = false,
            Default = false,
            HelpText = "Set to true if you want to export to Unity Engine. "
                + "It will append required extension to '.skel' and '.atlas' files ('.skel.bytes' and '.atlas.txt' accordingly). "
                + "However 3rd party 'spine viewer' apps will not be able to load atlas file because atlas file name became unrecognized."
        )]
        public bool AppendUnityExtension { get; set; }

        [Option(
            "sanitize",
            Required = false,
            Default = false,
            HelpText = "Determines if string sanitization is required (used for non ASCII characters in asset names)."
        )]
        public bool UseSanitizer { get; set; }

        [Option(
            "logging",
            Required = false,
            Default = true,
            HelpText = "Prints messages to console."
        )]
        public bool UseLogger { get; set; }

        [Option(
            "mode",
            Required = false,
            Default = CliMode.PrintAssets,
            HelpText = "Possible options are: 'BuildDependencies', 'PrintAssets', 'SaveAssets'."
        )]
        public CliMode Mode { get; set; }
    }
}
