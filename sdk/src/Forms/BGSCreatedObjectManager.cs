namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Magic;

/// <summary>Typed view of <c>RE::BGSCreatedObjectManager</c>.</summary>
public sealed class BGSCreatedObjectManager : CommonLibObject
{
    internal BGSCreatedObjectManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSCreatedObjectManager? FromHandle(nint address) => address == 0 ? null : new BGSCreatedObjectManager(address);

    /// <summary><c>RE::BGSCreatedObjectManager::DecrementRef(RE::AlchemyItem*)</c></summary>
    public void DecrementRef(AlchemyItem? alchItem) =>
        Bindings.BGSCreatedObjectManager.DecrementRef(Handle, alchItem?.Handle ?? 0);

    /// <summary><c>RE::BGSCreatedObjectManager::GetSingleton()</c></summary>
    public static BGSCreatedObjectManager? GetSingleton()
    {
        var result = Bindings.BGSCreatedObjectManager.GetSingleton();
        return BGSCreatedObjectManager.FromHandle(result);
    }

    /// <summary><c>RE::BGSCreatedObjectManager::IncrementRef(RE::AlchemyItem*)</c></summary>
    public void IncrementRef(AlchemyItem? alchItem) =>
        Bindings.BGSCreatedObjectManager.IncrementRef(Handle, alchItem?.Handle ?? 0);
}
