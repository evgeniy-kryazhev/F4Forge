namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::ExtraStartingWorldOrCell</c>.</summary>
public sealed class ExtraStartingWorldOrCell : CommonLibObject
{
    internal ExtraStartingWorldOrCell(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ExtraStartingWorldOrCell? FromHandle(nint address) => address == 0 ? null : new ExtraStartingWorldOrCell(address);

    /// <summary>Views the same native address as its primary BSExtraData base subobject.</summary>
    public BSExtraData AsBSExtraData() => ShareLifetime(new BSExtraData(Handle));

    /// <summary><c>RE::ExtraStartingWorldOrCell::ExtraStartingWorldOrCell()</c></summary>
    public static OwnedValue<ExtraStartingWorldOrCell> Create()
    {
        var result = Bindings.ExtraStartingWorldOrCell.CreateOverload6c7e38d861d97af7();
        return OwnedValue<ExtraStartingWorldOrCell>.Create(result, static address => new ExtraStartingWorldOrCell(address));
    }

    /// <summary><c>RE::ExtraStartingWorldOrCell::ExtraStartingWorldOrCell(RE::TESForm*)</c></summary>
    public static OwnedValue<ExtraStartingWorldOrCell> Create(TESForm? form)
    {
        var result = Bindings.ExtraStartingWorldOrCell.CreateOverload36ff46ee034e2658(form?.Handle ?? 0);
        return OwnedValue<ExtraStartingWorldOrCell>.Create(result, static address => new ExtraStartingWorldOrCell(address));
    }
}
