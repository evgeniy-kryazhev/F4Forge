using System.Runtime.InteropServices;

namespace F4Forge.Bridge;

/// <summary>An owned C++ value returned by a binding. Dispose it on the appropriate engine thread.</summary>
public sealed unsafe class NativeValue : IDisposable
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct Header
    {
        internal nint Address;
        internal delegate* unmanaged[Cdecl]<nint, void> Destroy;
        internal nint Owner;
    }

    private nint _header;

    internal NativeValue() { }

    internal void Initialize(nint header) => _header = header;

    /// <summary>The address is valid until disposal. Coordinate uses and disposal on the owning thread.</summary>
    public nint Address
    {
        get
        {
            ObjectDisposedException.ThrowIf(_header == 0, this);
            return ((Header*)_header)->Address;
        }
    }

    /// <summary>Runs the native destructor and frees the result storage.</summary>
    public void Dispose()
    {
        var header = (Header*)Interlocked.Exchange(ref _header, 0);
        Release(header);
    }

    internal static void Release(Header* header)
    {
        if (header != null)
        {
            header->Destroy(header->Owner);
        }
    }
}
