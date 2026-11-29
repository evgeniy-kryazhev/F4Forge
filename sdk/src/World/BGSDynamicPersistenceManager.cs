namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSDynamicPersistenceManager</c>.</summary>
public sealed class BGSDynamicPersistenceManager : CommonLibObject
{
    internal BGSDynamicPersistenceManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSDynamicPersistenceManager? FromHandle(nint address) => address == 0 ? null : new BGSDynamicPersistenceManager(address);

    /// <summary><c>RE::BGSDynamicPersistenceManager::DemoteReference(RE::TESObjectREFR*, RE::TESForm*, bool)</c></summary>
    public bool DemoteReference(TESObjectREFR? refr, TESForm? owner, bool allowActors) =>
        Bindings.BGSDynamicPersistenceManager.DemoteReference(Handle, refr?.Handle ?? 0, owner?.Handle ?? 0, allowActors);

    /// <summary><c>RE::BGSDynamicPersistenceManager::GetSingleton()</c></summary>
    public static BGSDynamicPersistenceManager? GetSingleton()
    {
        var result = Bindings.BGSDynamicPersistenceManager.GetSingleton();
        return BGSDynamicPersistenceManager.FromHandle(result);
    }

    /// <summary><c>RE::BGSDynamicPersistenceManager::PromoteReference(RE::TESObjectREFR*, RE::TESForm*)</c></summary>
    public bool PromoteReference(TESObjectREFR? refr, TESForm? owner) =>
        Bindings.BGSDynamicPersistenceManager.PromoteReference(Handle, refr?.Handle ?? 0, owner?.Handle ?? 0);
}
