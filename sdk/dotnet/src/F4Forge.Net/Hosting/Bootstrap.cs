using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using F4Forge.Configuration;
using F4Forge.Configuration.DearModdingUi;
using F4Forge.Net.Diagnostics;
using F4Forge.Net.Interop;

namespace F4Forge.Net.Hosting;

internal static unsafe class Bootstrap
{
    private static PluginLoader? _loader;
    private static FrameworkConfiguration? _configuration;
    private static readonly object Gate = new();
    private static Task _cleanup = Task.CompletedTask;
    private static NativeChannel? _channel;

    [StructLayout(LayoutKind.Sequential)]
    internal struct Arguments
    {
        public ChannelBinding Channel;
        public char* Directory;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    public static int Start(Arguments* arguments)
    {
        try
        {
            if (arguments is null || arguments->Directory is null
                || arguments->Channel.Context == 0 || arguments->Channel.Call is null
                || arguments->Channel.Add is null || arguments->Channel.Remove is null)
            {
                return 1;
            }
            lock (Gate)
            {
                if (_channel is not null || !_cleanup.IsCompleted)
                {
                    return 1;
                }
                var f4sePluginDirectory = Path.GetFullPath(new string(arguments->Directory));
                var directory = Path.Combine(f4sePluginDirectory, "F4Forge");
                System.IO.Directory.CreateDirectory(directory);
                var channel = new NativeChannel(arguments->Channel);
                _channel = channel;
                void Report(string message) => Log(directory, message);
                _configuration = new FrameworkConfiguration(directory, Report,
                    Environment.GetEnvironmentVariable("F4FORGE_HOT_RELOAD") == "1");
                var configurationMenu = new ConfigurationMenu(channel, Report);
                configurationMenu.AttachFramework(_configuration);
                _loader = new PluginLoader(channel, channel, channel.Serializer, Report, Report,
                    _configuration.PluginHotReloadEnabled, configurationMenu);
                var managedPluginDirectory = Path.GetFullPath(Path.Combine(f4sePluginDirectory, "..", "..", "F4ForgeNet"));
                StartupApiReport.Log(channel, Report);
                _loader.LoadDirectory(managedPluginDirectory);
            }
            return 0;
        }
        catch (Exception exception)
        {
            try
            {
                System.Console.Error.WriteLine(exception);
                Cleanup();
            }
            catch
            {
                // Even cleanup failures must stay on the managed side of this boundary.
            }
            return 1;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    public static int Stop()
    {
        try
        {
            Cleanup();
            return 0;
        }
        catch
        {
            return 1;
        }
    }

    private static void Cleanup()
    {
        lock (Gate)
        {
            var loader = _loader;
            var configuration = _configuration;
            var channel = _channel;
            if (channel is null)
            {
                return;
            }
            try
            {
                configuration?.Dispose();
            }
            finally
            {
                try
                {
                    loader?.Dispose();
                }
                finally
                {
                    channel.DetachTransport();
                    _cleanup = Task.WhenAll(loader?.Completion ?? Task.CompletedTask, configuration?.Completion ?? Task.CompletedTask);
                    _channel = null;
                    _loader = null;
                    _configuration = null;
                }
            }
        }
    }

    private static void Log(string directory, string message)
    {
        try
        {
            File.AppendAllText(Path.Combine(directory, "Net.log"), $"{DateTimeOffset.UtcNow:O} {message}{Environment.NewLine}");
        }
        catch (Exception exception)
        {
            System.Console.Error.WriteLine($"{message}{Environment.NewLine}Logging failed: {exception.Message}");
        }
    }
}
