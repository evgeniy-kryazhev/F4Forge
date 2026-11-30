using System.Text.Json;
using System.Collections.Concurrent;

namespace F4Forge.Tests;

using F4Forge.Bridge;
using F4Forge.Configuration;
using F4Forge.Hosting;

// HelloWorld subscribes to real, process-wide SDK events.
[CollectionDefinition(nameof(PluginReloadTests), DisableParallelization = true)]
public sealed class PluginReloadCollection;

[Collection(nameof(PluginReloadTests))]
public sealed class PluginReloadTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("F4Forge-Reload-").FullName;
    private const string Target = @"Моды Ω\HelloWorld.dll";

    [Fact]
    public void RestartReloadsOnlyTheSelectedHelloWorldAndEachEventRunsOnce()
    {
        var targetPath = Deploy(Target, "original");
        Deploy(@"Other\HelloWorld.dll", "other");
        var log = new List<string>();
        var view = new RecordingView();
        using var loader = new PluginLoader(log.Add, view);
        loader.LoadDirectory(_root);
        loader.LoadDirectory(_root);
        var otherContext = view.Contexts[@"Other\HelloWorld.dll"];
        var oldContext = view.Contexts[Target];
        AssertDeliveries(log, "original");

        File.WriteAllBytes(targetPath, [0x4d, 0x5a]);
        Assert.True(loader.RequestReload(Target));
        loader.ProcessReloadCommands();
        Assert.Contains(log, line => line.Contains("Cannot reload"));
        AssertDeliveries(log, "original");

        foreach (var greeting in new[] { "replacement", "second replacement" })
        {
            Deploy(Target, greeting);
            Assert.True(loader.RequestReload(Target));
            Assert.True(loader.RequestReload(Target));
            loader.ProcessReloadCommands();
            loader.ProcessReloadCommands();
            Assert.Equal(2, loader.LoadedPluginCount);
            Assert.Single(log, line => line == $"Reloaded {targetPath}.");
            AssertDeliveries(log, greeting);
            Assert.Same(otherContext.Target, view.Contexts[@"Other\HelloWorld.dll"].Target);
        }
        for (var attempt = 0; attempt < 10 && oldContext.IsAlive; attempt++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        Assert.False(oldContext.IsAlive);
    }

    private string Deploy(string relativePath, string greeting)
    {
        var path = Path.Combine(_root, relativePath);
        var settings = Path.Combine(Path.GetDirectoryName(path)!, "HelloWorld.settings");
        Directory.CreateDirectory(settings);
        File.Copy(Path.Combine(AppContext.BaseDirectory, "HelloWorld.dll"), path, overwrite: true);
        File.WriteAllText(Path.Combine(settings, "Examples.HelloWorld.HelloWorldSettings.json"),
            JsonSerializer.Serialize(new { Greeting = greeting, LogKeyPresses = relativePath == Target }));
        return path;
    }

    [Fact]
    public async Task ReloadDrainsRunningCallbacksAndSkipsRetiredHandlersInAnOlderSnapshot()
    {
        using var inHandler = new ManualResetEventSlim();
        using var releaseHandler = new ManualResetEventSlim();
        using var snapshotTaken = new ManualResetEventSlim();
        using var releaseSnapshot = new ManualResetEventSlim();
        var log = new ConcurrentQueue<string>();
        using var blocker = Bridge.On<Events.TESLoadGameEvent>(Events.TESLoadGameEvent.Name, (_, _) =>
        {
            snapshotTaken.Set();
            Assert.True(releaseSnapshot.Wait(TimeSpan.FromSeconds(10)));
        });
        using var loader = new PluginLoader(line =>
        {
            log.Enqueue(line);
            if (line.Contains("Keyboard key pressed"))
            {
                inHandler.Set();
                Assert.True(releaseHandler.Wait(TimeSpan.FromSeconds(10)));
            }
        });
        Deploy(Target, "old");
        loader.LoadDirectory(_root);
        var button = new Events.ButtonEvent { Device = 0, IdCode = 30, Value = 1 };
        var inputDispatch = Task.Run(() => Bridge.Publish(Events.ButtonEvent.Name, null, button));
        var gameDispatch = Task.Run(() => Bridge.Publish(Events.TESLoadGameEvent.Name, null, new Events.TESLoadGameEvent()));
        try
        {
            Assert.True(inHandler.Wait(TimeSpan.FromSeconds(5)));
            Assert.True(snapshotTaken.Wait(TimeSpan.FromSeconds(5)));
            Deploy(Target, "new");
            Assert.True(loader.RequestReload(Target));
            loader.ProcessReloadCommands();
            Assert.DoesNotContain(log, line => line.StartsWith("Reloaded "));
            releaseHandler.Set();
            await inputDispatch;
            loader.ProcessReloadCommands();
            Assert.Contains(log, line => line.StartsWith("Reloaded "));
        }
        finally
        {
            releaseHandler.Set();
            releaseSnapshot.Set();
            await Task.WhenAll(inputDispatch, gameDispatch);
        }
        Assert.DoesNotContain("[INFO] [HelloWorld] old", log);
        Bridge.Publish(Events.TESLoadGameEvent.Name, null, new Events.TESLoadGameEvent());
        Assert.Single(log, line => line == "[INFO] [HelloWorld] new");
    }

    [Fact]
    public void FailedReplacementCanBeRetriedUsingTheSamePath()
    {
        var target = Deploy(Target, "old");
        var directory = Path.GetDirectoryName(target)!;
        var log = new List<string>();
        using var loader = new PluginLoader(log.Add);
        loader.LoadDirectory(_root);

        File.Copy(Path.Combine(AppContext.BaseDirectory, "Fixture.dll"), target, overwrite: true);
        File.Copy(Path.Combine(AppContext.BaseDirectory, "FixtureDependency.dll"), Path.Combine(directory, "FixtureDependency.dll"));
        File.WriteAllText(Path.Combine(directory, "fail-start"), "");
        Assert.True(loader.RequestReload(Target));
        loader.ProcessReloadCommands();
        Assert.Equal(0, loader.LoadedPluginCount);
        Assert.Contains(log, line => line.Contains("Fixture initialization failed"));
        Bridge.Publish("FailedPluginProbe", null, 1);

        Deploy(Target, "recovered");
        Assert.True(loader.RequestReload(Target));
        loader.ProcessReloadCommands();
        Assert.Equal(1, loader.LoadedPluginCount);
        log.Clear();
        Bridge.Publish(Events.TESLoadGameEvent.Name, null, new Events.TESLoadGameEvent());
        Assert.Equal(["[INFO] [HelloWorld] recovered"], log);
    }

    private static void AssertDeliveries(List<string> log, string greeting)
    {
        log.Clear();
        Bridge.Publish(Events.TESLoadGameEvent.Name, null, new Events.TESLoadGameEvent());
        var press = new Events.ButtonEvent { Device = 0, IdCode = 30, Value = 1 };
        Bridge.Publish(Events.ButtonEvent.Name, null, press);
        string[] expected =
        [
            "[INFO] [HelloWorld] " + greeting,
            "[INFO] [HelloWorld] other",
            "[INFO] [HelloWorld] Keyboard key pressed: 30"
        ];
        Assert.Equal(expected.Order(), log.Order());
    }

    private sealed class RecordingView : IConfigurationView
    {
        public Dictionary<string, WeakReference> Contexts { get; } = [];

        public void Attach(IReadOnlyList<PluginConfiguration> plugins)
        {
            foreach (var plugin in plugins)
            {
                var owner = plugin.Context.Owner!;
                var directory = Path.GetDirectoryName(owner.PluginPath)!;
                var relativePath = Path.Combine(Path.GetFileName(directory), Path.GetFileName(owner.PluginPath));
                Contexts[relativePath] = new WeakReference(owner);
            }
        }
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);
}
