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

        var result = Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf.Create(arg0.Handle);
        return OwnedValue<ActorHandle>.Create(result, static address => new ActorHandle(address));
    }

    /// <summary><c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;::get() const</c></summary>
    public NativeValue Get() =>
        Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf.Get(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;::get_handle()</c></summary>
    public uint GetHandle() =>
        Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf.GetHandle(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;::operator bool() const</c></summary>
    public bool Convert() =>
        Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf.Convert(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;::operator*() const</c></summary>
    public NativeValue OperatorMultiply() =>
        Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf.OperatorMultiply(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;::operator-&gt;() const</c></summary>
    public NativeValue OperatorArrow() =>
        Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf.OperatorArrow(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt;::reset()</c></summary>
    public void Reset() =>
        Bindings.BSPointerHandleOfREActorAndREBSUntypedPointerHandleOf.Reset(Handle);
}
