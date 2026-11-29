namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::SimpleAllocMemoryPagePolicy</c>.</summary>
public sealed class BSScriptSimpleAllocMemoryPagePolicy : CommonLibObject
{
    internal BSScriptSimpleAllocMemoryPagePolicy(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptSimpleAllocMemoryPagePolicy? FromHandle(nint address) => address == 0 ? null : new BSScriptSimpleAllocMemoryPagePolicy(address);

    /// <summary><c>RE::BSScript::SimpleAllocMemoryPagePolicy::AllocatePage(unsigned int, RE::BSScript::IMemoryPagePolicy::NewPageStrategy, RE::BSTSmartPointer&lt;RE::BSScript::MemoryPage, RE::BSTSmartPointerAutoPtr&gt; &amp;)</c></summary>
    public int AllocatePage(uint sizeInBytes, int strategy, nint newPage) =>
        Bindings.BSScriptSimpleAllocMemoryPagePolicy.AllocatePage(Handle, sizeInBytes, strategy, newPage);

    /// <summary><c>RE::BSScript::SimpleAllocMemoryPagePolicy::DisposePage(RE::BSTSmartPointer&lt;RE::BSScript::MemoryPage, RE::BSTSmartPointerAutoPtr&gt; &amp;)</c></summary>
    public void DisposePage(nint oldPage) =>
        Bindings.BSScriptSimpleAllocMemoryPagePolicy.DisposePage(Handle, oldPage);

    /// <summary><c>RE::BSScript::SimpleAllocMemoryPagePolicy::GetLargestAvailablePage(RE::BSTSmartPointer&lt;RE::BSScript::MemoryPage, RE::BSTSmartPointerAutoPtr&gt; &amp;)</c></summary>
    public int GetLargestAvailablePage(nint newPage) =>
        Bindings.BSScriptSimpleAllocMemoryPagePolicy.GetLargestAvailablePage(Handle, newPage);

    /// <summary><c>RE::BSScript::SimpleAllocMemoryPagePolicy::MaximumPageSize() const</c></summary>
    public uint MaximumPageSize() =>
        Bindings.BSScriptSimpleAllocMemoryPagePolicy.MaximumPageSize(Handle);

    /// <summary><c>RE::BSScript::SimpleAllocMemoryPagePolicy::MaximumStackDepth() const</c></summary>
    public uint MaximumStackDepth() =>
        Bindings.BSScriptSimpleAllocMemoryPagePolicy.MaximumStackDepth(Handle);
}
