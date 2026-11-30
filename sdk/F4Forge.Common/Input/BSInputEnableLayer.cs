namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSInputEnableLayer</c>.</summary>
public sealed class BSInputEnableLayer : CommonLibObject
{
    internal BSInputEnableLayer(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSInputEnableLayer? FromHandle(nint address) => address == 0 ? null : new BSInputEnableLayer(address);

    /// <summary><c>RE::BSInputEnableLayer::BSInputEnableLayer()</c></summary>
    public static OwnedValue<BSInputEnableLayer> Create()
    {
        var result = Bindings.BSInputEnableLayer.CreateOverloadcc854d4fdf6db6c3();
        return OwnedValue<BSInputEnableLayer>.Create(result, static address => new BSInputEnableLayer(address));
    }

    /// <summary><c>RE::BSInputEnableLayer::DecRef() const</c></summary>
    public uint DecRef() =>
        Bindings.BSInputEnableLayer.DecRef(Handle);

    /// <summary><c>RE::BSInputEnableLayer::IncRef() const</c></summary>
    public uint IncRef() =>
        Bindings.BSInputEnableLayer.IncRef(Handle);
}
