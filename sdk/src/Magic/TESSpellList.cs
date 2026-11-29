namespace F4Forge.Magic;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESSpellList</c>.</summary>
public sealed class TESSpellList : CommonLibObject
{
    internal TESSpellList(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESSpellList? FromHandle(nint address) => address == 0 ? null : new TESSpellList(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESSpellList::AddSpell(RE::TESForm*)</c></summary>
    public bool AddSpell(TESForm? spell) =>
        Bindings.TESSpellList.AddSpell(Handle, spell?.Handle ?? 0);
}
