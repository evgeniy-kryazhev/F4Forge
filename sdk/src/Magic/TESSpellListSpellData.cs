namespace F4Forge.Magic;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESSpellList::SpellData</c>.</summary>
public sealed class TESSpellListSpellData : CommonLibObject
{
    internal TESSpellListSpellData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESSpellListSpellData? FromHandle(nint address) => address == 0 ? null : new TESSpellListSpellData(address);

    /// <summary><c>RE::TESSpellList::SpellData::AddLevSpells(const std::vector&lt;RE::TESLevSpell *, std::allocator&lt;RE::TESLevSpell *&gt;&gt; &amp;)</c></summary>
    public bool AddLevSpells(nint levSpells) =>
        Bindings.TESSpellListSpellData.AddLevSpells(Handle, levSpells);

    /// <summary><c>RE::TESSpellList::SpellData::AddSpells(const std::vector&lt;RE::SpellItem *, std::allocator&lt;RE::SpellItem *&gt;&gt; &amp;)</c></summary>
    public bool AddSpells(nint spells) =>
        Bindings.TESSpellListSpellData.AddSpells(Handle, spells);

    /// <summary><c>RE::TESSpellList::SpellData::CopySpellList(const std::vector&lt;RE::SpellItem *, std::allocator&lt;RE::SpellItem *&gt;&gt; &amp;)</c></summary>
    public void CopySpellListOverload3604c2ec29dbcd6b(nint copiedData) =>
        Bindings.TESSpellListSpellData.CopySpellListOverload3604c2ec29dbcd6b(Handle, copiedData);

    /// <summary><c>RE::TESSpellList::SpellData::CopySpellList(const std::vector&lt;RE::TESLevSpell *, std::allocator&lt;RE::TESLevSpell *&gt;&gt; &amp;)</c></summary>
    public void CopySpellListOverload93c57d5b962de05f(nint copiedData) =>
        Bindings.TESSpellListSpellData.CopySpellListOverload93c57d5b962de05f(Handle, copiedData);

    /// <summary><c>RE::TESSpellList::SpellData::GetIndex(const RE::SpellItem*) const</c></summary>
    public NativeValue GetIndex(SpellItem? spell) =>
        Bindings.TESSpellListSpellData.GetIndexOverloaded25edd533a2976f(Handle, spell?.Handle ?? 0);

    /// <summary><c>RE::TESSpellList::SpellData::GetIndex(const RE::TESLevSpell*) const</c></summary>
    public NativeValue GetIndex(TESLevSpell? levSpell) =>
        Bindings.TESSpellListSpellData.GetIndexOverload7f1a50f7c073791d(Handle, levSpell?.Handle ?? 0);

    /// <summary><c>RE::TESSpellList::SpellData::RemoveLevSpells(const std::vector&lt;RE::TESLevSpell *, std::allocator&lt;RE::TESLevSpell *&gt;&gt; &amp;)</c></summary>
    public bool RemoveLevSpells(nint levSpells) =>
        Bindings.TESSpellListSpellData.RemoveLevSpells(Handle, levSpells);

    /// <summary><c>RE::TESSpellList::SpellData::RemoveSpells(const std::vector&lt;RE::SpellItem *, std::allocator&lt;RE::SpellItem *&gt;&gt; &amp;)</c></summary>
    public bool RemoveSpells(nint spells) =>
        Bindings.TESSpellListSpellData.RemoveSpells(Handle, spells);

    /// <summary><c>RE::TESSpellList::SpellData::SpellData()</c></summary>
    public static OwnedValue<TESSpellListSpellData> Create()
    {
        var result = Bindings.TESSpellListSpellData.Create();
        return OwnedValue<TESSpellListSpellData>.Create(result, static address => new TESSpellListSpellData(address));
    }

    /// <summary><c>RE::TESSpellList::SpellData::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.TESSpellListSpellData.OperatorDeleteOverloadd47faa913bde24fc(ptr);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1) =>
        Bindings.TESSpellListSpellData.OperatorDeleteOverload6f708dfbb0ee7303(ptr, arg1);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload317f4d52454248d(nint ptr, ulong arg1) =>
        Bindings.TESSpellListSpellData.OperatorDeleteOverload317f4d52454248d(ptr, arg1);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.TESSpellListSpellData.OperatorDeleteOverload64ddb37206e5b4c2(ptr, arg1, arg2);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.TESSpellListSpellData.OperatorDeleteOverloade4aea0b942dd6738(arg0, arg1);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.TESSpellListSpellData.OperatorDeleteArrayOverload54757ae2d5d03a08(ptr);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload29a61397996952b7(nint ptr, ulong arg1) =>
        Bindings.TESSpellListSpellData.OperatorDeleteArrayOverload29a61397996952b7(ptr, arg1);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload848751e6d8b00d11(nint ptr, ulong arg1) =>
        Bindings.TESSpellListSpellData.OperatorDeleteArrayOverload848751e6d8b00d11(ptr, arg1);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.TESSpellListSpellData.OperatorDeleteArrayOverload5299fc2515b7c43e(ptr, arg1, arg2);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.TESSpellListSpellData.OperatorDeleteArrayOverload667bfd8e87c9dae4(arg0, arg1);

    /// <summary><c>RE::TESSpellList::SpellData::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.TESSpellListSpellData.OperatorNewOverload18d49f363ef802f4(count);

    /// <summary><c>RE::TESSpellList::SpellData::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.TESSpellListSpellData.OperatorNewOverloadaa9234788df0bb0b(count, alignment);

    /// <summary><c>RE::TESSpellList::SpellData::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.TESSpellListSpellData.OperatorNewOverloadda0d849c0f925a9b(arg0, arg1, ptr);

    /// <summary><c>RE::TESSpellList::SpellData::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.TESSpellListSpellData.OperatorNewOverload348ffc3a1fa5a330(arg0, ptr);

    /// <summary><c>RE::TESSpellList::SpellData::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.TESSpellListSpellData.OperatorNewArrayOverload41df6210e1897c04(count);

    /// <summary><c>RE::TESSpellList::SpellData::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.TESSpellListSpellData.OperatorNewArrayOverload3f60779acb934b1b(count, alignment);

    /// <summary><c>RE::TESSpellList::SpellData::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArrayOverload1ed2bd9c32fb2cb(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.TESSpellListSpellData.OperatorNewArrayOverload1ed2bd9c32fb2cb(arg0, arg1, ptr);

    /// <summary><c>RE::TESSpellList::SpellData::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.TESSpellListSpellData.OperatorNewArrayOverload690d05025adb73e0(arg0, ptr);
}
