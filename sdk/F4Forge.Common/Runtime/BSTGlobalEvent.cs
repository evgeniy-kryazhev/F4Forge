namespace F4Forge.Runtime;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSTGlobalEvent</c>.</summary>
public sealed class BSTGlobalEvent : CommonLibObject
{
    internal BSTGlobalEvent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTGlobalEvent? FromHandle(nint address) => address == 0 ? null : new BSTGlobalEvent(address);

    /// <summary><c>RE::BSTGlobalEvent::GetSingleton()</c></summary>
    public static BSTGlobalEvent? GetSingleton()
    {
        var result = Bindings.BSTGlobalEvent.GetSingleton();
        return BSTGlobalEvent.FromHandle(result);
    }
}
