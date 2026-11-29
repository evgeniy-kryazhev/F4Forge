namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpProcessContext</c>.</summary>
public sealed class HknpProcessContext : CommonLibObject
{
    internal HknpProcessContext(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpProcessContext? FromHandle(nint address) => address == 0 ? null : new HknpProcessContext(address);

    /// <summary><c>RE::hknpProcessContext::AddWorld(RE::hknpWorld*)</c></summary>
    public void AddWorld(HknpWorld? world) =>
        Bindings.HknpProcessContext.AddWorld(Handle, world?.Handle ?? 0);

    /// <summary><c>RE::hknpProcessContext::GetType()</c></summary>
    public nint GetNativeType() =>
        Bindings.HknpProcessContext.GetType(Handle);

    /// <summary><c>RE::hknpProcessContext::SetColorScheme(RE::hknpViewerColorScheme*)</c></summary>
    public void SetColorScheme(HknpViewerColorScheme? colorScheme) =>
        Bindings.HknpProcessContext.SetColorScheme(Handle, colorScheme?.Handle ?? 0);

    /// <summary><c>RE::hknpProcessContext::hknpProcessContext()</c></summary>
    public static OwnedValue<HknpProcessContext> Create()
    {
        var result = Bindings.HknpProcessContext.Create();
        return OwnedValue<HknpProcessContext>.Create(result, static address => new HknpProcessContext(address));
    }
}
