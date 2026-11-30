namespace F4Forge.Handles;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;</c>.</summary>
public sealed class WorldReferenceHandle : CommonLibObject
{
    internal WorldReferenceHandle(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static WorldReferenceHandle? FromHandle(nint address) => address == 0 ? null : new WorldReferenceHandle(address);

    /// <summary><c>RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;::BSPointerHandle(const RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt; &amp;)</c></summary>
    public static OwnedValue<WorldReferenceHandle> Create(WorldReferenceHandle arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSPointerHandleOfRETESObjectREFRAndREBSUntypedPointerHandleOf21UAnd5U.CreateOverloadc3fceeb6a7cd286d(arg0.Handle);
        return OwnedValue<WorldReferenceHandle>.Create(result, static address => new WorldReferenceHandle(address));
    }

    /// <summary><c>RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;::get() const</c></summary>
    public NativeValue Get() =>
        Bindings.BSPointerHandleOfRETESObjectREFRAndREBSUntypedPointerHandleOf21UAnd5U.Get(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;::get_handle()</c></summary>
    public uint GetHandle() =>
        Bindings.BSPointerHandleOfRETESObjectREFRAndREBSUntypedPointerHandleOf21UAnd5U.GetHandle(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;::operator bool() const</c></summary>
    public bool Convert() =>
        Bindings.BSPointerHandleOfRETESObjectREFRAndREBSUntypedPointerHandleOf21UAnd5U.Convert(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;::operator*() const</c></summary>
    public NativeValue OperatorMultiply() =>
        Bindings.BSPointerHandleOfRETESObjectREFRAndREBSUntypedPointerHandleOf21UAnd5U.OperatorMultiply(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;::operator-&gt;() const</c></summary>
    public NativeValue OperatorArrow() =>
        Bindings.BSPointerHandleOfRETESObjectREFRAndREBSUntypedPointerHandleOf21UAnd5U.OperatorArrow(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;::reset()</c></summary>
    public void Reset() =>
        Bindings.BSPointerHandleOfRETESObjectREFRAndREBSUntypedPointerHandleOf21UAnd5U.Reset(Handle);
}
