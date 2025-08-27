using System;
using System.Collections.Generic;
using System.IO;
using AssetStudio;
using Microsoft.Extensions.FileSystemGlobbing;

public static class CliUtility
{
    public static IReadOnlyList<string> FindFilesUsingGlob(string[] args)
    {
        if (args.Length == 0)
        {
            throw new ArgumentException();
        }

        var directory = args[0];

        var matcher = new Matcher();

        if (args.Length == 1)
        {
            matcher.AddInclude("*.*");
        }
        else
        {
            var includes = new string[args.Length - 1];
            Array.Copy(args, 1, includes, 0, includes.Length);

            foreach (var pattern in includes)
            {
                matcher.AddInclude(pattern);
            }
        }

        var files = matcher.GetResultsInFullPath(directory) as List<string>;

        Logger.Info(
            string.Format(
                "Found {0} assets using glob pattern match (see files below)",
                files.Count
            )
        );

        foreach (var file in files)
        {
            Logger.Info(file);
        }

        return files;
    }

    public static string[] GetFilesSingleArgument(string path)
    {
        var absPath = Path.GetFullPath(path);

        FileAttributes attr = File.GetAttributes(absPath);

        if (attr.HasFlag(FileAttributes.Directory))
        {
            var files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories);
            return files;
        }

        if (File.Exists(absPath))
        {
            var files = new string[] { absPath };
            return files;
        }

        throw new ArgumentException("Invalid input path argument");
    }
}
