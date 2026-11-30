namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::ExtraMaterialSwap</c>.</summary>
public sealed class ExtraMaterialSwap : CommonLibObject
{
    internal ExtraMaterialSwap(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ExtraMaterialSwap? FromHandle(nint address) => address == 0 ? null : new ExtraMaterialSwap(address);

    /// <summary>Views the same native address as its primary BSExtraData base subobject.</summary>
    public BSExtraData AsBSExtraData() => ShareLifetime(new BSExtraData(Handle));

    /// <summary><c>RE::ExtraMaterialSwap::ExtraMaterialSwap()</c></summary>
    public static OwnedValue<ExtraMaterialSwap> Create()
    {
        var result = Bindings.ExtraMaterialSwap.Create();
        return OwnedValue<ExtraMaterialSwap>.Create(result, static address => new ExtraMaterialSwap(address));
    }
}
