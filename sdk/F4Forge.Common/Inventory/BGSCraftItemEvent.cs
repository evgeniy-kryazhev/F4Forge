namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Typed view of <c>RE::BGSCraftItemEvent</c>.</summary>
public sealed class BGSCraftItemEvent : CommonLibObject
{
    internal BGSCraftItemEvent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSCraftItemEvent? FromHandle(nint address) => address == 0 ? null : new BGSCraftItemEvent(address);

    /// <summary><c>RE::BGSCraftItemEvent::BGSCraftItemEvent(RE::TESObjectREFR*, RE::BGSLocation*, RE::TESForm*)</c></summary>
    public static OwnedValue<BGSCraftItemEvent> Create(TESObjectREFR? workbench, BGSLocation? location, TESForm? baseObject)
    {
        var result = Bindings.BGSCraftItemEvent.Create(workbench?.Handle ?? 0, location?.Handle ?? 0, baseObject?.Handle ?? 0);
        return OwnedValue<BGSCraftItemEvent>.Create(result, static address => new BGSCraftItemEvent(address));
    }

    /// <summary><c>RE::BGSCraftItemEvent::EVENT_INDEX()</c></summary>
    public static uint EVENTINDEX() =>
        Bindings.BGSCraftItemEvent.EVENTINDEX();
}
