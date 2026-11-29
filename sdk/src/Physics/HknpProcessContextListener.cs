namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpProcessContextListener</c>.</summary>
public sealed class HknpProcessContextListener : CommonLibObject
{
    internal HknpProcessContextListener(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpProcessContextListener? FromHandle(nint address) => address == 0 ? null : new HknpProcessContextListener(address);

    /// <summary><c>RE::hknpProcessContextListener::GetProcess()</c></summary>
    public HkProcess? GetProcess()
    {
        var result = Bindings.HknpProcessContextListener.GetProcess(Handle);
        return ShareLifetime(HkProcess.FromHandle(result));
    }

    /// <summary><c>RE::hknpProcessContextListener::WorldAddedCallback(RE::hknpWorld*)</c></summary>
    public void WorldAddedCallback(HknpWorld? world) =>
        Bindings.HknpProcessContextListener.WorldAddedCallback(Handle, world?.Handle ?? 0);

    /// <summary><c>RE::hknpProcessContextListener::WorldRemovedCallback(RE::hknpWorld*)</c></summary>
    public void WorldRemovedCallback(HknpWorld? world) =>
        Bindings.HknpProcessContextListener.WorldRemovedCallback(Handle, world?.Handle ?? 0);
}
