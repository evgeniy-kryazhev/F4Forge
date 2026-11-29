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
        var result = Bindings.BSTAtomicValueOfStdInt64T.CreateOverload858bd5b081071701(arg0);
        return OwnedValue<BSTAtomicValueOfStdInt64T>.Create(result, static address => new BSTAtomicValueOfStdInt64T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::BSTAtomicValue(const RE::BSTAtomicValue&lt;std::int64_t&gt; &amp;)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdInt64T> Create(BSTAtomicValueOfStdInt64T arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSTAtomicValueOfStdInt64T.CreateOverloadd1afb138bac53d34(arg0.Handle);
        return OwnedValue<BSTAtomicValueOfStdInt64T>.Create(result, static address => new BSTAtomicValueOfStdInt64T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::BSTAtomicValue(long long)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdInt64T> Create(long rhs)
    {
        var result = Bindings.BSTAtomicValueOfStdInt64T.CreateOverload7f53a718d01bb0fa(rhs);
        return OwnedValue<BSTAtomicValueOfStdInt64T>.Create(result, static address => new BSTAtomicValueOfStdInt64T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::load_unchecked()</c></summary>
    public nint LoadUncheckedOverload4177de3ca8e320a() =>
        Bindings.BSTAtomicValueOfStdInt64T.LoadUncheckedOverload4177de3ca8e320a(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::load_unchecked() const</c></summary>
    public nint LoadUnchecked() =>
        Bindings.BSTAtomicValueOfStdInt64T.LoadUncheckedOverloade8937b7c7eaf4275(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::operator++()</c></summary>
    public long OperatorIncrement() =>
        Bindings.BSTAtomicValueOfStdInt64T.OperatorIncrementOverload16e29a6caf7b3cf7(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::operator++(int)</c></summary>
    public long OperatorIncrement(int arg0) =>
        Bindings.BSTAtomicValueOfStdInt64T.OperatorIncrementOverload7c3015f391283b7c(Handle, arg0);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::operator--()</c></summary>
    public long OperatorDecrement() =>
        Bindings.BSTAtomicValueOfStdInt64T.OperatorDecrementOverloaddfada45ae5c6da17(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int64_t&gt;::operator--(int)</c></summary>
    public long OperatorDecrement(int arg0) =>
        Bindings.BSTAtomicValueOfStdInt64T.OperatorDecrementOverloada1dc9e9ee8b7e79c(Handle, arg0);
}
