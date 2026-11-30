namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkMemorySystem</c>.</summary>
public sealed class HkMemorySystem : CommonLibObject
{
    internal HkMemorySystem(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkMemorySystem? FromHandle(nint address) => address == 0 ? null : new HkMemorySystem(address);

    /// <summary><c>RE::hkMemorySystem::AdvanceFrame()</c></summary>
    public void AdvanceFrame() =>
        Bindings.HkMemorySystem.AdvanceFrame(Handle);

    /// <summary><c>RE::hkMemorySystem::GarbageCollect()</c></summary>
    public void GarbageCollect() =>
        Bindings.HkMemorySystem.GarbageCollect(Handle);

    /// <summary><c>RE::hkMemorySystem::GarbageCollectShared()</c></summary>
    public void GarbageCollectShared() =>
        Bindings.HkMemorySystem.GarbageCollectShared(Handle);

    /// <summary><c>RE::hkMemorySystem::GarbageCollectThread(RE::hkMemoryRouter&amp;)</c></summary>
    public void GarbageCollectThread(HkMemoryRouter router)
    {
        ArgumentNullException.ThrowIfNull(router);

        Bindings.HkMemorySystem.GarbageCollectThread(Handle, router.Handle);
    }

    /// <summary><c>RE::hkMemorySystem::GetAllocationCallStack(const void *, unsigned long long *, int &amp;, unsigned long long &amp;)</c></summary>
    public unsafe OwnedValue<HkResult> GetAllocationCallStack(nint ptr, nint callStack, ref int stackSize, ref ulong allocSize)
    {
        fixed (int* stackSizePointer = &stackSize)
        fixed (ulong* allocSizePointer = &allocSize)
        {
            var result = Bindings.HkMemorySystem.GetAllocationCallStack(
                Handle,
                ptr,
                callStack,
                (nint)stackSizePointer,
                (nint)allocSizePointer);
            return OwnedValue<HkResult>.Create(result, static address => new HkResult(address));
        }
    }

    /// <summary><c>RE::hkMemorySystem::GetDebugInterface()</c></summary>
    public nint GetDebugInterface() =>
        Bindings.HkMemorySystem.GetDebugInterface(Handle);

    /// <summary><c>RE::hkMemorySystem::GetHeapSoftLimit() const</c></summary>
    public int GetHeapSoftLimit() =>
        Bindings.HkMemorySystem.GetHeapSoftLimitOverload3366b8387baeecda(Handle);

    /// <summary><c>RE::hkMemorySystem::GetHeapSoftLimit(int)</c></summary>
    public OwnedValue<HkResult> GetHeapSoftLimit(int numBytes)
    {
        var result = Bindings.HkMemorySystem.GetHeapSoftLimitOverloada7a83b46ac503bc2(Handle, numBytes);
        return OwnedValue<HkResult>.Create(result, static address => new HkResult(address));
    }

    /// <summary><c>RE::hkMemorySystem::GetMemorySnapshot(RE::hkMemorySnapshot&amp;) const</c></summary>
    public OwnedValue<HkResult> GetMemorySnapshot(nint snapshot)
    {
        var result = Bindings.HkMemorySystem.GetMemorySnapshot(Handle, snapshot);
        return OwnedValue<HkResult>.Create(result, static address => new HkResult(address));
    }

    /// <summary><c>RE::hkMemorySystem::GetMemoryStatistics(RE::hkMemorySystem::MemoryStatistics &amp;)</c></summary>
    public void GetMemoryStatistics(nint arg0) =>
        Bindings.HkMemorySystem.GetMemoryStatistics(Handle, arg0);

    /// <summary><c>RE::hkMemorySystem::GetUncachedLockedHeapAllocator()</c></summary>
    public HkMemoryAllocator? GetUncachedLockedHeapAllocator()
    {
        var result = Bindings.HkMemorySystem.GetUncachedLockedHeapAllocator(Handle);
        return ShareLifetime(HkMemoryAllocator.FromHandle(result));
    }

    /// <summary><c>RE::hkMemorySystem::HeapCanAllocTotal(int)</c></summary>
    public bool HeapCanAllocTotal(int numBytes) =>
        Bindings.HkMemorySystem.HeapCanAllocTotal(Handle, numBytes);

    /// <summary><c>RE::hkMemorySystem::IsOk() const</c></summary>
    public uint IsOk() =>
        Bindings.HkMemorySystem.IsOk(Handle);

    /// <summary><c>RE::hkMemorySystem::MainInit(const RE::hkMemorySystem::FrameInfo &amp;, REX::TEnumSet&lt;RE::hkMemorySystem::FlagBits, int&gt;)</c></summary>
    public HkMemoryRouter? MainInit(nint info, nint flags)
    {
        var result = Bindings.HkMemorySystem.MainInit(Handle, info, flags);
        return ShareLifetime(HkMemoryRouter.FromHandle(result));
    }

    /// <summary><c>RE::hkMemorySystem::MainQuit(REX::TEnumSet&lt;RE::hkMemorySystem::FlagBits, int&gt;)</c></summary>
    public OwnedValue<HkResult> MainQuit(nint flags)
    {
        var result = Bindings.HkMemorySystem.MainQuit(Handle, flags);
        return OwnedValue<HkResult>.Create(result, static address => new HkResult(address));
    }

    /// <summary><c>RE::hkMemorySystem::PrintStatistics(RE::hkOstream&amp;) const</c></summary>
    public void PrintStatistics(nint ostr) =>
        Bindings.HkMemorySystem.PrintStatistics(Handle, ostr);

    /// <summary><c>RE::hkMemorySystem::SetHeapScrubValues(unsigned int, unsigned int)</c></summary>
    public void SetHeapScrubValues(uint allocValue, uint freeValue) =>
        Bindings.HkMemorySystem.SetHeapScrubValues(Handle, allocValue, freeValue);

    /// <summary><c>RE::hkMemorySystem::SolverCanAllocSingleBlock(int)</c></summary>
    public bool SolverCanAllocSingleBlock(int numBytes) =>
        Bindings.HkMemorySystem.SolverCanAllocSingleBlock(Handle, numBytes);

    /// <summary><c>RE::hkMemorySystem::ThreadInit(RE::hkMemoryRouter&amp;, const char *, REX::TEnumSet&lt;RE::hkMemorySystem::FlagBits, int&gt;)</c></summary>
    public void ThreadInit(HkMemoryRouter router, nint name, nint flags)
    {
        ArgumentNullException.ThrowIfNull(router);

        Bindings.HkMemorySystem.ThreadInit(Handle, router.Handle, name, flags);
    }

    /// <summary><c>RE::hkMemorySystem::ThreadQuit(RE::hkMemoryRouter&amp;, REX::TEnumSet&lt;RE::hkMemorySystem::FlagBits, int&gt;)</c></summary>
    public void ThreadQuit(HkMemoryRouter router, nint flags)
    {
        ArgumentNullException.ThrowIfNull(router);

        Bindings.HkMemorySystem.ThreadQuit(Handle, router.Handle, flags);
    }
}
