namespace F4Forge.Handles;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;</c>.</summary>
public sealed class ActorHandle : CommonLibObject
{
    internal ActorHandle(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ActorHandle? FromHandle(nint address) => address == 0 ? null : new ActorHandle(address);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;::BSPointerHandle(const RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt; &amp;)</c></summary>
    public static OwnedValue<ActorHandle> Create(ActorHandle arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf21UAnd5U.CreateOverload7beb869ba22d3cbf(arg0.Handle);
        return OwnedValue<ActorHandle>.Create(result, static address => new ActorHandle(address));
    }

    /// <summary><c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;::get() const</c></summary>
    public NativeValue Get() =>
        Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf21UAnd5U.Get(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;::get_handle()</c></summary>
    public uint GetHandle() =>
        Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf21UAnd5U.GetHandle(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;::operator bool() const</c></summary>
    public bool Convert() =>
        Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf21UAnd5U.Convert(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;::operator*() const</c></summary>
    public NativeValue OperatorMultiply() =>
        Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf21UAnd5U.OperatorMultiply(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;::operator-&gt;() const</c></summary>
    public NativeValue OperatorArrow() =>
        Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf21UAnd5U.OperatorArrow(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;::reset()</c></summary>
    public void Reset() =>
        Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf21UAnd5U.Reset(Handle);
}
