namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkProcessContext</c>.</summary>
public sealed class HkProcessContext : CommonLibObject
{
    internal HkProcessContext(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkProcessContext? FromHandle(nint address) => address == 0 ? null : new HkProcessContext(address);

    /// <summary><c>RE::hkProcessContext::GetType()</c></summary>
    public nint GetNativeType() =>
        Bindings.HkProcessContext.GetType(Handle);

    /// <summary><c>RE::hkProcessContext::SetOwner(RE::hkVisualDebugger*)</c></summary>
    public void SetOwner(HkVisualDebugger? owner) =>
        Bindings.HkProcessContext.SetOwner(Handle, owner?.Handle ?? 0);
}
