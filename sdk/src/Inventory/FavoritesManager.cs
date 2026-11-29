namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::FavoritesManager</c>.</summary>
public sealed class FavoritesManager : CommonLibObject
{
    internal FavoritesManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static FavoritesManager? FromHandle(nint address) => address == 0 ? null : new FavoritesManager(address);

    /// <summary><c>RE::FavoritesManager::ClearCurrentAmmoCount()</c></summary>
    public void ClearCurrentAmmoCount() =>
        Bindings.FavoritesManager.ClearCurrentAmmoCount(Handle);

    /// <summary><c>RE::FavoritesManager::GetSingleton()</c></summary>
    public static FavoritesManager? GetSingleton()
    {
        var result = Bindings.FavoritesManager.GetSingleton();
        return FavoritesManager.FromHandle(result);
    }

    /// <summary><c>RE::FavoritesManager::IsComponentFavorite(const RE::TESBoundObject*)</c></summary>
    public bool IsComponentFavorite(TESBoundObject? component) =>
        Bindings.FavoritesManager.IsComponentFavorite(Handle, component?.Handle ?? 0);

    /// <summary><c>RE::FavoritesManager::UseQuickkeyItem(unsigned int)</c></summary>
    public bool UseQuickkeyItem(uint quickkeyIndex) =>
        Bindings.FavoritesManager.UseQuickkeyItem(Handle, quickkeyIndex);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveFavoriteMgrEventsComponentFavoriteEvent() =>
        Events.FavoriteMgrEventsComponentFavoriteEvent.ObserveFavoritesManager(Handle);
}
