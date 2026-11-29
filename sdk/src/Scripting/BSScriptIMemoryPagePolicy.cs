namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::IMemoryPagePolicy</c>.</summary>
public sealed class BSScriptIMemoryPagePolicy : CommonLibObject
{
    internal BSScriptIMemoryPagePolicy(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIMemoryPagePolicy? FromHandle(nint address) => address == 0 ? null : new BSScriptIMemoryPagePolicy(address);

    /// <summary><c>RE::BSScript::IMemoryPagePolicy::AllocatePage(unsigned int, RE::BSScript::IMemoryPagePolicy::NewPageStrategy, RE::BSTSmartPointer&lt;RE::BSScript::MemoryPage, RE::BSTSmartPointerAutoPtr&gt; &amp;)</c></summary>
    public int AllocatePage(uint sizeInBytes, int strategy, nint newPage) =>
        Bindings.BSScriptIMemoryPagePolicy.AllocatePage(Handle, sizeInBytes, strategy, newPage);

    /// <summary><c>RE::BSScript::IMemoryPagePolicy::DisposePage(RE::BSTSmartPointer&lt;RE::BSScript::MemoryPage, RE::BSTSmartPointerAutoPtr&gt; &amp;)</c></summary>
    public void DisposePage(nint oldPage) =>
        Bindings.BSScriptIMemoryPagePolicy.DisposePage(Handle, oldPage);

    /// <summary><c>RE::BSScript::IMemoryPagePolicy::GetLargestAvailablePage(RE::BSTSmartPointer&lt;RE::BSScript::MemoryPage, RE::BSTSmartPointerAutoPtr&gt; &amp;)</c></summary>
    public int GetLargestAvailablePage(nint newPage) =>
        Bindings.BSScriptIMemoryPagePolicy.GetLargestAvailablePage(Handle, newPage);

    /// <summary><c>RE::BSScript::IMemoryPagePolicy::MaximumPageSize() const</c></summary>
    public uint MaximumPageSize() =>
        Bindings.BSScriptIMemoryPagePolicy.MaximumPageSize(Handle);

    /// <summary><c>RE::BSScript::IMemoryPagePolicy::MaximumStackDepth() const</c></summary>
    public uint MaximumStackDepth() =>
        Bindings.BSScriptIMemoryPagePolicy.MaximumStackDepth(Handle);
}
