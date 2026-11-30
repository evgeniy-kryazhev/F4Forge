namespace F4Forge.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSTAtomicValue&lt;std::int32_t&gt;</c>.</summary>
public sealed class BSTAtomicValueOfStdInt32T : CommonLibObject
{
    internal BSTAtomicValueOfStdInt32T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTAtomicValueOfStdInt32T? FromHandle(nint address) => address == 0 ? null : new BSTAtomicValueOfStdInt32T(address);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::BSTAtomicValue(RE::BSTAtomicValue&lt;std::int32_t&gt; &amp;&amp;)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdInt32T> Create(nint arg0)
    {
        var result = Bindings.BSTAtomicValueOfInt.CreateOverloadf21468ac3180e5d5(arg0);
        return OwnedValue<BSTAtomicValueOfStdInt32T>.Create(result, static address => new BSTAtomicValueOfStdInt32T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::BSTAtomicValue(const RE::BSTAtomicValue&lt;std::int32_t&gt; &amp;)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdInt32T> Create(BSTAtomicValueOfStdInt32T arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSTAtomicValueOfInt.CreateOverloadd47c8099d4018d1c(arg0.Handle);
        return OwnedValue<BSTAtomicValueOfStdInt32T>.Create(result, static address => new BSTAtomicValueOfStdInt32T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::BSTAtomicValue(int)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdInt32T> Create(int rhs)
    {
        var result = Bindings.BSTAtomicValueOfInt.CreateOverload89d61cdfa106cd4d(rhs);
        return OwnedValue<BSTAtomicValueOfStdInt32T>.Create(result, static address => new BSTAtomicValueOfStdInt32T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::load_unchecked()</c></summary>
    public nint LoadUnchecked() =>
        Bindings.BSTAtomicValueOfInt.LoadUncheckedOverload63fbc24b86be7b82(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::load_unchecked() const</c></summary>
    public nint LoadUncheckedReadOnly() =>
        Bindings.BSTAtomicValueOfInt.LoadUncheckedOverloadeae67673d30383ad(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::operator++()</c></summary>
    public int OperatorIncrement() =>
        Bindings.BSTAtomicValueOfInt.OperatorIncrementOverloade8ef4eaa79f8692f(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::operator++(int)</c></summary>
    public int OperatorIncrement(int arg0) =>
        Bindings.BSTAtomicValueOfInt.OperatorIncrementOverload364f3dc308ad2fe4(Handle, arg0);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::operator--()</c></summary>
    public int OperatorDecrement() =>
        Bindings.BSTAtomicValueOfInt.OperatorDecrementOverload82b589b25b5c9cf(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::operator--(int)</c></summary>
    public int OperatorDecrement(int arg0) =>
        Bindings.BSTAtomicValueOfInt.OperatorDecrementOverloada81a7528e8d3d504(Handle, arg0);
}
