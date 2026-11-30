namespace F4Forge.Workshops;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::Workshop::WorkshopMenuNode</c>.</summary>
public sealed class WorkshopWorkshopMenuNode : CommonLibObject
{
    internal WorkshopWorkshopMenuNode(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static WorkshopWorkshopMenuNode? FromHandle(nint address) => address == 0 ? null : new WorkshopWorkshopMenuNode(address);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::Clear()</c></summary>
    public void Clear() =>
        Bindings.WorkshopWorkshopMenuNode.Clear(Handle);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::FindAndSetSelectedNode(unsigned short, unsigned int, unsigned short &amp;)</c></summary>
    public unsafe bool FindAndSetSelectedNode(ushort row, uint crc, ref ushort outRow)
    {
        fixed (ushort* outRowPointer = &outRow)
        {
            return Bindings.WorkshopWorkshopMenuNode.FindAndSetSelectedNode(Handle, row, crc, (nint)outRowPointer);
        }
    }

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorDeleteOverloada29b3edd49a74a51(ptr);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload2efd56447f55ae6(nint ptr, ulong arg1) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorDeleteOverload9f54efc84224867e(ptr, arg1);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorDeleteOverload11d085f1bbb0edcc(ptr, arg1);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorDeleteOverloadd3c091a08ff408d3(ptr, arg1, arg2);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorDeleteOverloadae2dab38f488f605(arg0, arg1);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorDeleteArrayOverloadd37f3f605ce62f19(ptr);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloadabfa5b9099cd5dce(nint ptr, ulong arg1) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorDeleteArrayOverloadd4b8423c6064d9f6(ptr, arg1);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadba90788e5a5a6c9c(nint ptr, ulong arg1) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorDeleteArrayOverloadc30f6531ca3b4eb4(ptr, arg1);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorDeleteArrayOverloadd48da8eb55eb3ccb(ptr, arg1, arg2);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorDeleteArrayOverload25ff0dd4fe72479d(arg0, arg1);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorNewOverload4f4b09912ac4b077(count);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewOverload837467347f3ee9c(ulong count, ulong alignment) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorNewOverload837467347f3ee9c(count, alignment);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorNewOverload7065010a8c4d21ae(arg0, arg1, ptr);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorNewOverload89fe2426ec10b2a3(arg0, ptr);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorNewArrayOverloade3d90f88b2c65bb7(count);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorNewArrayOverloadea52a2c4ed086cdc(count, alignment);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorNewArrayOverloadbc4e7930dcdefd6e(arg0, arg1, ptr);

    /// <summary><c>RE::Workshop::WorkshopMenuNode::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArrayOverload60da4f12501e37(ulong arg0, nint ptr) =>
        Bindings.WorkshopWorkshopMenuNode.OperatorNewArrayOverload9c12d2fc0fff5763(arg0, ptr);
}
