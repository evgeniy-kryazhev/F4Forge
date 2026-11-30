namespace F4Forge.Bridge;

/// <summary>An owned C++ value returned by a binding. Dispose it on the appropriate engine thread.</summary>
public sealed class NativeValue : IDisposable
{
    private nint _address;

    internal NativeValue() { }

    internal void Initialize(nint address) => _address = address;

    /// <summary>The address is valid until disposal. Coordinate uses and disposal on the owning thread.</summary>
    public nint Address
    {
        get
        {
            var address = Volatile.Read(ref _address);
            ObjectDisposedException.ThrowIf(address == 0, this);
            return address;
        }
    }

    /// <summary>Runs the native destructor and frees the result storage.</summary>
    public void Dispose()
    {
        Release(Interlocked.Exchange(ref _address, 0));
    }

    internal static void Release(nint address)
    {
        if (address != 0)
        {
            Bridge.InvokeVoid("Bridge.ReleaseOwnedValue", (BridgeArgument)address);
        }
    }
}
