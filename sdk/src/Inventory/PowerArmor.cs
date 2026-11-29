namespace F4Forge.Inventory;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Operations on <c>RE::PowerArmor</c>.</summary>
public static class PowerArmor
{
    /// <summary><c>RE::PowerArmor::ActorInPowerArmor(const RE::Actor&amp;)</c></summary>
    public static bool ActorInPowerArmor(Actor actor)
    {
        ArgumentNullException.ThrowIfNull(actor);

        return Bindings.PowerArmor.ActorInPowerArmor(actor.Handle);
    }

    /// <summary><c>RE::PowerArmor::GetArmorKeyword()</c></summary>
    public static BGSKeyword? GetArmorKeyword()
    {
        var result = Bindings.PowerArmor.GetArmorKeyword();
        return BGSKeyword.FromHandle(result);
    }

    /// <summary><c>RE::PowerArmor::GetBatteryKeyword()</c></summary>
    public static BGSKeyword? GetBatteryKeyword()
    {
        var result = Bindings.PowerArmor.GetBatteryKeyword();
        return BGSKeyword.FromHandle(result);
    }

    /// <summary><c>RE::PowerArmor::GetDefaultBatteryObject()</c></summary>
    public static TESAmmo? GetDefaultBatteryObject()
    {
        var result = Bindings.PowerArmor.GetDefaultBatteryObject();
        return TESAmmo.FromHandle(result);
    }

    /// <summary><c>RE::PowerArmor::GetNewBatteryCapacity()</c></summary>
    public static nint GetNewBatteryCapacity() =>
        Bindings.PowerArmor.GetNewBatteryCapacity();

    /// <summary><c>RE::PowerArmor::IsPowerArmorBattery(const RE::TESBoundObject*)</c></summary>
    public static bool IsPowerArmorBattery(TESBoundObject? itemData) =>
        Bindings.PowerArmor.IsPowerArmorBattery(itemData?.Handle ?? 0);

    /// <summary><c>RE::PowerArmor::PlayerInPowerArmor()</c></summary>
    public static bool PlayerInPowerArmor() =>
        Bindings.PowerArmor.PlayerInPowerArmor();

    /// <summary><c>RE::PowerArmor::SyncFurnitureVisualsToInventory(RE::TESObjectREFR*, bool, RE::BGSInventoryItem*, bool)</c></summary>
    public static void SyncFurnitureVisualsToInventory(
        TESObjectREFR? furniture,
        bool force3DUpdate,
        BGSInventoryItem? tempItemToAdd,
        bool hideCore) =>
        Bindings.PowerArmor.SyncFurnitureVisualsToInventory(
            furniture?.Handle ?? 0,
            force3DUpdate,
            tempItemToAdd?.Handle ?? 0,
            hideCore);
}
