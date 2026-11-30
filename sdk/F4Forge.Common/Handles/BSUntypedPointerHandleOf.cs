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

        var result = Bindings.BSUntypedPointerHandleOf21UAnd5U.CreateOverload52ee8a530060cf02(arg0.Handle);
        return OwnedValue<BSUntypedPointerHandleOf>.Create(result, static address => new BSUntypedPointerHandleOf(address));
    }

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::BSUntypedPointerHandle(unsigned int)</c></summary>
    public static OwnedValue<BSUntypedPointerHandleOf> Create(uint handle)
    {
        var result = Bindings.BSUntypedPointerHandleOf21UAnd5U.CreateOverloadd1ae0ec677921cf7(handle);
        return OwnedValue<BSUntypedPointerHandleOf>.Create(result, static address => new BSUntypedPointerHandleOf(address));
    }

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::has_value() const</c></summary>
    public bool HasValue() =>
        Bindings.BSUntypedPointerHandleOf21UAnd5U.HasValue(Handle);

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::operator bool() const</c></summary>
    public bool Convert() =>
        Bindings.BSUntypedPointerHandleOf21UAnd5U.Convert(Handle);

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::operator=(const RE::BSUntypedPointerHandle&lt;&gt; &amp;)</c></summary>
    public BSUntypedPointerHandleOf OperatorAssign(BSUntypedPointerHandleOf arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSUntypedPointerHandleOf21UAnd5U.OperatorAssignOverloadcd743c07b5927acc(Handle, arg0.Handle);
        return ShareLifetime(new BSUntypedPointerHandleOf(result));
    }

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::operator=(unsigned int)</c></summary>
    public BSUntypedPointerHandleOf OperatorAssign(uint rhs)
    {
        var result = Bindings.BSUntypedPointerHandleOf21UAnd5U.OperatorAssignOverload7311009169018809(Handle, rhs);
        return ShareLifetime(new BSUntypedPointerHandleOf(result));
    }

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::reset()</c></summary>
    public void Reset() =>
        Bindings.BSUntypedPointerHandleOf21UAnd5U.Reset(Handle);

    /// <summary><c>RE::BSUntypedPointerHandle&lt;&gt;::value() const</c></summary>
    public uint Value() =>
        Bindings.BSUntypedPointerHandleOf21UAnd5U.Value(Handle);
}
