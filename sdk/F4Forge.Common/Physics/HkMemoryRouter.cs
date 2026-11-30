namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkMemoryRouter</c>.</summary>
public sealed class HkMemoryRouter : CommonLibObject
{
    internal HkMemoryRouter(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkMemoryRouter? FromHandle(nint address) => address == 0 ? null : new HkMemoryRouter(address);

    /// <summary><c>RE::hkMemoryRouter::GetInstance()</c></summary>
    public static HkMemoryRouter GetInstance()
    {
        var result = Bindings.HkMemoryRouter.GetInstance();
        return new HkMemoryRouter(result);
    }

    /// <summary><c>RE::hkMemoryRouter::GetInstancePtr()</c></summary>
    public static HkMemoryRouter? GetInstancePtr()
    {
        var result = Bindings.HkMemoryRouter.GetInstancePtr();
        return HkMemoryRouter.FromHandle(result);
    }

    /// <summary><c>RE::hkMemoryRouter::GetStack()</c></summary>
    public HkLifoAllocator GetStack()
    {
        var result = Bindings.HkMemoryRouter.GetStack(Handle);
        return ShareLifetime(new HkLifoAllocator(result));
    }

    /// <summary><c>RE::hkMemoryRouter::ReplaceInstance(RE::hkMemoryRouter*)</c></summary>
    public static void ReplaceInstance(HkMemoryRouter? router) =>
        Bindings.HkMemoryRouter.ReplaceInstance(router?.Handle ?? 0);

    /// <summary><c>RE::hkMemoryRouter::SetDebug(RE::hkMemoryAllocator*)</c></summary>
    public void SetDebug(HkMemoryAllocator? val) =>
        Bindings.HkMemoryRouter.SetDebug(Handle, val?.Handle ?? 0);

    /// <summary><c>RE::hkMemoryRouter::SetHeap(RE::hkMemoryAllocator*)</c></summary>
    public void SetHeap(HkMemoryAllocator? val) =>
        Bindings.HkMemoryRouter.SetHeap(Handle, val?.Handle ?? 0);

    /// <summary><c>RE::hkMemoryRouter::SetSolver(RE::hkMemoryAllocator*)</c></summary>
    public void SetSolver(HkMemoryAllocator? val) =>
        Bindings.HkMemoryRouter.SetSolver(Handle, val?.Handle ?? 0);

    /// <summary><c>RE::hkMemoryRouter::SetTemp(RE::hkMemoryAllocator*)</c></summary>
    public void SetTemp(HkMemoryAllocator? val) =>
        Bindings.HkMemoryRouter.SetTemp(Handle, val?.Handle ?? 0);
}
