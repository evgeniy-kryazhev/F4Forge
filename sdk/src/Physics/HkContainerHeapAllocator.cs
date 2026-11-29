namespace F4Forge.Physics;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::hkContainerHeapAllocator</c>.</summary>
public static class HkContainerHeapAllocator
{
    /// <summary><c>RE::hkContainerHeapAllocator::GetSingleton()</c></summary>
    public static HkContainerHeapAllocatorAllocator? GetSingleton()
    {
        var result = Bindings.HkContainerHeapAllocator.GetSingleton();
        return HkContainerHeapAllocatorAllocator.FromHandle(result);
    }
}
