namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESContainer</c>.</summary>
public sealed class TESContainer : CommonLibObject
{
    internal TESContainer(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESContainer? FromHandle(nint address) => address == 0 ? null : new TESContainer(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESContainer::AddObject(RE::TESBoundObject*, int, RE::TESForm*)</c></summary>
    public bool AddObject(TESBoundObject? @object, int count, TESForm? owner) =>
        Bindings.TESContainer.AddObject(Handle, @object?.Handle ?? 0, count, owner?.Handle ?? 0);

    /// <summary><c>RE::TESContainer::AddObjectsToContainer(std::map&lt;RE::TESBoundObject *, int, std::less&lt;RE::TESBoundObject *&gt;, std::allocator&lt;std::pair&lt;RE::TESBoundObject *const, int&gt;&gt;&gt; &amp;, RE::TESForm*)</c></summary>
    public bool AddObjectsToContainer(nint objects, TESForm? owner) =>
        Bindings.TESContainer.AddObjectsToContainer(Handle, objects, owner?.Handle ?? 0);

    /// <summary><c>RE::TESContainer::CopyObjectList(const std::vector&lt;RE::ContainerObject *, std::allocator&lt;RE::ContainerObject *&gt;&gt; &amp;)</c></summary>
    public void CopyObjectList(nint copiedData) =>
        Bindings.TESContainer.CopyObjectList(Handle, copiedData);

    /// <summary><c>RE::TESContainer::ForEachContainerObject(std::function&lt;bool (RE::ContainerObject &amp;)&gt;) const</c></summary>
    public void ForEachContainerObject(nint fn) =>
        Bindings.TESContainer.ForEachContainerObject(Handle, fn);
}
