using System.Diagnostics;
using System.Runtime.Versioning;
using Microsoft.Win32;

namespace F4Forge.Generator;

public static class WindowsHeaders
{
    [SupportedOSPlatform("windows")]
    public static IEnumerable<string> Find()
    {
        var environment = Environment.GetEnvironmentVariable("INCLUDE");
        if (!string.IsNullOrWhiteSpace(environment))
        {
            return environment.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        }

        return FindInstalled();
    }

    [SupportedOSPlatform("windows")]
    public static IEnumerable<string> FindInstalled()
    {
        var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        var locator = Path.Combine(programFiles, "Microsoft Visual Studio", "Installer", "vswhere.exe");
        if (!File.Exists(locator))
        {
            throw new FileNotFoundException("Run from a Visual Studio x64 developer shell or install the Visual C++ build tools.", locator);
        }
        var start = new ProcessStartInfo(locator)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        };
        foreach (var argument in new[] { "-latest", "-products", "*", "-requires", "Microsoft.VisualStudio.Component.VC.Tools.x86.x64", "-property", "installationPath" })
        {
            start.ArgumentList.Add(argument);
        }
        using var process = Process.Start(start) ?? throw new IOException("Could not start vswhere.");
        var installation = process.StandardOutput.ReadToEnd().Trim();
        process.WaitForExit();
        if (process.ExitCode != 0 || installation.Length == 0)
        {
            throw new DirectoryNotFoundException("Visual Studio x64 C++ tools were not found.");
        }
        var versionFile = Path.Combine(installation, "VC", "Auxiliary", "Build", "Microsoft.VCToolsVersion.default.txt");
        var version = File.ReadAllText(versionFile).Trim();
        var msvc = Path.Combine(installation, "VC", "Tools", "MSVC", version, "include");
        var kits = Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows Kits\Installed Roots", "KitsRoot10", null) as string;
        kits ??= Path.Combine(programFiles, "Windows Kits", "10");
        var sdk = Directory.GetDirectories(Path.Combine(kits, "Include"))
            .Where(directory => Version.TryParse(Path.GetFileName(directory), out _) &&
                File.Exists(Path.Combine(directory, "um", "Windows.h")) && File.Exists(Path.Combine(directory, "ucrt", "corecrt.h")))
            .OrderByDescending(directory => Version.Parse(Path.GetFileName(directory)))
            .FirstOrDefault() ?? throw new DirectoryNotFoundException("Windows SDK headers were not found.");
        return new[] { msvc, Path.Combine(sdk, "ucrt"), Path.Combine(sdk, "shared"), Path.Combine(sdk, "um"), Path.Combine(sdk, "winrt") };
    }
}
