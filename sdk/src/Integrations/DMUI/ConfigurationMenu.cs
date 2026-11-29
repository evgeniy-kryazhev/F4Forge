using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using F4Forge.Configuration;
using F4Forge.Bridge;
using Api = F4Forge.Bridge.Bindings.DMUI;
using Flags = F4Forge.Bridge.NativeEnums.DMUI__Constants;
using Host = F4Forge.Bridge.Bridge;

namespace F4Forge.Integrations.DMUI;

internal sealed unsafe class ConfigurationMenu(Action<string> warn) : IConfigurationView
{
    private ulong _client;
    private static long _nextCookie;
    private readonly Dictionary<(string Path, string Name), PluginPage> _pages = [];
    private IDisposable? _readySubscription;
    private bool _ready;

    public void Attach(IReadOnlyList<PluginConfiguration> plugins)
    {
        var active = new HashSet<PluginPage>();
        foreach (var plugin in plugins)
        {
            var key = (plugin.Context.Owner!.PluginPath, plugin.PluginName);
            if (!_pages.TryGetValue(key, out var page))
            {
                var occurrence = _pages.Keys.Count(existing => existing.Name == plugin.PluginName);
                page = new PluginPage(plugin.PluginName, occurrence);
                _pages.Add(key, page);
            }
            page.Bind(plugin);
            active.Add(page);
        }
        foreach (var page in _pages.Values)
        {
            if (!active.Contains(page))
            {
                page.Bind(null);
            }
        }
        _readySubscription ??= Host.On<int>("F4SE.PostPostLoad", (_, _) =>
        {
            _ready = true;
            RegisterPages();
        });
        if (_ready)
        {
            RegisterPages();
        }
    }

    private void RegisterPages()
    {
        foreach (var page in _pages.Values)
        {
            if (page.Registered || !page.HasSettings)
            {
                continue;
            }
            if (_client == 0 && (!Api.Host.IsAvailable() || !RegisterClient()))
            {
                return;
            }
            page.Register(_client, warn);
        }
    }

    private bool RegisterClient()
    {
        using var client = Api.ClientDescriptor.Create();
        fixed (byte* id = "f4forge"u8, name = "F4Forge"u8)
        {
            Api.ClientDescriptor.SetId(client.Address, (nint)id);
            Api.ClientDescriptor.SetDisplayName(client.Address, (nint)name);
            Api.ClientDescriptor.SetOrigin(client.Address, (uint)Flags.CLIENT_ORIGIN_BRIDGED);
            Api.ClientDescriptor.SetBridgeSourceLabel(client.Address, (nint)name);
            Api.ClientDescriptor.EnableOnHostReady(client.Address, true);
            Api.ClientDescriptor.EnableOnHostUnavailable(client.Address, true);
            ulong handle;
            var status = Api.HostAPI.RegisterClient(client.Address, (nint)(&handle));
            if (status != (uint)Flags.RESULT_OK)
            {
                warn($"DMUI client registration returned {status}.");
                return false;
            }
            _client = handle;
            return true;
        }
    }

    private sealed class PluginPage(string name, int occurrence)
    {
        private PageContent? _content;
        public bool HasSettings => _content?.Plugin.Context.Sections.Count > 0;
        public bool Registered { get; private set; }

        public void Bind(PluginConfiguration? plugin)
        {
            if (!ReferenceEquals(_content?.Plugin, plugin))
            {
                Volatile.Write(ref _content, plugin is null ? null : new PageContent(plugin));
            }
        }

        public void Register(ulong client, Action<string> warn)
        {
            // DMUI persists page IDs. Derive an ASCII ID from the assembly name, independently of other plugins.
            var nameBytes = Encoding.UTF8.GetBytes(name + "\0");
            var digest = SHA256.HashData(nameBytes);
            var id = Encoding.ASCII.GetBytes($"settings-{Convert.ToHexStringLower(digest.AsSpan(0, 16))}-{occurrence}\0");
            var cookie = (nint)Interlocked.Increment(ref _nextCookie);
            using var descriptor = Api.PageDescriptor.Create();
            var subscription = Host.On<Host.NativeCallback>(Events.DMUI_PageDescriptor_Draw, (_, call) =>
            {
                if ((nint)call.Arguments.Span[0] == cookie)
                {
                    var content = Volatile.Read(ref _content);
                    call.Reply = content?.Draw(client) ?? (uint)Flags.RESULT_OK;
                }
            });
            try
            {
                fixed (byte* pageId = id, displayName = nameBytes)
                {
                    Api.PageDescriptor.SetId(descriptor.Address, (nint)pageId);
                    Api.PageDescriptor.SetDisplayName(descriptor.Address, (nint)displayName);
                    Api.PageDescriptor.SetKind(descriptor.Address, (uint)Flags.PAGE_KIND_SETTINGS);
                    Api.PageDescriptor.SetUserData(descriptor.Address, cookie);
                    Api.PageDescriptor.EnableDraw(descriptor.Address, true);
                    ulong handle;
                    var status = Api.HostAPI.RegisterPage(client, descriptor.Address, (nint)(&handle));
                    Registered = status == (uint)Flags.RESULT_OK;
                    if (!Registered)
                    {
                        warn($"DMUI settings page registration for {name} returned {status}.");
                    }
                }
            }
            finally
            {
                if (!Registered)
                {
                    subscription.Dispose();
                }
            }
        }

    }

