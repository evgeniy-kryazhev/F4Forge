namespace F4Forge.Inventory;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::EquippedWeaponData</c>.</summary>
public sealed class EquippedWeaponData : CommonLibObject
{
    internal EquippedWeaponData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static EquippedWeaponData? FromHandle(nint address) => address == 0 ? null : new EquippedWeaponData(address);

    /// <summary>Views the same native address as its primary EquippedItemData base subobject.</summary>
    public EquippedItemData AsEquippedItemData() => ShareLifetime(new EquippedItemData(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::EquippedWeaponData::SetupFireSounds(RE::Actor&amp;, RE::BGSObjectInstanceT&lt;RE::TESObjectWEAP&gt; &amp;)</c></summary>
    public void SetupFireSounds(Actor actor, nint weapon)
    {
        ArgumentNullException.ThrowIfNull(actor);

        Bindings.EquippedWeaponData.SetupFireSounds(Handle, actor.Handle, weapon);
    }
}
