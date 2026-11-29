namespace F4Forge.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSTAtomicValue&lt;std::uint64_t&gt;</c>.</summary>
public sealed class BSTAtomicValueOfStdUint64T : CommonLibObject
{
    internal BSTAtomicValueOfStdUint64T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTAtomicValueOfStdUint64T? FromHandle(nint address) => address == 0 ? null : new BSTAtomicValueOfStdUint64T(address);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::BSTAtomicValue(RE::BSTAtomicValue&lt;std::uint64_t&gt; &amp;&amp;)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdUint64T> Create(nint arg0)
    {
        var result = Bindings.BSTAtomicValueOfStdUint64T.CreateOverload3244a7779c6f318d(arg0);
        return OwnedValue<BSTAtomicValueOfStdUint64T>.Create(result, static address => new BSTAtomicValueOfStdUint64T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::BSTAtomicValue(const RE::BSTAtomicValue&lt;std::uint64_t&gt; &amp;)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdUint64T> Create(BSTAtomicValueOfStdUint64T arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSTAtomicValueOfStdUint64T.CreateOverloadd2548b583c12858a(arg0.Handle);
        return OwnedValue<BSTAtomicValueOfStdUint64T>.Create(result, static address => new BSTAtomicValueOfStdUint64T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::BSTAtomicValue(unsigned long long)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdUint64T> Create(ulong rhs)
    {
        var result = Bindings.BSTAtomicValueOfStdUint64T.CreateOverload226159f7f7c48e32(rhs);
        return OwnedValue<BSTAtomicValueOfStdUint64T>.Create(result, static address => new BSTAtomicValueOfStdUint64T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::load_unchecked()</c></summary>
    public nint LoadUnchecked() =>
        Bindings.BSTAtomicValueOfStdUint64T.LoadUncheckedOverload87443bec21f18a3d(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::load_unchecked() const</c></summary>
    public nint LoadUncheckedReadOnly() =>
        Bindings.BSTAtomicValueOfStdUint64T.LoadUncheckedOverload3901c2ae32cf6472(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::operator++()</c></summary>
    public ulong OperatorIncrement() =>
        Bindings.BSTAtomicValueOfStdUint64T.OperatorIncrementOverloaddf947da099b49958(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::operator++(int)</c></summary>
    public ulong OperatorIncrement(int arg0) =>
        Bindings.BSTAtomicValueOfStdUint64T.OperatorIncrementOverload7d06980fdb3f5091(Handle, arg0);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::operator--()</c></summary>
    public ulong OperatorDecrement() =>
        Bindings.BSTAtomicValueOfStdUint64T.OperatorDecrementOverload5376f76eb1b3f364(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::operator--(int)</c></summary>
    public ulong OperatorDecrement(int arg0) =>
        Bindings.BSTAtomicValueOfStdUint64T.OperatorDecrementOverload54913585b5ee2115(Handle, arg0);
}
