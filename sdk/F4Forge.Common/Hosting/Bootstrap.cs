using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace F4Forge.Hosting;

using F4Forge.Bridge;
using F4Forge.Logging;
using F4Forge.Integrations.DMUI;

internal static unsafe class Bootstrap
{
    // Keep initialized plugins alive for the game session.
    private static PluginLoader? _loader;
    private static readonly Lock LogGate = new();

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    public static int Start(char* pluginDirectory)
    {
        if (pluginDirectory is null)
        {
            return 1;
        }

        try
        {
            var directory = new string(pluginDirectory);
            var logPath = Path.Combine(directory, "F4Forge", "Net.log");
            void WriteLog(string message) => Log(logPath, message);
            var coreLog = new PluginLogger("F4Forge", WriteLog);
            var loader = new PluginLoader(WriteLog, new ConfigurationMenu(coreLog.Warn));
            if (Interlocked.CompareExchange(ref _loader, loader, null) is not null)
            {
                return 1;
            }

            try
            {
                coreLog.Info("Starting F4Forge core.");
                var managedPluginDirectory = Path.GetFullPath(Path.Combine(directory, "..", "..", "F4Forge"));
                Bridge.ConnectNativeEvents(message => coreLog.Error(message), static () => _loader?.ProcessReloadCommands());
                loader.LoadDirectory(managedPluginDirectory);
                coreLog.Info($"Core startup complete. Loaded plugins: {loader.LoadedPluginCount}.");
                return 0;
            }
            catch (Exception exception)
            {
                coreLog.Error("Core startup failed.", exception);
                _loader = null;
                loader.Dispose();
                return 1;
            }
        }
        catch
        {
            // Exceptions must stay on the managed side of the F4SE entry point.
            return 1;
        }
    }

    private static void Log(string logPath, string message)
    {
        try
        {
            lock (LogGate)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);
                File.AppendAllText(logPath, $"{DateTimeOffset.UtcNow:O} {message}{Environment.NewLine}");
            }
        }
        catch (IOException)
        {
            // A log write failure must not interrupt discovery.
        }
        catch (UnauthorizedAccessException)
        {
            // The game directory may be read-only.
        }
    }
}
