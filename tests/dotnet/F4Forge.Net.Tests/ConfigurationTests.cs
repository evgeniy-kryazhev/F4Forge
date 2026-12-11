using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using F4Forge.Configuration;

namespace F4Forge.Net.Tests;

public sealed class ConfigurationTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "F4ForgeTests", Guid.NewGuid().ToString("N"));
    private readonly ConcurrentQueue<string> _errors = new();
    private string ConfigPath => Path.Combine(_directory, "Plugin.cfg");

    [Fact]
    public void StoreBindsSavesAndReloadsWithoutAFileBackend()
    {
        using var store = new TestConfigStore(_errors.Enqueue);
        var amount = store.Bind("Test", "Amount", (byte)5,
            new ConfigDescription("", new AcceptableValueRange<byte>(1, 10)));
        store.Start();
        Assert.Equal(5, store.Data[0]);

        amount.Value = 7;
        Assert.Equal(7, store.Data[0]);
        store.Data = [9];
        Assert.True(store.Reload());
        Assert.Equal(9, amount.Value);

        store.Data = [15];
        Assert.False(store.Reload());
        Assert.False(store.Save());
        Assert.Equal(9, amount.Value);
        Assert.Equal(15, store.Data[0]);
    }

    [Fact]
    public async Task FirstStartCreatesTheFileWithDeterministicMetadataAndDefaults()
    {
        using var config = Open();
        var damage = config.Bind("Gameplay", "DamageMultiplier", 1.5f,
            new ConfigDescription("Player damage multiplier\nSecond line", new AcceptableValueRange<float>(0.1f, 10.0f)));
        var enabled = config.Bind("General", "Enabled", true, "Enable the plugin");

        config.Start();

        Assert.Equal(1.5f, damage.DefaultValue);
        Assert.Equal(damage.DefaultValue, damage.Value);
        Assert.True(enabled.Value);
        var actual = File.ReadAllText(ConfigPath);
        Assert.Equal("""
            ## F4Forge plugin configuration

            [Gameplay]

            # Player damage multiplier
            # Second line
            # Type: Single
            # Default: 1.5
            # Range: 0.1 - 10
            DamageMultiplier = 1.5

            [General]

            # Enable the plugin
            # Type: Boolean
            # Default: true
            Enabled = true
            """.ReplaceLineEndings("\n") + "\n", actual);
        var writeTime = File.GetLastWriteTimeUtc(ConfigPath);
        Assert.True(config.Save());
        Assert.Equal(writeTime, File.GetLastWriteTimeUtc(ConfigPath));
        Assert.Empty(_errors);
        config.Dispose();
        await config.WatcherCompletion.WaitAsync(TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void SupportedValuesRoundTripIndependentlyOfCulture()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
            using (var config = Open())
            {
                BindValues(config, write: true);
                Assert.True(config.Save());
            }
            var file = File.ReadAllText(ConfigPath);
            Assert.Contains("Decimal = -123456789012345.6789012345", file);
            Assert.Contains("Double = -3.141592653589793", file);
            Assert.Contains(@" escapes \\ \"" \r\n\t\u0000 🐱 \uD800 ", file);
            Assert.Contains("Flags = Jump, Run", file);
            Assert.Contains("SignedZero = -0", file);

            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            using var loaded = Open();
            BindValues(loaded, write: false);
            var signedZero = loaded.Bind("Types", "SignedZero", 0.0);
            Assert.Equal(long.MinValue, BitConverter.DoubleToInt64Bits(signedZero.Value));
            Assert.Empty(_errors);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void RebindingKeepsTheOriginalEntryAndReportsTypeConflicts()
    {
        using var config = Open();
        var original = config.Bind("General", "Enabled", true, "Original");
        var duplicate = config.Bind(new ConfigDefinition("General", "Enabled"), false, new ConfigDescription("Ignored"));

        Assert.Same(original, duplicate);
        Assert.Equal("Original", duplicate.Description.Description);
        var conflict = Assert.Throws<InvalidOperationException>(() => config.Bind("General", "Enabled", 1));
        Assert.Contains("[General] Enabled", conflict.Message);
        Assert.Contains("Boolean", conflict.Message);
        Assert.Contains("Int32", conflict.Message);
        Assert.Throws<NotSupportedException>(() => config.Bind("General", "Values", new[] { 1 }));
    }

    [Fact]
    public void RejectsInvalidDefaultsAndAssignmentsAndRaisesEventsOnlyForChanges()
    {
        using var config = Open();
        var range = config.Bind("Game", "Damage", 1.5f,
            new ConfigDescription("", new AcceptableValueRange<float>(0.5f, 3f)));
        var options = new[] { "safe", "fast" };
        var list = config.Bind("Game", "Mode", "safe", new ConfigDescription("", new AcceptableValueList<string>(options)));
        options[0] = "invalid";
        var custom = config.Bind("Game", "Even", 4, new ConfigDescription("", new EvenValue()));
        var fileEvents = new List<ConfigEntryBase>();
        var rangeEvents = 0;
        config.SettingChanged += (sender, args) =>
        {
            Assert.Same(config, sender);
            fileEvents.Add(args.Entry);
        };
        range.SettingChanged += (sender, args) =>
        {
            Assert.Same(range, sender);
            Assert.Same(range, args.Entry);
            rangeEvents++;
        };
        Assert.Throws<ArgumentException>(() => config.Bind("Game", "Invalid", 3, new ConfigDescription("", new EvenValue())));
        Assert.Throws<ArgumentException>(() => config.Bind("Game", "WrongType", false, new ConfigDescription("", new EvenValue())));

        range.Value = float.NaN;
        range.Value = 3.1f;
        list.Value = "invalid";
        custom.Value = 3;
        Assert.Equal(1.5f, range.Value);
        Assert.Equal("safe", list.Value);
        Assert.Equal(4, custom.Value);
        Assert.Empty(fileEvents);
        Assert.Equal(4, _errors.Count);
        Assert.Contains(_errors, error => error.Contains("Range: 0.5 - 3", StringComparison.Ordinal));
        Assert.Contains(_errors, error => error.Contains("Allowed: \"safe\", \"fast\"", StringComparison.Ordinal));
        Assert.Contains(_errors, error => error.Contains("Even integers only.", StringComparison.Ordinal));

        range.Value = 3.0f;
        range.Value = 3.0f;
        range.ResetToDefault();
        list.Value = "fast";
        Assert.Equal(1.5f, range.Value);
        Assert.Equal(2, rangeEvents);
        Assert.Equal(new ConfigEntryBase[] { range, range, list }, fileEvents);
    }

    [Fact]
    public async Task AutomaticSaveCanBeDisabledAndProducesNoReloadEvents()
    {
        using var config = Open();
        var setting = config.Bind("General", "Setting", 1);
        var reloads = 0;
        config.ConfigReloaded += (_, _) => Interlocked.Increment(ref reloads);
        config.Start();

        setting.Value = 2;
        Assert.Contains("Setting = 2", File.ReadAllText(ConfigPath));
        config.SaveOnConfigSet = false;
        setting.Value = 3;
        Assert.Contains("Setting = 2", File.ReadAllText(ConfigPath));
        Assert.True(config.Save());
        Assert.Contains("Setting = 3", File.ReadAllText(ConfigPath));

        await Task.Delay(TimeSpan.FromSeconds(1));
        Assert.Equal(0, Volatile.Read(ref reloads));
        config.Dispose();
        await config.WatcherCompletion.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Empty(_errors);
    }

    [Theory]
    [InlineData("\r\n")]
    [InlineData("\n")]
    public void ManualReloadAppliesTheWholeSnapshotAndPreservesUnknownSettings(string newline)
    {
        using var config = Open();
        var level = config.Bind("Game", "Level", 2);
        var enabled = config.Bind("Game", "Enabled", false);
        var changes = new List<(int Level, bool Enabled)>();
        var reloads = 0;
        config.SettingChanged += (_, _) => changes.Add((level.Value, enabled.Value));
        config.ConfigReloaded += (_, _) => reloads++;
        Write("""
            ; full-line comment
            [Game]
            Level = 3
            Enabled = true
            Future = a#b; c = d
            [Other]
            Name = " an unknown \r\nvalue "
            """.ReplaceLineEndings(newline), bom: true);

        Assert.True(config.Reload());
        Assert.True(config.Reload());
        Assert.Equal(new[] { (3, true), (3, true) }, changes);
        Assert.Equal(1, reloads);
        Assert.True(config.Save());
        var generated = File.ReadAllText(ConfigPath);
        Assert.Contains("Future = a#b; c = d", generated);
        Assert.Contains("Name = \" an unknown \\r\\nvalue \"", generated);
        Assert.Equal(" an unknown \r\nvalue ", config.Bind("Other", "Name", "").Value);

        Write("[Game]\nEnabled = true\n");
        Assert.True(config.Reload());
        Assert.Equal(2, level.Value);
        Assert.True(enabled.Value);
        Assert.Empty(_errors);
    }

    [Theory]
    [InlineData("[Game]\nLevel = 3\nDamage = \n")]
    [InlineData("[Game]\nLevel = 3\nDamage = 90\n")]
    [InlineData("[Game]\nLevel = 3\nDamage = 2\nDamage = 2\n")]
    [InlineData("[Game]\nLevel = 3\nDamage = 2\nUnknown = \"incomplete\\")]
    [InlineData("[Game]\nLevel = 3\nDamage = 2\nbroken line\n")]
    public void InvalidReloadDoesNotApplyAnyValuesOrOverwriteTheFile(string invalid)
    {
        using var config = Open();
        var level = config.Bind("Game", "Level", 2);
        var damage = config.Bind("Game", "Damage", 1f,
            new ConfigDescription("", new AcceptableValueRange<float>(0, 10)));
        var events = 0;
        config.SettingChanged += (_, _) => events++;
        config.ConfigReloaded += (_, _) => events++;
        Assert.True(config.Save());
        Write(invalid);

        Assert.False(config.Reload());
        Assert.False(config.Save());
        Assert.Equal(invalid, File.ReadAllText(ConfigPath));
        Assert.Equal(2, level.Value);
        Assert.Equal(1f, damage.Value);
        Assert.Equal(0, events);
        Assert.Contains(_errors, error => error.Contains("Line ", StringComparison.Ordinal));

        Write("[Game]\nLevel = 3\nDamage = 2\n");
        Assert.True(config.Reload());
        Assert.Equal(3, level.Value);
        Assert.Equal(2f, damage.Value);
        Assert.Equal(3, events);
    }

    [Fact]
    public async Task InvalidStartupValuesDoNotCauseAutomaticRewrites()
    {
        const string invalid = "[Game]\nDamage = 90\n";
        Write(invalid);
        using var config = Open();
        var damage = config.Bind("Game", "Damage", 1f,
            new ConfigDescription("", new AcceptableValueRange<float>(0, 10)));
        var added = config.Bind("Game", "Added", false);
        Assert.Equal(1f, damage.Value);

        config.Start();
        added.Value = true;
        Assert.Equal(invalid, File.ReadAllText(ConfigPath));
        Assert.False(config.Save());
        Assert.Contains(_errors, error => error.Contains("Using the default for [Game] Damage", StringComparison.Ordinal));
        config.Dispose();
        await config.WatcherCompletion.WaitAsync(TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task WatcherRetriesLockedFilesAndHandlesRenameAndReplacement()
    {
        using var config = Open();
        var setting = config.Bind("Game", "Value", 1);
        var changed = new ConcurrentQueue<int>();
        config.SettingChanged += (_, _) => changed.Enqueue(setting.Value);
        config.Start();
        using (var locked = new FileStream(ConfigPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            await locked.WriteAsync("[Game]\nValue = "u8.ToArray());
            await locked.FlushAsync();
            await Task.Delay(TimeSpan.FromMilliseconds(600));
            Assert.Empty(changed);
            await locked.WriteAsync("7\n"u8.ToArray());
        }
        await WaitUntilAsync(() => changed.Contains(7));

        File.Move(ConfigPath, ConfigPath + ".backup");
        File.WriteAllText(ConfigPath + ".tmp", "[Game]\nValue = 8\n");
        File.Move(ConfigPath + ".tmp", ConfigPath);
        await WaitUntilAsync(() => changed.Contains(8));

        File.WriteAllText(ConfigPath + ".tmp", "[Game]\nValue = 9\n");
        File.Move(ConfigPath + ".tmp", ConfigPath, overwrite: true);
        await WaitUntilAsync(() => changed.Contains(9));
        Assert.Equal(new[] { 7, 8, 9 }, changed.ToArray());
        Assert.Empty(_errors);
        config.Dispose();
        await config.WatcherCompletion.WaitAsync(TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task AutomaticReloadRejectsAWholeInvalidSnapshotAndRecoversOnTheNextEdit()
    {
        using var config = Open();
        var first = config.Bind("Game", "First", 1);
        var second = config.Bind("Game", "Second", 2, new ConfigDescription("", new EvenValue()));
        var reloads = 0;
        var changes = 0;
        config.ConfigReloaded += (_, _) => Interlocked.Increment(ref reloads);
        config.SettingChanged += (_, _) => Interlocked.Increment(ref changes);
        config.Start();

        const string invalid = "[Game]\nFirst = 9\nSecond = 3\n";
        Write(invalid);
        await WaitUntilAsync(() => _errors.Any(error => error.Contains("Automatic reload failed", StringComparison.Ordinal)));
        Assert.Equal(1, first.Value);
        Assert.Equal(2, second.Value);
        Assert.Equal(0, Volatile.Read(ref changes));
        Assert.Equal(0, Volatile.Read(ref reloads));
        Assert.Equal(invalid, File.ReadAllText(ConfigPath));

        Write("[Game]\nFirst = 9\nSecond = 4\n");
        await WaitUntilAsync(() => Volatile.Read(ref reloads) == 1);
        Assert.Equal(9, first.Value);
        Assert.Equal(4, second.Value);
        Assert.Equal(2, Volatile.Read(ref changes));
        config.Dispose();
        await config.WatcherCompletion.WaitAsync(TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task DisposeCancelsDebouncedWorkAndDisablesEntryAccess()
    {
        using var config = Open();
        var setting = config.Bind("Game", "Value", 1);
        var changes = 0;
        config.SettingChanged += (_, _) => Interlocked.Increment(ref changes);
        config.Start();
        using (var locked = new FileStream(ConfigPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            await locked.WriteAsync("[Game]\nValue = 7\n"u8.ToArray());
            await locked.FlushAsync();
            config.Dispose();
            await config.WatcherCompletion.WaitAsync(TimeSpan.FromSeconds(5));
        }
        Write("[Game]\nValue = 8\n");
        Assert.Throws<ObjectDisposedException>(() => setting.Value = 2);
        Assert.Throws<ObjectDisposedException>(() => config.Reload());
        Assert.Throws<ObjectDisposedException>(() => config.Save());
        Assert.Equal(0, Volatile.Read(ref changes));
        Assert.Empty(_errors);
    }

    [Fact]
    public async Task ConcurrentOperationsKeepTheFileReadableAndHandlersCanReenter()
    {
        using var config = Open();
        config.SaveOnConfigSet = false;
        var first = config.Bind("Race", "First", 1);
        var second = config.Bind("Race", "Second", 2);
        Assert.True(config.Save());
        var otherThreadSawValue = false;
        first.SettingChanged += (_, _) =>
        {
            var read = Task.Run(() => first.Value);
            otherThreadSawValue = read.Wait(TimeSpan.FromSeconds(2)) && read.Result == 3;
        };
        first.Value = 3;
        Assert.True(otherThreadSawValue);
        await Task.WhenAll(
            Task.Run(() =>
            {
                for (var index = 0; index < 20; index++)
                {
                    second.Value = index;
                    config.Save();
                }
            }),
            Task.Run(() =>
            {
                for (var index = 0; index < 20; index++)
                {
                    config.Reload();
                    Assert.Same(first, config.Bind("Race", "First", -1));
                }
            })).WaitAsync(TimeSpan.FromSeconds(10));
        first.Value = 100;
        second.Value = 200;
        Assert.True(config.Save());

        using var loaded = Open();
        Assert.Equal(100, loaded.Bind("Race", "First", 0).Value);
        Assert.Equal(200, loaded.Bind("Race", "Second", 0).Value);
        Assert.Empty(Directory.GetFiles(_directory, "*.tmp"));
    }

    private static void BindValues(ConfigStore config, bool write)
    {
        Check("Boolean", true);
        Check("Byte", byte.MaxValue);
        Check("SByte", sbyte.MinValue);
        Check("Int16", short.MinValue);
        Check("UInt16", ushort.MaxValue);
        Check("Int32", int.MinValue);
        Check("UInt32", uint.MaxValue);
        Check("Int64", long.MinValue);
        Check("UInt64", ulong.MaxValue);
        Check("Single", 1.2345678f);
        Check("Double", -Math.PI);
        Check("Decimal", -123456789012345.6789012345m);
        Check("SignedZero", -0.0);
        Check("MaxSingle", float.MaxValue);
        Check("Infinity", double.PositiveInfinity);
        Check("NaN", float.NaN);
        Check("Mode", Mode.Fast);
        Check("Flags", Movement.Jump | Movement.Run);
        Check("UnnamedFlags", (Movement)ulong.MaxValue);
        Check("Empty", "");
        Check<string?>("Null", null, "previous");
        Check("LiteralNull", "null");
        Check("Text", " escapes \\ \" \r\n\t\0 🐱 \uD800 ");

        void Check<T>(string key, T expected, T fallback = default!)
        {
            var entry = config.Bind("Types", key, fallback);
            if (write)
            {
                entry.Value = expected;
            }
            else
            {
                Assert.Equal(expected, entry.Value);
            }
        }
    }

    private FileConfigStore Open() => new(ConfigPath, _errors.Enqueue);

    private void Write(string content, bool bom = false)
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(ConfigPath, content, new UTF8Encoding(bom));
    }

    private static async Task WaitUntilAsync(Func<bool> predicate)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        while (!predicate())
        {
            await Task.Delay(25, timeout.Token);
        }
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private sealed class EvenValue() : AcceptableValueBase(typeof(int))
    {
        public override bool IsValid(object? value) => value is int number && number % 2 == 0;
        public override string GetDescription() => "Even integers only.";
    }

    // A one-byte backend keeps this test independent of the CFG codec and filesystem.
    private sealed class TestConfigStore(Action<string> report) : ConfigStore("test memory", report)
    {
        internal byte[] Data { get; set; } = [];

        internal override byte[]? ReadSnapshot() => Data.Length == 0 ? null : Data;

        internal override IReadOnlyDictionary<ConfigDefinition, StoredValue> DecodeSnapshot(byte[] bytes) =>
            new Dictionary<ConfigDefinition, StoredValue>
            {
                [new ConfigDefinition("Test", "Amount")] = new(bytes[0].ToString(CultureInfo.InvariantCulture), "Byte 0")
            };

        internal override byte[] EncodeSnapshot(IReadOnlyDictionary<ConfigDefinition, StoredValue> raw,
            IEnumerable<ConfigEntryBase> entries) => [(byte)entries.Single().CurrentValue!];

        internal override bool WriteSnapshot(byte[] bytes, byte[]? expected, Func<Action, bool> commit) =>
            commit(() => Data = bytes);
    }

    private enum Mode : sbyte { Standard, Fast = -1 }

    [Flags]
    private enum Movement : ulong { None, Jump = 1, Run = 1UL << 63 }
}
