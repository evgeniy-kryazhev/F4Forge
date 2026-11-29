namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSCullingProcess</c>.</summary>
public sealed class BSCullingProcess : CommonLibObject
{
    internal BSCullingProcess(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCullingProcess? FromHandle(nint address) => address == 0 ? null : new BSCullingProcess(address);

    /// <summary>Views the same native address as its primary NiCullingProcess base subobject.</summary>
    public NiCullingProcess AsNiCullingProcess() => ShareLifetime(new NiCullingProcess(Handle));

    /// <summary><c>RE::BSCullingProcess::AppendNonAccum(RE::NiAVObject*)</c></summary>
    public void AppendNonAccum(NiAVObject? arg0) =>
        Bindings.BSCullingProcess.AppendNonAccum(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::BSCullingProcess::TestBaseVisibility(RE::BSMultiBound*)</c></summary>
    public void TestBaseVisibilityOverload34db6c5a359f086d(nint bound) =>
        Bindings.BSCullingProcess.TestBaseVisibilityOverload34db6c5a359f086d(Handle, bound);

    /// <summary><c>RE::BSCullingProcess::TestBaseVisibility(RE::BSOcclusionPlane*)</c></summary>
    public void TestBaseVisibilityOverload57cf14311f61f38b(nint plane) =>
        Bindings.BSCullingProcess.TestBaseVisibilityOverload57cf14311f61f38b(Handle, plane);

    /// <summary><c>RE::BSCullingProcess::TestBaseVisibility(const RE::NiBound*)</c></summary>
    public void TestBaseVisibilityOverload703204ab439c5b61(nint bound) =>
        Bindings.BSCullingProcess.TestBaseVisibilityOverload703204ab439c5b61(Handle, bound);
}
