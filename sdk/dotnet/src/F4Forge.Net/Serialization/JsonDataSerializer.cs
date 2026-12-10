using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace F4Forge.Net.Serialization;

/// <summary>The default UTF-8 JSON wire format.</summary>
public sealed class JsonDataSerializer : IDataSerializer
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
    private bool _hotReload;

    internal void EnableHotReload() => Volatile.Write(ref _hotReload, true);

    // In development mode do not let a long-lived options cache retain types
    // declared in a collectible plugin assembly. A distinct resolver also
    // prevents equivalent options from sharing the normal-mode metadata cache.
    private JsonSerializerOptions GetOptions() => Volatile.Read(ref _hotReload)
        ? new JsonSerializerOptions(JsonSerializerDefaults.Web) { TypeInfoResolver = new DefaultJsonTypeInfoResolver() }
        : Options;

    /// <inheritdoc />
    public string Format => "json";

    /// <inheritdoc />
    public byte[] Serialize<T>(T value)
    {
        return JsonSerializer.SerializeToUtf8Bytes(value, GetOptions());
    }

    /// <inheritdoc />
    public T Deserialize<T>(ReadOnlySpan<byte> data)
    {
        return JsonSerializer.Deserialize<T>(data, GetOptions())!;
    }
}
