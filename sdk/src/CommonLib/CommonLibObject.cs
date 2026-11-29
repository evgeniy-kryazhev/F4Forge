namespace F4Forge.CommonLib;

using F4Forge.Bridge;

/// <summary>A view of one CommonLibF4 object or base subobject at its native address.</summary>
public abstract class CommonLibObject
{
    private readonly nint _address;
    private NativeValue? _storage;

    private protected CommonLibObject(nint address)
    {
        ArgumentOutOfRangeException.ThrowIfZero(address);
        _address = address;
    }

    /// <summary>The native address, valid while the object and any enclosing owned value are alive.</summary>
    public nint Handle
    {
        get
        {
            // A base or member can have a different address from the allocation that owns it.
            if (_storage is not null)
            {
                _ = _storage.Address;
            }
            return _address;
        }
    }

    internal void AttachStorage(NativeValue storage) => _storage = storage;

    private protected T ShareLifetime<T>(T view) where T : CommonLibObject?
    {
        if (view is not null)
        {
            view._storage = _storage;
        }
        return view;
    }
}
