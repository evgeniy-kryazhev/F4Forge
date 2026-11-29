namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::ExtraHealth</c>.</summary>
public sealed class ExtraHealth : CommonLibObject
{
    internal ExtraHealth(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ExtraHealth? FromHandle(nint address) => address == 0 ? null : new ExtraHealth(address);

    /// <summary>Views the same native address as its primary BSExtraData base subobject.</summary>
    public BSExtraData AsBSExtraData() => ShareLifetime(new BSExtraData(Handle));

    /// <summary><c>RE::ExtraHealth::ExtraHealth(float)</c></summary>
    public static OwnedValue<ExtraHealth> Create(float health)
    {
        var result = Bindings.ExtraHealth.Create(health);
        return OwnedValue<ExtraHealth>.Create(result, static address => new ExtraHealth(address));
    }
}
