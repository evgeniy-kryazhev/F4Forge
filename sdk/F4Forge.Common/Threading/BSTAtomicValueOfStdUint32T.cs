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
        var result = Bindings.BSTAtomicValueOfUnsignedInt.CreateOverloadd51ce3cc94602b97(arg0);
        return OwnedValue<BSTAtomicValueOfStdUint32T>.Create(result, static address => new BSTAtomicValueOfStdUint32T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::BSTAtomicValue(const RE::BSTAtomicValue&lt;std::uint32_t&gt; &amp;)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdUint32T> Create(BSTAtomicValueOfStdUint32T arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSTAtomicValueOfUnsignedInt.CreateOverloadc097aae6d31825dc(arg0.Handle);
        return OwnedValue<BSTAtomicValueOfStdUint32T>.Create(result, static address => new BSTAtomicValueOfStdUint32T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::BSTAtomicValue(unsigned int)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdUint32T> Create(uint rhs)
    {
        var result = Bindings.BSTAtomicValueOfUnsignedInt.CreateOverload177a57e523be2445(rhs);
        return OwnedValue<BSTAtomicValueOfStdUint32T>.Create(result, static address => new BSTAtomicValueOfStdUint32T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::load_unchecked()</c></summary>
    public nint LoadUnchecked() =>
        Bindings.BSTAtomicValueOfUnsignedInt.LoadUncheckedOverloada98237d4319d0415(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::load_unchecked() const</c></summary>
    public nint LoadUncheckedReadOnly() =>
        Bindings.BSTAtomicValueOfUnsignedInt.LoadUncheckedOverloadde349678628b5dea(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::operator++()</c></summary>
    public uint OperatorIncrement() =>
        Bindings.BSTAtomicValueOfUnsignedInt.OperatorIncrementOverload27a1db0d32136a30(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::operator++(int)</c></summary>
    public uint OperatorIncrementOverload6775e9fcbe78996(int arg0) =>
        Bindings.BSTAtomicValueOfUnsignedInt.OperatorIncrementOverload12cca3c1418b74b9(Handle, arg0);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::operator--()</c></summary>
    public uint OperatorDecrementOverloadc58074c9ac8bf11() =>
        Bindings.BSTAtomicValueOfUnsignedInt.OperatorDecrementOverload9bf154db4a6f961c(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint32_t&gt;::operator--(int)</c></summary>
    public uint OperatorDecrement(int arg0) =>
        Bindings.BSTAtomicValueOfUnsignedInt.OperatorDecrementOverloadc5072047f5ef0abd(Handle, arg0);
}
