using System;
using CommandLine;
using NLog;

namespace UnityAssetStudio.Exporters.Spine.CLI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Parser.Default.ParseArguments<CliOptions>(args).WithParsed(Run);
        }

        private static void Run(CliOptions options)
        {
            if (string.IsNullOrEmpty(options.OutputDirectoryPath))
            {
                options.OutputDirectoryPath = Environment.CurrentDirectory;
            }

            InitLogger(options.UseLogger);

            new Cli(options).Execute();
        }

        private static void InitLogger(bool active)
        {
            var config = new NLog.Config.LoggingConfiguration();

            if (active)
            {
                var layout = "${time} [${level:uppercase=true}] ${message}";

                var logFile = new NLog.Targets.FileTarget("log-file")
                {
                    Layout = layout,
                    FileName = "log.txt",
                    DeleteOldFileOnStartup = true,
                };

                var logConsole = new NLog.Targets.ColoredConsoleTarget("log-console")
                {
                    Layout = layout,
                };

                config.AddRule(LogLevel.Info, LogLevel.Fatal, logFile);
                config.AddRule(LogLevel.Info, LogLevel.Fatal, logConsole);
            }
            else
            {
                config.AddRule(LogLevel.Off, LogLevel.Off, new NLog.Targets.NullTarget("null"));
            }

            LogManager.Configuration = config;

            var logger = LogManager.GetLogger("cli");
            AssetStudio.Logger.Default = new CliLogger(logger);
        }
    }
}
