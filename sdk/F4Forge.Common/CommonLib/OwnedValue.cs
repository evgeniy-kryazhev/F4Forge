namespace F4Forge.CommonLib;

using F4Forge.Bridge;

/// <summary>A CommonLibF4 value returned by value. Dispose on the engine thread that owns it.</summary>
public sealed class OwnedValue<T> : IDisposable where T : CommonLibObject
{
    private readonly NativeValue _storage;

    private OwnedValue(NativeValue storage, T value)
    {
        _storage = storage;
        Value = value;
        value.AttachStorage(storage);
    }

    /// <summary>The typed view of the native result. Use it only while this owner is alive.</summary>
    public T Value { get; }

    internal static OwnedValue<T> Create(NativeValue storage, Func<nint, T> wrap)
    {
        try
        {
            return new OwnedValue<T>(storage, wrap(storage.Address));
        }
        catch
        {
            storage.Dispose();
            throw;
        }
    }

    /// <summary>Destroys the value and releases the native storage.</summary>
    public void Dispose() => _storage.Dispose();
}
