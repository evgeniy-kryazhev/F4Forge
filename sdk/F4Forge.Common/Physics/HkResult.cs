namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkResult</c>.</summary>
public sealed class HkResult : CommonLibObject
{
    internal HkResult(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkResult? FromHandle(nint address) => address == 0 ? null : new HkResult(address);

    /// <summary><c>RE::hkResult::hkResult()</c></summary>
    public static OwnedValue<HkResult> Create()
    {
        var result = Bindings.HkResult.CreateOverload23ebeed776d2c98b();
        return OwnedValue<HkResult>.Create(result, static address => new HkResult(address));
    }

    /// <summary><c>RE::hkResult::hkResult(RE::hkResultEnum)</c></summary>
    public static OwnedValue<HkResult> Create(int @enum)
    {
        var result = Bindings.HkResult.CreateOverloaddb8756e6230f03af(@enum);
        return OwnedValue<HkResult>.Create(result, static address => new HkResult(address));
    }

    /// <summary><c>RE::hkResult::operator!=(const RE::hkResult&amp;) const</c></summary>
    public bool OperatorNotEqual(HkResult arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        return Bindings.HkResult.OperatorNotEqual(Handle, arg0.Handle);
    }

    /// <summary><c>RE::hkResult::operator=(RE::hkResultEnum)</c></summary>
    public HkResult OperatorAssign(int @enum)
    {
        var result = Bindings.HkResult.OperatorAssign(Handle, @enum);
        return ShareLifetime(new HkResult(result));
    }

    /// <summary><c>RE::hkResult::operator==(const RE::hkResult&amp;) const</c></summary>
    public bool OperatorEqual(HkResult arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        return Bindings.HkResult.OperatorEqual(Handle, arg0.Handle);
    }
}
