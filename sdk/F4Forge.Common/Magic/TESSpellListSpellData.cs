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
        Bindings.TESSpellListSpellData.CopySpellListOverload7e1f6a55972ab017(Handle, copiedData);

    /// <summary><c>RE::TESSpellList::SpellData::CopySpellList(const std::vector&lt;RE::TESLevSpell *, std::allocator&lt;RE::TESLevSpell *&gt;&gt; &amp;)</c></summary>
    public void CopySpellListOverload93c57d5b962de05f(nint copiedData) =>
        Bindings.TESSpellListSpellData.CopySpellListOverload643b81595419d6ed(Handle, copiedData);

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
        var result = Bindings.TESSpellListSpellData.CreateOverloadf78cf574d687ca71();
        return OwnedValue<TESSpellListSpellData>.Create(result, static address => new TESSpellListSpellData(address));
    }

    /// <summary><c>RE::TESSpellList::SpellData::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.TESSpellListSpellData.OperatorDeleteOverloadcee3d103dd7c2bda(ptr);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1) =>
        Bindings.TESSpellListSpellData.OperatorDeleteOverloadc93c0850fab48d81(ptr, arg1);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload317f4d52454248d(nint ptr, ulong arg1) =>
        Bindings.TESSpellListSpellData.OperatorDeleteOverloadd2b05207a0ba4e1b(ptr, arg1);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.TESSpellListSpellData.OperatorDeleteOverloada917ef67d7e9fab8(ptr, arg1, arg2);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.TESSpellListSpellData.OperatorDeleteOverload900cb763117bd4c4(arg0, arg1);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.TESSpellListSpellData.OperatorDeleteArrayOverload478f18ea2865a53e(ptr);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload29a61397996952b7(nint ptr, ulong arg1) =>
        Bindings.TESSpellListSpellData.OperatorDeleteArrayOverloadd71e16683d7f4d8d(ptr, arg1);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload848751e6d8b00d11(nint ptr, ulong arg1) =>
        Bindings.TESSpellListSpellData.OperatorDeleteArrayOverload2be6dc6db2f40297(ptr, arg1);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.TESSpellListSpellData.OperatorDeleteArrayOverloadaf0716b6bf56053c(ptr, arg1, arg2);

    /// <summary><c>RE::TESSpellList::SpellData::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.TESSpellListSpellData.OperatorDeleteArrayOverload913fd6df5ebb1830(arg0, arg1);

    /// <summary><c>RE::TESSpellList::SpellData::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.TESSpellListSpellData.OperatorNewOverload18d49f363ef802f4(count);

    /// <summary><c>RE::TESSpellList::SpellData::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.TESSpellListSpellData.OperatorNewOverloadaa9234788df0bb0b(count, alignment);

    /// <summary><c>RE::TESSpellList::SpellData::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.TESSpellListSpellData.OperatorNewOverload9706d04bafe2e4cf(arg0, arg1, ptr);

    /// <summary><c>RE::TESSpellList::SpellData::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.TESSpellListSpellData.OperatorNewOverloadecf63e613cc13956(arg0, ptr);

    /// <summary><c>RE::TESSpellList::SpellData::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.TESSpellListSpellData.OperatorNewArrayOverload41df6210e1897c04(count);

    /// <summary><c>RE::TESSpellList::SpellData::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.TESSpellListSpellData.OperatorNewArrayOverload3f60779acb934b1b(count, alignment);

    /// <summary><c>RE::TESSpellList::SpellData::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArrayOverload1ed2bd9c32fb2cb(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.TESSpellListSpellData.OperatorNewArrayOverload510e35471ef0341f(arg0, arg1, ptr);

    /// <summary><c>RE::TESSpellList::SpellData::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.TESSpellListSpellData.OperatorNewArrayOverload13a9dc3adb335a66(arg0, ptr);
}
