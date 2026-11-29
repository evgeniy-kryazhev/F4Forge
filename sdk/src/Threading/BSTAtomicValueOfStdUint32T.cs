namespace F4Forge.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSTAtomicValue&lt;std::uint32_t&gt;</c>.</summary>
public sealed class BSTAtomicValueOfStdUint32T : CommonLibObject
{
    internal BSTAtomicValueOfStdUint32T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTAtomicValueOfStdUint32T? FromHandle(nint address) => address == 0 ? null : new BSTAtomicValueOfStdUint32T(address);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::BSTAtomicValue(RE::BSTAtomicValue&lt;std::uint32_t&gt; &amp;&amp;)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdUint32T> Create(nint arg0)
    {
        var result = Bindings.BSTAtomicValueOfStdUint32T.CreateOverloadbae3cadd482b59b9(arg0);
        return OwnedValue<BSTAtomicValueOfStdUint32T>.Create(result, static address => new BSTAtomicValueOfStdUint32T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::BSTAtomicValue(const RE::BSTAtomicValue&lt;std::uint32_t&gt; &amp;)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdUint32T> Create(BSTAtomicValueOfStdUint32T arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSTAtomicValueOfStdUint32T.CreateOverload65472a0c2d67cd2a(arg0.Handle);
        return OwnedValue<BSTAtomicValueOfStdUint32T>.Create(result, static address => new BSTAtomicValueOfStdUint32T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::BSTAtomicValue(unsigned int)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdUint32T> Create(uint rhs)
    {
        var result = Bindings.BSTAtomicValueOfStdUint32T.CreateOverloadbc24c24195260340(rhs);
        return OwnedValue<BSTAtomicValueOfStdUint32T>.Create(result, static address => new BSTAtomicValueOfStdUint32T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::load_unchecked()</c></summary>
    public nint LoadUnchecked() =>
        Bindings.BSTAtomicValueOfStdUint32T.LoadUncheckedOverload876ced0761b7f044(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::load_unchecked() const</c></summary>
    public nint LoadUncheckedReadOnly() =>
        Bindings.BSTAtomicValueOfStdUint32T.LoadUncheckedOverloadf0f7758d39a710af(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::operator++()</c></summary>
    public uint OperatorIncrement() =>
        Bindings.BSTAtomicValueOfStdUint32T.OperatorIncrementOverloadd523113ad1145c31(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::operator++(int)</c></summary>
    public uint OperatorIncrementOverload6775e9fcbe78996(int arg0) =>
        Bindings.BSTAtomicValueOfStdUint32T.OperatorIncrementOverload6775e9fcbe78996(Handle, arg0);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::operator--()</c></summary>
    public uint OperatorDecrementOverloadc58074c9ac8bf11() =>
        Bindings.BSTAtomicValueOfStdUint32T.OperatorDecrementOverloadc58074c9ac8bf11(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::operator--(int)</c></summary>
    public uint OperatorDecrement(int arg0) =>
        Bindings.BSTAtomicValueOfStdUint32T.OperatorDecrementOverloade0cb55f47458b6f6(Handle, arg0);
}