    private sealed class PageContent(PluginConfiguration plugin)
    {
        private readonly Dictionary<ConfigurationSection, SettingsGroup> _groups = [];
        public PluginConfiguration Plugin => plugin;

        public uint Draw(ulong client)
        {
            var owner = plugin.Context.Owner!;
            if (!owner.TryEnterCallback())
            {
                return (uint)Flags.RESULT_OK;
            }
            try
            {
                return DrawGroups(client);
            }
            finally
            {
                owner.ExitCallback();
            }
        }

        private uint DrawGroups(ulong client)
        {
            var sections = plugin.Context.Sections;
            foreach (var section in sections)
            {
                if (!_groups.TryGetValue(section, out var group))
                {
                    group = new SettingsGroup(plugin, section, _groups.Count);
                    _groups.Add(section, group);
                }
                var status = group.Draw(client, sections.Count > 1);
                if (status != (uint)Flags.RESULT_OK)
                {
                    return status;
                }
            }
            return (uint)Flags.RESULT_OK;
        }
    }

    private sealed class SettingsGroup
    {
        private readonly byte[] _heading;
        private readonly SettingEditor[] _editors;

        public SettingsGroup(PluginConfiguration plugin, ConfigurationSection section, int groupId)
        {
            _heading = Encoding.UTF8.GetBytes($"{section.Instance.GetType().Name}##group{groupId}\0");
            _editors = section.Properties.Select(property => new SettingEditor(plugin.Context, section.Instance,
                property.Name, property.PropertyType, Encoding.UTF8.GetBytes($"{property.Name}##{groupId}\0"))).ToArray();
        }

        public uint Draw(ulong client, bool showHeading)
        {
            if (showHeading)
            {
                fixed (byte* heading = _heading)
                {
                    uint open;
                    var status = Api.UIAPI.CollapsingHeader(client, (nint)heading, (uint)Flags.UI_TREE_NODE_FLAGS_DEFAULT_OPEN, (nint)(&open));
                    if (status != 0 || open == 0)
                    {
                        return status;
                    }
                }
            }
            foreach (var editor in _editors)
            {
                var status = editor.Draw(client);
                if (status != 0)
                {
                    return status;
                }
            }
            return 0;
        }
    }

    private sealed class SettingEditor(ConfigurationContext context, IConfiguration instance,
        string property, Type type, byte[] label)
    {
        private byte[] _buffer = new byte[512];
        private string? _modelText;
        private bool _invalid;

        public uint Draw(ulong client)
        {
            var value = context.GetValue(instance, property);
            fixed (byte* name = label)
            {
                uint changed;
                if (type == typeof(bool))
                {
                    uint selected = (bool)value! ? 1u : 0u;
                    var result = Api.UIAPI.Checkbox(client, (nint)name, (nint)(&selected), (nint)(&changed));
                    if (result == 0 && changed != 0)
                    {
                        context.SetValue(instance, property, selected != 0);
                    }
                    return result;
                }

                var isString = type == typeof(string);
                var text = isString ? (string?)value ?? string.Empty : JsonSerializer.Serialize(value, type);
                if (text != _modelText)
                {
                    var length = Encoding.UTF8.GetByteCount(text);
                    if (_buffer.Length < length + 256)
                    {
                        Array.Resize(ref _buffer, checked(length + 512));
                    }
                    Encoding.UTF8.GetBytes(text, _buffer);
                    _buffer[length] = 0;
                    _modelText = text;
                    _invalid = false;
                }
                else if (_buffer[^2] != 0)
                {
                    Array.Resize(ref _buffer, checked(_buffer.Length * 2));
                }

                // Keep a JSON draft across frames until Enter. Plain strings commit on every edit.
                var flags = isString ? 0u : (uint)Flags.UI_INPUT_TEXT_FLAGS_ENTER_RETURNS_TRUE;
                uint status;
                fixed (byte* buffer = _buffer)
                {
                    status = Api.UIAPI.InputText(client, (nint)name, (nint)buffer, (uint)_buffer.Length, flags, (nint)(&changed));
                }
                if (status != 0)
                {
                    return status;
                }
                if (changed != 0)
                {
                    var content = _buffer.AsSpan(0, Array.IndexOf(_buffer, (byte)0));
                    object? edit;
                    try
                    {
                        edit = isString ? Encoding.UTF8.GetString(content) : JsonSerializer.Deserialize(content, type);
                        _invalid = edit is null && type.IsValueType && Nullable.GetUnderlyingType(type) is null;
                    }
                    catch (JsonException)
                    {
                        edit = null;
                        _invalid = true;
                    }
                    if (!_invalid)
                    {
                        context.SetValue(instance, property, edit);
                        _modelText = null;
                    }
                }
                if (_invalid)
                {
                    ReadOnlySpan<byte> hint = "Enter a valid JSON value for this setting."u8;
                    fixed (byte* message = hint)
                    {
                        return Api.UIAPI.Text(client, (nint)message, (ulong)hint.Length);
                    }
                }
                return 0;
            }
        }
    }
}
