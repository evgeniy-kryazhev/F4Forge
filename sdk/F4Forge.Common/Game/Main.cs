namespace F4Forge.Game;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::Main</c>.</summary>
public sealed class Main : CommonLibObject
{
    internal Main(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static Main? FromHandle(nint address) => address == 0 ? null : new Main(address);

    /// <summary><c>RE::Main::GetLandLODRoot()</c></summary>
    public static NiNode? GetLandLODRoot()
    {
        var result = Bindings.Main.GetLandLODRoot();
        return NiNode.FromHandle(result);
    }

    /// <summary><c>RE::Main::GetObjectLODRoot()</c></summary>
    public static NiNode? GetObjectLODRoot()
    {
        var result = Bindings.Main.GetObjectLODRoot();
        return NiNode.FromHandle(result);
    }

    /// <summary><c>RE::Main::GetSingleton()</c></summary>
    public static Main? GetSingleton()
    {
        var result = Bindings.Main.GetSingleton();
        return Main.FromHandle(result);
    }

    /// <summary><c>RE::Main::GetWorldRootNode()</c></summary>
    public static nint GetWorldRootNode() =>
        Bindings.Main.GetWorldRootNode();

    /// <summary><c>RE::Main::ProcessEvent(const RE::PositionPlayerEvent&amp;, RE::BSTEventSource&lt;RE::PositionPlayerEvent&gt; *)</c></summary>
    public int ProcessEvent(nint @event, nint source) =>
        Bindings.Main.ProcessEvent(Handle, @event, source);

    /// <summary><c>RE::Main::QGameDataLoaded()</c></summary>
    public static bool QGameDataLoaded() =>
        Bindings.Main.QGameDataLoaded();

    /// <summary><c>RE::Main::QGameSystemsShouldUpdate()</c></summary>
    public static bool QGameSystemsShouldUpdate() =>
        Bindings.Main.QGameSystemsShouldUpdate();

    /// <summary><c>RE::Main::SetCameraFOV(float)</c></summary>
    public void SetCameraFOV(float fov) =>
        Bindings.Main.SetCameraFOV(Handle, fov);

    /// <summary><c>RE::Main::WorldRootCamera()</c></summary>
    public static NiCamera? WorldRootCamera()
    {
        var result = Bindings.Main.WorldRootCamera();
        return NiCamera.FromHandle(result);
    }
}
