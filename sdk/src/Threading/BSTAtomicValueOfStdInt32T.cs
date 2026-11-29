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
        var result = Bindings.BSTAtomicValueOfStdInt32T.CreateOverloadfe05d3f328a2e4ff(arg0);
        return OwnedValue<BSTAtomicValueOfStdInt32T>.Create(result, static address => new BSTAtomicValueOfStdInt32T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::BSTAtomicValue(const RE::BSTAtomicValue&lt;std::int32_t&gt; &amp;)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdInt32T> Create(BSTAtomicValueOfStdInt32T arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSTAtomicValueOfStdInt32T.CreateOverload3be9ba639f2f7516(arg0.Handle);
        return OwnedValue<BSTAtomicValueOfStdInt32T>.Create(result, static address => new BSTAtomicValueOfStdInt32T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::BSTAtomicValue(int)</c></summary>
    public static OwnedValue<BSTAtomicValueOfStdInt32T> Create(int rhs)
    {
        var result = Bindings.BSTAtomicValueOfStdInt32T.CreateOverload814fd34456400f22(rhs);
        return OwnedValue<BSTAtomicValueOfStdInt32T>.Create(result, static address => new BSTAtomicValueOfStdInt32T(address));
    }

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::load_unchecked()</c></summary>
    public nint LoadUnchecked() =>
        Bindings.BSTAtomicValueOfStdInt32T.LoadUncheckedOverload888e370da159d153(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::load_unchecked() const</c></summary>
    public nint LoadUncheckedReadOnly() =>
        Bindings.BSTAtomicValueOfStdInt32T.LoadUncheckedOverload44a6296d2ed60748(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::operator++()</c></summary>
    public int OperatorIncrement() =>
        Bindings.BSTAtomicValueOfStdInt32T.OperatorIncrementOverloadf477764e1d85b57e(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::operator++(int)</c></summary>
    public int OperatorIncrement(int arg0) =>
        Bindings.BSTAtomicValueOfStdInt32T.OperatorIncrementOverload63a8850b039ca09f(Handle, arg0);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::operator--()</c></summary>
    public int OperatorDecrement() =>
        Bindings.BSTAtomicValueOfStdInt32T.OperatorDecrementOverload9c5b947ef37f704a(Handle);

    /// <summary><c>RE::BSTAtomicValue&lt;std::int32_t&gt;::operator--(int)</c></summary>
    public int OperatorDecrement(int arg0) =>
        Bindings.BSTAtomicValueOfStdInt32T.OperatorDecrementOverloadfdce4b3bd85bbad3(Handle, arg0);
}
