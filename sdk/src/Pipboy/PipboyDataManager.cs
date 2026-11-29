namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyDataManager</c>.</summary>
public sealed class PipboyDataManager : CommonLibObject
{
    internal PipboyDataManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyDataManager? FromHandle(nint address) => address == 0 ? null : new PipboyDataManager(address);

    /// <summary><c>RE::PipboyDataManager::GetSingleton()</c></summary>
    public static PipboyDataManager? GetSingleton()
    {
        var result = Bindings.PipboyDataManager.GetSingleton();
        return PipboyDataManager.FromHandle(result);
    }
}
