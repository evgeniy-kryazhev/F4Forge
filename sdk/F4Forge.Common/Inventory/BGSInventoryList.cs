namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Handles;

/// <summary>Typed view of <c>RE::BGSInventoryList</c>.</summary>
public sealed class BGSInventoryList : CommonLibObject
{
    internal BGSInventoryList(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSInventoryList? FromHandle(nint address) => address == 0 ? null : new BGSInventoryList(address);

    /// <summary><c>RE::BGSInventoryList::AddItem2(RE::TESBoundObject*, unsigned int, RE::ExtraDataList*, unsigned short)</c></summary>
    public void AddItem2(TESBoundObject? @object, uint count, ExtraDataList? extra, ushort flags) =>
        Bindings.BGSInventoryList.AddItem2Overloadcb4367ebcd8dde07(Handle, @object?.Handle ?? 0, count, extra?.Handle ?? 0, flags);

    /// <summary><c>RE::BGSInventoryList::AddItem2(RE::TESBoundObject*, unsigned int, unsigned short)</c></summary>
    public void AddItem2(TESBoundObject? @object, uint count, ushort flags) =>
        Bindings.BGSInventoryList.AddItem2Overload3316d1fa2a03c73c(Handle, @object?.Handle ?? 0, count, flags);

    /// <summary><c>RE::BGSInventoryList::BGSInventoryList(const RE::TESContainer*, RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;)</c></summary>
    public static OwnedValue<BGSInventoryList> Create(
        TESContainer? container,
        WorldReferenceHandle owner)
    {
        ArgumentNullException.ThrowIfNull(owner);

        var result = Bindings.BGSInventoryList.Create(container?.Handle ?? 0, owner.Handle);
        return OwnedValue<BGSInventoryList>.Create(result, static address => new BGSInventoryList(address));
    }

    /// <summary><c>RE::BGSInventoryList::BuildFromContainer(const RE::TESContainer*)</c></summary>
    public void BuildFromContainer(TESContainer? container) =>
        Bindings.BGSInventoryList.BuildFromContainer(Handle, container?.Handle ?? 0);

    /// <summary><c>RE::BGSInventoryList::Clear()</c></summary>
    public void Clear() =>
        Bindings.BGSInventoryList.Clear(Handle);

    /// <summary><c>RE::BGSInventoryList::FindAndWriteStackDataForItem(RE::TESBoundObject*, RE::BGSInventoryItem::StackDataCompareFunctor &amp;, RE::BGSInventoryItem::StackDataWriteFunctor &amp;, bool (*)(RE::TESBoundObject *, RE::TESBoundObject *), bool)</c></summary>
    public void FindAndWriteStackDataForItem(
        TESBoundObject? @object,
        BGSInventoryItemStackDataCompareFunctor compareFunc,
        BGSInventoryItemStackDataWriteFunctor writeFunc,
        bool enableObjCompFn,
        bool alwaysContinue)
    {
        ArgumentNullException.ThrowIfNull(compareFunc);
        ArgumentNullException.ThrowIfNull(writeFunc);

        Bindings.BGSInventoryList.FindAndWriteStackDataForItem(
            Handle,
            @object?.Handle ?? 0,
            compareFunc.Handle,
            writeFunc.Handle,
            enableObjCompFn,
            alwaysContinue);
    }

    /// <summary><c>RE::BGSInventoryList::FindItemIndex(RE::TESBoundObject*) const</c></summary>
    public uint FindItemIndex(TESBoundObject? @object) =>
        Bindings.BGSInventoryList.FindItemIndex(Handle, @object?.Handle ?? 0);

    /// <summary><c>RE::BGSInventoryList::ForEachStack(std::function&lt;bool (RE::BGSInventoryItem &amp;)&gt;, std::function&lt;bool (RE::BGSInventoryItem &amp;, RE::BGSInventoryItem::Stack &amp;)&gt;)</c></summary>
    public void ForEachStack(nint filter, nint @continue) =>
        Bindings.BGSInventoryList.ForEachStack(Handle, filter, @continue);

    /// <summary><c>RE::BGSInventoryList::GetItemCount(RE::TESBoundObject*) const</c></summary>
    public uint GetItemCount(TESBoundObject? @object) =>
        Bindings.BGSInventoryList.GetItemCount(Handle, @object?.Handle ?? 0);

    /// <summary><c>RE::BGSInventoryList::GetQuestItemCount(RE::TESBoundObject*) const</c></summary>
    public uint GetQuestItemCount(TESBoundObject? @object) =>
        Bindings.BGSInventoryList.GetQuestItemCount(Handle, @object?.Handle ?? 0);

    /// <summary><c>RE::BGSInventoryList::RemoveItem1(RE::TESBoundObject*, unsigned int, bool)</c></summary>
    public void RemoveItem1(TESBoundObject? @object, uint count, bool manualMerge) =>
        Bindings.BGSInventoryList.RemoveItem1Overload7476cbadeba055db(Handle, @object?.Handle ?? 0, count, manualMerge);

    /// <summary><c>RE::BGSInventoryList::RemoveItem1(RE::TESBoundObject*, unsigned int, unsigned int, bool)</c></summary>
    public void RemoveItem1(TESBoundObject? @object, uint stackID, uint count, bool manualMerge) =>
        Bindings.BGSInventoryList.RemoveItem1Overloadb5ac5edf43d61bad(Handle, @object?.Handle ?? 0, stackID, count, manualMerge);

    /// <summary><c>RE::BGSInventoryList::StandardObjectCompareCallbackFn(RE::TESBoundObject*, RE::TESBoundObject*)</c></summary>
    public static bool StandardObjectCompareCallbackFn(TESBoundObject? lhs, TESBoundObject? rhs) =>
        Bindings.BGSInventoryList.StandardObjectCompareCallbackFn(lhs?.Handle ?? 0, rhs?.Handle ?? 0);

    /// <summary><c>RE::BGSInventoryList::operator delete(void *)</c></summary>
    public static void OperatorDeleteOverload53d6ed57c1ec224(nint ptr) =>
        Bindings.BGSInventoryList.OperatorDeleteOverload3b1a0951b44156b2(ptr);

    /// <summary><c>RE::BGSInventoryList::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload8536910509acdbb(nint ptr, ulong arg1) =>
        Bindings.BGSInventoryList.OperatorDeleteOverload3829fc1767c4ce09(ptr, arg1);

    /// <summary><c>RE::BGSInventoryList::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1) =>
        Bindings.BGSInventoryList.OperatorDeleteOverloadd37063dca984d893(ptr, arg1);

    /// <summary><c>RE::BGSInventoryList::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BGSInventoryList.OperatorDeleteOverload45e001e6eca70ba0(ptr, arg1, arg2);

    /// <summary><c>RE::BGSInventoryList::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BGSInventoryList.OperatorDeleteOverloadba5b370033ab87cc(arg0, arg1);

    /// <summary><c>RE::BGSInventoryList::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.BGSInventoryList.OperatorDeleteArrayOverloada954660e765b9b16(ptr);

    /// <summary><c>RE::BGSInventoryList::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1) =>
        Bindings.BGSInventoryList.OperatorDeleteArrayOverloadef374d06b1d23455(ptr, arg1);

    /// <summary><c>RE::BGSInventoryList::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadd4e286e6f3c68d9(nint ptr, ulong arg1) =>
        Bindings.BGSInventoryList.OperatorDeleteArrayOverload1f2d691f39b8234f(ptr, arg1);

    /// <summary><c>RE::BGSInventoryList::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BGSInventoryList.OperatorDeleteArrayOverload38b5ce2fb8800244(ptr, arg1, arg2);

    /// <summary><c>RE::BGSInventoryList::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BGSInventoryList.OperatorDeleteArrayOverload9f62121dff1edb38(arg0, arg1);

    /// <summary><c>RE::BGSInventoryList::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BGSInventoryList.OperatorNewOverloadbf3735d500e1b8ac(count);

    /// <summary><c>RE::BGSInventoryList::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BGSInventoryList.OperatorNewOverloadb9b8f55c45e515b3(count, alignment);

    /// <summary><c>RE::BGSInventoryList::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BGSInventoryList.OperatorNewOverload2c0b3b48053fac67(arg0, arg1, ptr);

    /// <summary><c>RE::BGSInventoryList::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BGSInventoryList.OperatorNewOverloadd9c712763f78e97e(arg0, ptr);

    /// <summary><c>RE::BGSInventoryList::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BGSInventoryList.OperatorNewArrayOverloadaa758dcaa24b1dbc(count);

    /// <summary><c>RE::BGSInventoryList::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArrayOverloadbd5bb43d7bad7c3(ulong count, ulong alignment) =>
        Bindings.BGSInventoryList.OperatorNewArrayOverloadbd5bb43d7bad7c3(count, alignment);

    /// <summary><c>RE::BGSInventoryList::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BGSInventoryList.OperatorNewArrayOverloadce770f37eafabeb7(arg0, arg1, ptr);

    /// <summary><c>RE::BGSInventoryList::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BGSInventoryList.OperatorNewArrayOverload88d1254a8624d84e(arg0, ptr);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveInventoryChanges() =>
        Events.BGSInventoryListEventEvent.ObserveBGSInventoryList(Handle);
}
