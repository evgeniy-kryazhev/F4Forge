using System.Runtime.InteropServices;
using System.Collections.Concurrent;
using F4Forge.Net.Messaging;
using F4Forge.Net.Hosting;
using F4Forge.Net.Interop;

namespace F4Forge.Net.Tests;

public sealed partial class PluginDiscoveryTests : IDisposable
{
    private readonly NativeChannel _channel = new(Create());
    private readonly string _root = Path.Combine(Path.GetTempPath(), "F4ForgeTests", Guid.NewGuid().ToString("N"), "F4ForgeNet");

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Theory]
    [InlineData("")]
    [InlineData("Nested/AnotherLevel")]
    public async Task DiscoversDllWithoutManifestAndResolvesAdjacentDependency(string relativeDirectory)
    {
        var directory = DeployFixture(relativeDirectory);
        // Assembly discovery must not depend on the filename matching its folder or assembly name.
        File.Move(Path.Combine(directory, "Fixture.dll"), Path.Combine(directory, "AnyPluginName.DLL"));
        var errors = new List<string>();
        await using var loader = new PluginLoader(_channel, _channel, _channel.Serializer, errors.Add);

        loader.LoadDirectory(_root);

        Assert.Empty(errors);
        Assert.Equal(1, loader.Count);
        Assert.Equal(directory, _channel.Call<string>("fixture.directory", null));
        Assert.Equal("Dependency loaded Ω", _channel.Call<string>("fixture.echo", "Dependency loaded Ω"));
        Assert.Empty(Directory.GetFiles(_root, "*.json", SearchOption.AllDirectories));
    }

    [Fact]
    public async Task SkipsDependenciesSdkCopiesAndNativeDlls()
    {
        var directory = DeployFixture("");
        File.Copy(Path.Combine(AppContext.BaseDirectory, "F4Forge.Net.dll"),
            Path.Combine(directory, "F4Forge.Net.dll"));
        File.Copy(Path.Combine(AppContext.BaseDirectory, "F4Forge.TestTransport.dll"),
            Path.Combine(directory, "NativeDependency.dll"));
        var errors = new List<string>();
        await using var loader = new PluginLoader(_channel, _channel, _channel.Serializer, errors.Add);

        loader.LoadDirectory(_root);

        Assert.Equal(1, loader.Count);
        Assert.Empty(errors);
        Assert.Equal("Still works", _channel.Call<string>("fixture.echo", "Still works"));
    }

    [Fact]
    public async Task FailedPluginDoesNotPreventLoadingAnotherDll()
    {
        var failedDirectory = DeployFixture("A-Failed");
        File.WriteAllText(Path.Combine(failedDirectory, "fail-start"), "");
        var workingDirectory = DeployFixture("B-Working/Nested");
        var errors = new List<string>();
        await using var loader = new PluginLoader(_channel, _channel, _channel.Serializer, errors.Add);

        loader.LoadDirectory(_root);

        Assert.Equal(1, loader.Count);
        Assert.Single(errors);
        Assert.Contains(Path.Combine(failedDirectory, "Fixture.dll"), errors[0]);
        Assert.Equal(workingDirectory, _channel.Call<string>("fixture.directory", null));
    }

    [Fact]
    public async Task CreatesMissingPluginDirectory()
    {
        var errors = new List<string>();
        await using var loader = new PluginLoader(_channel, _channel, _channel.Serializer, errors.Add);

        loader.LoadDirectory(_root);

        Assert.True(Directory.Exists(_root));
        Assert.Equal(0, loader.Count);
        Assert.Empty(errors);
    }

    [Fact]
    public async Task HotReloadReplacesPluginAndKeepsOriginalDllsWritable()
    {
        var directory = DeployFixture("Reload");
        File.WriteAllText(Path.Combine(directory, "hot-reload-test"), "");
        var native = Path.Combine(directory, "F4Forge.TestTransport.dll");
        File.Copy(Path.Combine(AppContext.BaseDirectory, "F4Forge.TestTransport.dll"), native);
        var errors = new ConcurrentQueue<string>();
        await using var loader = new PluginLoader(_channel, _channel, _channel.Serializer, errors.Enqueue, hotReload: true);
        loader.LoadDirectory(_root);
        var first = _channel.Call<string>("fixture.generation", null);
        Assert.Equal(directory, _channel.Call<string>("fixture.directory", null));
        Assert.Equal("typed", _channel.Call<Dictionary<string, string>>("fixture.typed", new { Text = "typed" })["text"]);
        _channel.Call<int>("fixture.native-error-count", null);

        // A loaded native dependency must not pin the original deployment file.
        await WaitUntilAsync(() => CanOpenExclusively(native));
        var assembly = Path.Combine(directory, "Fixture.dll");
        await WaitUntilAsync(() => CanOpenExclusively(assembly));
        ReplaceAssembly(assembly);
        File.WriteAllText(Path.Combine(directory, "Fixture.pdb"), "deployment one");
        await WaitUntilAsync(() => loader.Count == 1 && DifferentGeneration(first));
        var second = _channel.Call<string>("fixture.generation", null);
        Assert.NotEqual(first, second);
        Assert.Contains(first, File.ReadAllLines(Path.Combine(directory, "hot-reload-disposed")));
        Assert.Equal("typed again", _channel.Call<Dictionary<string, string>>("fixture.typed", new { Text = "typed again" })["text"]);
        _channel.Call<int>("fixture.native-error-count", null);

        File.WriteAllText(Path.Combine(directory, "Fixture.pdb"), "deployment two");
        await WaitUntilAsync(() => loader.Count == 1 && DifferentGeneration(second));
        Assert.Contains(second, File.ReadAllLines(Path.Combine(directory, "hot-reload-disposed")));
        Assert.Equal(1, loader.Count);
        _channel.Call<int>("fixture.native-error-count", null);
        await loader.DisposeAsync();
        Assert.Empty(errors);
    }

    [Fact]
    public async Task ConfigReloadKeepsTheDllRunningAndSurvivesCollectiblePluginReplacement()
    {
        var directory = DeployFixture("Settings");
        File.WriteAllText(Path.Combine(directory, "hot-reload-test"), "");
        File.WriteAllText(Path.Combine(directory, "config-test"), "");
        var errors = new ConcurrentQueue<string>();
        await using var loader = new PluginLoader(_channel, _channel, _channel.Serializer, errors.Enqueue, hotReload: true);
        loader.LoadDirectory(_root);
        var generation = _channel.Call<string>("fixture.generation", null);
        var config = _channel.Call<string>("fixture.config-path", null)!;
        Assert.Equal(Path.Combine(_root, "Config"), Path.GetDirectoryName(config));
        Assert.True(File.Exists(config));
        Assert.Equal("Read", _channel.Call<string>("fixture.config-mode", null));
        Assert.Equal("0/0", _channel.Call<string>("fixture.config-changes", null));

        File.WriteAllText(config, "[Game]\nMode = Read, Write\n");
        await WaitUntilAsync(() => _channel.Call<string>("fixture.config-changes", null) == "1/1");
        Assert.Equal("Read, Write", _channel.Call<string>("fixture.config-mode", null));
        Assert.Equal(generation, _channel.Call<string>("fixture.generation", null));

        // The real loader starts a new generation only after collecting the previous load context.
        File.WriteAllText(Path.Combine(directory, "Fixture.pdb"), "new deployment");
        await WaitUntilAsync(() => loader.Count == 1 && DifferentGeneration(generation));
        var replacement = _channel.Call<string>("fixture.generation", null);
        Assert.Equal(config, _channel.Call<string>("fixture.config-path", null));
        Assert.Equal("Read, Write", _channel.Call<string>("fixture.config-mode", null));
        Assert.Equal("0/0", _channel.Call<string>("fixture.config-changes", null));
        Assert.Contains(generation, File.ReadAllLines(Path.Combine(directory, "hot-reload-disposed")));

        File.WriteAllText(config, "[Game]\nMode = Read\n");
        await WaitUntilAsync(() => _channel.Call<string>("fixture.config-changes", null) == "1/1");
        Assert.Equal("Read", _channel.Call<string>("fixture.config-mode", null));
        Assert.Equal(replacement, _channel.Call<string>("fixture.generation", null));
        Assert.Empty(errors);
    }

    [Fact]
    public void ConfigPathsDistinguishOriginalDeploymentsAndStayInsideTheConfigDirectory()
    {
        var first = PluginConfigPath.ForAssembly(_root, Path.Combine(_root, "One", "Same.dll"));
        var other = PluginConfigPath.ForAssembly(_root, Path.Combine(_root, "Two", "Same.dll"));
        Assert.NotEqual(first, other);
        Assert.Equal(Path.Combine(_root, "Config"), Path.GetDirectoryName(first));
        Assert.Equal(first, PluginConfigPath.ForAssembly(_root, Path.Combine(_root, "ONE", "Same.dll")));
        Assert.Throws<ArgumentException>(() =>
            PluginConfigPath.ForAssembly(_root, Path.Combine(_root, "..", "Outside.dll")));
    }

    [Fact]
    public async Task InvalidReplacementDoesNotStopRunningPlugin()
    {
        var directory = DeployFixture("Invalid");
        File.WriteAllText(Path.Combine(directory, "hot-reload-test"), "");
        var errors = new ConcurrentQueue<string>();
        await using var loader = new PluginLoader(_channel, _channel, _channel.Serializer, errors.Enqueue, hotReload: true);
        loader.LoadDirectory(_root);
        var first = _channel.Call<string>("fixture.generation", null);
        var assembly = Path.Combine(directory, "Fixture.dll");
        File.WriteAllBytes(assembly, [1, 2, 3]);
        await WaitUntilAsync(() => errors.Any(error => error.Contains("Invalid replacement", StringComparison.Ordinal)));
        Assert.Equal(first, _channel.Call<string>("fixture.generation", null));
        Assert.False(File.Exists(Path.Combine(directory, "hot-reload-disposed")));

        ReplaceAssembly(assembly);
        await WaitUntilAsync(() => loader.Count == 1 && DifferentGeneration(first));
    }

    [Fact]
    public async Task HotReloadWaitsForCleanupAndDoesNotOverlapGenerations()
    {
        var directory = DeployFixture("Slow");
        File.WriteAllText(Path.Combine(directory, "async-start"), "");
        File.WriteAllText(Path.Combine(directory, "ignore-cancellation"), "");
        var errors = new ConcurrentQueue<string>();
        var loader = new PluginLoader(_channel, _channel, _channel.Serializer, errors.Enqueue, hotReload: true);
        try
        {
            loader.LoadDirectory(_root);
            Assert.Equal(directory, _channel.Call<string>("fixture.starting", null));
            File.WriteAllText(Path.Combine(directory, "Fixture.pdb"), "first");
            await WaitUntilAsync(() => errors.Any(error => error.Contains("hot reload skipped", StringComparison.Ordinal)));
            Assert.Equal(0, loader.Count);
            Assert.Throws<MessageException>(() => _channel.Call<string>("fixture.starting", null));
            Assert.False(File.Exists(Path.Combine(directory, "disposed")));

            File.WriteAllText(Path.Combine(directory, "release-start"), "");
            await WaitUntilAsync(() => File.Exists(Path.Combine(directory, "disposed")));
            File.Delete(Path.Combine(directory, "async-start"));
            File.WriteAllText(Path.Combine(directory, "Fixture.pdb"), "second");
            await WaitUntilAsync(() => loader.Count == 1);
            Assert.Equal(directory, _channel.Call<string>("fixture.directory", null));
        }
        finally
        {
            File.WriteAllText(Path.Combine(directory, "release-start"), "");
            await loader.DisposeAsync();
        }
    }

    [Fact]
    public void ShadowCopyPreservesDeploymentLayoutAndDoesNotCopyGameAssets()
    {
        var directory = DeployFixture("Snapshot");
        var nested = Path.Combine(directory, "runtimes", "win-x64", "native");
        Directory.CreateDirectory(nested);
        File.WriteAllText(Path.Combine(nested, "Native.dll"), "native");
        File.WriteAllText(Path.Combine(directory, "settings.json"), "game data");
        var shadow = PluginFiles.CreateShadow(directory);
        try
        {
            Assert.NotEqual(directory, shadow);
            Assert.Equal("native", File.ReadAllText(Path.Combine(shadow, "runtimes", "win-x64", "native", "Native.dll")));
            Assert.False(File.Exists(Path.Combine(shadow, "settings.json")));
            var source = Path.Combine(directory, "Fixture.dll");
            var copied = Path.Combine(shadow, "Fixture.dll");
            Assert.Equal(File.ReadAllBytes(source), File.ReadAllBytes(copied));
            File.WriteAllBytes(source, [1, 2, 3]);
            Assert.NotEqual(File.ReadAllBytes(source).Length, File.ReadAllBytes(copied).Length);
        }
        finally
        {
            PluginFiles.DeleteShadow(shadow, _ => { });
        }
        Assert.False(Directory.Exists(shadow));
    }

    [Fact]
    public async Task WatcherDiscoversNewPluginsAndRemovesDeletedPlugins()
    {
        Directory.CreateDirectory(_root);
        var errors = new ConcurrentQueue<string>();
        await using var loader = new PluginLoader(_channel, _channel, _channel.Serializer, errors.Enqueue, hotReload: true);
        loader.LoadDirectory(_root);
        Assert.Equal(0, loader.Count);

        var directory = DeployFixture("Added");
        await WaitUntilAsync(() => loader.Count == 1);
        Assert.Equal(directory, _channel.Call<string>("fixture.directory", null));

        File.Delete(Path.Combine(directory, "Fixture.dll"));
        await WaitUntilAsync(() => loader.Count == 0);
        await WaitUntilAsync(() =>
        {
            try
            {
                _channel.Call<string>("fixture.directory", null);
                return false;
            }
            catch (MessageException error)
            {
                return error.Code == "method_not_found";
            }
        });

        ReplaceAssembly(Path.Combine(directory, "Fixture.dll"));
        await WaitUntilAsync(() => loader.Count == 1);
        Assert.Equal(directory, _channel.Call<string>("fixture.directory", null));
        Assert.Empty(errors);
    }

    private static void ReplaceAssembly(string path)
    {
        // Publish via rename so no observer sees an incompletely written PE.
        var staged = path + ".staged";
        File.Copy(Path.Combine(AppContext.BaseDirectory, "Fixture.dll"), staged, overwrite: true);
        File.Move(staged, path, overwrite: true);
    }

    private bool DifferentGeneration(string previous)
    {
        try
        {
            return _channel.Call<string>("fixture.generation", null) != previous;
        }
        catch (MessageException)
        {
            return false;
        }
    }

    private static bool CanOpenExclusively(string path)
    {
        try
        {
            using var stream = File.Open(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(25));
        while (!condition())
        {
            await Task.Delay(50, timeout.Token);
        }
    }

    private string DeployFixture(string relativeDirectory)
    {
        var directory = Path.GetFullPath(Path.Combine(_root, relativeDirectory));
        Directory.CreateDirectory(directory);
        foreach (var assembly in new[] { "Fixture.dll", "FixtureDependency.dll" })
        {
            File.Copy(Path.Combine(AppContext.BaseDirectory, assembly), Path.Combine(directory, assembly));
        }
        return directory;
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_root))
            {
                Directory.Delete(Path.GetDirectoryName(_root)!, recursive: true);
            }
        }
        finally
        {
            Destroy();
        }
    }
}
