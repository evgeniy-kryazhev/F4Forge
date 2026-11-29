namespace F4Forge.Handles;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSUntypedPointerHandle&lt;&gt;</c>.</summary>
public sealed class BSUntypedPointerHandleOf : CommonLibObject
{
    internal BSUntypedPointerHandleOf(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSUntypedPointerHandleOf? FromHandle(nint address) => address == 0 ? null : new BSUntypedPointerHandleOf(address);

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::BSUntypedPointerHandle(const RE::BSUntypedPointerHandle&lt;&gt; &amp;)</c></summary>
    public static OwnedValue<BSUntypedPointerHandleOf> Create(BSUntypedPointerHandleOf arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSUntypedPointerHandleOf.CreateOverload98c9b30758d2013c(arg0.Handle);
        return OwnedValue<BSUntypedPointerHandleOf>.Create(result, static address => new BSUntypedPointerHandleOf(address));
    }

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::BSUntypedPointerHandle(unsigned int)</c></summary>
    public static OwnedValue<BSUntypedPointerHandleOf> Create(uint handle)
    {
        var result = Bindings.BSUntypedPointerHandleOf.CreateOverloadcfaf289ba0a7a1ab(handle);
        return OwnedValue<BSUntypedPointerHandleOf>.Create(result, static address => new BSUntypedPointerHandleOf(address));
    }

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::has_value() const</c></summary>
    public bool HasValue() =>
        Bindings.BSUntypedPointerHandleOf.HasValue(Handle);

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::operator bool() const</c></summary>
    public bool Convert() =>
        Bindings.BSUntypedPointerHandleOf.Convert(Handle);

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::operator=(const RE::BSUntypedPointerHandle&lt;&gt; &amp;)</c></summary>
    public BSUntypedPointerHandleOf OperatorAssign(BSUntypedPointerHandleOf arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSUntypedPointerHandleOf.OperatorAssignOverloada0fbfa082a26f262(Handle, arg0.Handle);
        return ShareLifetime(new BSUntypedPointerHandleOf(result));
    }

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::operator=(unsigned int)</c></summary>
    public BSUntypedPointerHandleOf OperatorAssign(uint rhs)
    {
        var result = Bindings.BSUntypedPointerHandleOf.OperatorAssignOverloadc1193b89d50c5075(Handle, rhs);
        return ShareLifetime(new BSUntypedPointerHandleOf(result));
    }

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::reset()</c></summary>
    public void Reset() =>
        Bindings.BSUntypedPointerHandleOf.Reset(Handle);

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::value() const</c></summary>
    public uint Value() =>
        Bindings.BSUntypedPointerHandleOf.Value(Handle);
}
