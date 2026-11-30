namespace F4Forge.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSTAtomicValue&lt;std::int64_t&gt;</c>.</summary>
public sealed class BSTAtomicValueOfStdInt64T : CommonLibObject
{
    internal BSTAtomicValueOfStdInt64T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTAtomicValueOfStdInt64T? FromHandle(nint address) => address == 0 ? null : new BSTAtomicValueOfStdInt64T(address);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::BSTAtomicValue(RE::BSTAtomicValue&lt;std::int64_t&gt; &amp;&amp;)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdInt64T> Create(nint arg0)
    {
        var result = Bindings.BSTAtomicValueOfLongLong.CreateOverload45ac3a375caee155(arg0);
        return OwnedValue<BSTAtomicValueOfStdInt64T>.Create(result, static address => new BSTAtomicValueOfStdInt64T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::BSTAtomicValue(const RE::BSTAtomicValue&lt;std::int64_t&gt; &amp;)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdInt64T> Create(BSTAtomicValueOfStdInt64T arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSTAtomicValueOfLongLong.CreateOverload8754df7bea360e8c(arg0.Handle);
        return OwnedValue<BSTAtomicValueOfStdInt64T>.Create(result, static address => new BSTAtomicValueOfStdInt64T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::BSTAtomicValue(long long)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdInt64T> Create(long rhs)
    {
        var result = Bindings.BSTAtomicValueOfLongLong.CreateOverload523213ba83203b83(rhs);
        return OwnedValue<BSTAtomicValueOfStdInt64T>.Create(result, static address => new BSTAtomicValueOfStdInt64T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::load_unchecked()</c></summary>
    public nint LoadUncheckedOverload4177de3ca8e320a() =>
        Bindings.BSTAtomicValueOfLongLong.LoadUncheckedOverload8c93090182f197e9(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::load_unchecked() const</c></summary>
    public nint LoadUnchecked() =>
        Bindings.BSTAtomicValueOfLongLong.LoadUncheckedOverload9e13b4457308cb66(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::operator++()</c></summary>
    public long OperatorIncrement() =>
        Bindings.BSTAtomicValueOfLongLong.OperatorIncrementOverload58cd61981695591c(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::operator++(int)</c></summary>
    public long OperatorIncrement(int arg0) =>
        Bindings.BSTAtomicValueOfLongLong.OperatorIncrementOverload91e4c210bfa24bbd(Handle, arg0);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::operator--()</c></summary>
    public long OperatorDecrement() =>
        Bindings.BSTAtomicValueOfLongLong.OperatorDecrementOverload2736e3a9a4b0b028(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::operator--(int)</c></summary>
    public long OperatorDecrement(int arg0) =>
        Bindings.BSTAtomicValueOfLongLong.OperatorDecrementOverloadd94bc6fb91be99a1(Handle, arg0);
}
