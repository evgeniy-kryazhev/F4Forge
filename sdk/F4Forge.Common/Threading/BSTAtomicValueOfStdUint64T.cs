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
        var result = Bindings.BSTAtomicValueOfUnsignedLongLong.CreateOverloada0adea11c15e7c5d(arg0);
        return OwnedValue<BSTAtomicValueOfStdUint64T>.Create(result, static address => new BSTAtomicValueOfStdUint64T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::BSTAtomicValue(const RE::BSTAtomicValue&lt;std::uint64_t&gt; &amp;)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdUint64T> Create(BSTAtomicValueOfStdUint64T arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSTAtomicValueOfUnsignedLongLong.CreateOverloadf2d1346a3970865a(arg0.Handle);
        return OwnedValue<BSTAtomicValueOfStdUint64T>.Create(result, static address => new BSTAtomicValueOfStdUint64T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::BSTAtomicValue(unsigned long long)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdUint64T> Create(ulong rhs)
    {
        var result = Bindings.BSTAtomicValueOfUnsignedLongLong.CreateOverload3bf33f57c4c6b4f5(rhs);
        return OwnedValue<BSTAtomicValueOfStdUint64T>.Create(result, static address => new BSTAtomicValueOfStdUint64T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::load_unchecked()</c></summary>
    public nint LoadUnchecked() =>
        Bindings.BSTAtomicValueOfUnsignedLongLong.LoadUncheckedOverload4695a6a10931ff26(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::load_unchecked() const</c></summary>
    public nint LoadUncheckedReadOnly() =>
        Bindings.BSTAtomicValueOfUnsignedLongLong.LoadUncheckedOverloadc3e3d6c90fda45f9(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::operator++()</c></summary>
    public ulong OperatorIncrement() =>
        Bindings.BSTAtomicValueOfUnsignedLongLong.OperatorIncrementOverloadf162da320786feeb(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::operator++(int)</c></summary>
    public ulong OperatorIncrement(int arg0) =>
        Bindings.BSTAtomicValueOfUnsignedLongLong.OperatorIncrementOverload5d1a5d999c69a588(Handle, arg0);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::operator--()</c></summary>
    public ulong OperatorDecrement() =>
        Bindings.BSTAtomicValueOfUnsignedLongLong.OperatorDecrementOverload9fefac6402f9003b(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::uint64_t&gt;::operator--(int)</c></summary>
    public ulong OperatorDecrement(int arg0) =>
        Bindings.BSTAtomicValueOfUnsignedLongLong.OperatorDecrementOverloadf0e0b859aa6af598(Handle, arg0);
}
