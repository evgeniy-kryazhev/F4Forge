namespace F4Forge.Scaleform.Values;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::Value::ValueUnion</c>.</summary>
public sealed class GFxValueValueUnion : CommonLibObject
{
    internal GFxValueValueUnion(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxValueValueUnion? FromHandle(nint address) => address == 0 ? null : new GFxValueValueUnion(address);

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::ValueUnion()</c></summary>
    public static OwnedValue<GFxValueValueUnion> Create() =>
        OwnedValue<GFxValueValueUnion>.Create(Bindings.Scaleform.GFxValueValueUnion.CreateOverload49d5c62838d319dc(), static address => new GFxValueValueUnion(address));

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::ValueUnion(Scaleform::GFx::Value::ValueUnion &amp;&amp;)</c></summary>
    public static OwnedValue<GFxValueValueUnion> MoveFrom(GFxValueValueUnion source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return OwnedValue<GFxValueValueUnion>.Create(Bindings.Scaleform.GFxValueValueUnion.CreateOverloadbe4d3bac8149ce50(source.Handle), static address => new GFxValueValueUnion(address));
    }

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::ValueUnion(bool)</c></summary>
    public static OwnedValue<GFxValueValueUnion> Create(bool rhs) =>
        OwnedValue<GFxValueValueUnion>.Create(Bindings.Scaleform.GFxValueValueUnion.CreateOverloadb723dbd3266188e4(rhs), static address => new GFxValueValueUnion(address));

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::ValueUnion(const Scaleform::GFx::Value::ValueUnion &amp;)</c></summary>
    public static OwnedValue<GFxValueValueUnion> Create(GFxValueValueUnion rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);
        return OwnedValue<GFxValueValueUnion>.Create(Bindings.Scaleform.GFxValueValueUnion.CreateOverload83e6a7b27b7cff9(rhs.Handle), static address => new GFxValueValueUnion(address));
    }

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::ValueUnion(const char *)</c></summary>
    /// <remarks>The native string storage must remain valid while the value refers to it.</remarks>
    public static OwnedValue<GFxValueValueUnion> CreateFromUtf8Pointer(nint rhs) =>
        OwnedValue<GFxValueValueUnion>.Create(Bindings.Scaleform.GFxValueValueUnion.CreateOverloadf053cdfd37e795f5(rhs), static address => new GFxValueValueUnion(address));

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::ValueUnion(const wchar_t *)</c></summary>
    /// <remarks>The native string storage must remain valid while the value refers to it.</remarks>
    public static OwnedValue<GFxValueValueUnion> CreateFromUtf16Pointer(nint rhs) =>
        OwnedValue<GFxValueValueUnion>.Create(Bindings.Scaleform.GFxValueValueUnion.CreateOverloada8b2504190a0aa8f(rhs), static address => new GFxValueValueUnion(address));

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::ValueUnion(double)</c></summary>
    public static OwnedValue<GFxValueValueUnion> Create(double rhs) =>
        OwnedValue<GFxValueValueUnion>.Create(Bindings.Scaleform.GFxValueValueUnion.CreateOverload90679f1eb788ad0b(rhs), static address => new GFxValueValueUnion(address));

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::ValueUnion(int)</c></summary>
    public static OwnedValue<GFxValueValueUnion> Create(int rhs) =>
        OwnedValue<GFxValueValueUnion>.Create(Bindings.Scaleform.GFxValueValueUnion.CreateOverload2301913a61afbe7d(rhs), static address => new GFxValueValueUnion(address));

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::ValueUnion(unsigned int)</c></summary>
    public static OwnedValue<GFxValueValueUnion> Create(uint rhs) =>
        OwnedValue<GFxValueValueUnion>.Create(Bindings.Scaleform.GFxValueValueUnion.CreateOverload59d96328c1f141ce(rhs), static address => new GFxValueValueUnion(address));

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::operator=(Scaleform::GFx::Value::ValueUnion &amp;&amp;)</c></summary>
    public GFxValueValueUnion? AssignMoved(GFxValueValueUnion source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return ShareLifetime(GFxValueValueUnion.FromHandle(Bindings.Scaleform.GFxValueValueUnion.OperatorAssignOverloadc8d3322425aad1d5(Handle, source.Handle)));
    }

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::operator=(bool)</c></summary>
    public GFxValueValueUnion? OperatorAssign(bool rhs) =>
        ShareLifetime(GFxValueValueUnion.FromHandle(Bindings.Scaleform.GFxValueValueUnion.OperatorAssignOverloadad92625a9bf90ea9(Handle, rhs)));

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::operator=(const Scaleform::GFx::Value::ValueUnion &amp;)</c></summary>
    public GFxValueValueUnion? OperatorAssign(GFxValueValueUnion rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);
        return ShareLifetime(GFxValueValueUnion.FromHandle(Bindings.Scaleform.GFxValueValueUnion.OperatorAssignOverload235bb9ad1efa3a6a(Handle, rhs.Handle)));
    }

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::operator=(const char *)</c></summary>
    /// <remarks>The native string storage must remain valid while the value refers to it.</remarks>
    public GFxValueValueUnion? AssignUtf8Pointer(nint rhs) =>
        ShareLifetime(GFxValueValueUnion.FromHandle(Bindings.Scaleform.GFxValueValueUnion.OperatorAssignOverload7cf0a5cb4de4e4a4(Handle, rhs)));

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::operator=(const wchar_t *)</c></summary>
    /// <remarks>The native string storage must remain valid while the value refers to it.</remarks>
    public GFxValueValueUnion? AssignUtf16Pointer(nint rhs) =>
        ShareLifetime(GFxValueValueUnion.FromHandle(Bindings.Scaleform.GFxValueValueUnion.OperatorAssignOverload453236b79da7fd9c(Handle, rhs)));

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::operator=(double)</c></summary>
    public GFxValueValueUnion? OperatorAssign(double rhs) =>
        ShareLifetime(GFxValueValueUnion.FromHandle(Bindings.Scaleform.GFxValueValueUnion.OperatorAssignOverload65e0252596592476(Handle, rhs)));

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::operator=(int)</c></summary>
    public GFxValueValueUnion? OperatorAssign(int rhs) =>
        ShareLifetime(GFxValueValueUnion.FromHandle(Bindings.Scaleform.GFxValueValueUnion.OperatorAssignOverloada33e3a77a6e3faba(Handle, rhs)));

    /// <summary><c>Scaleform::GFx::Value::ValueUnion::operator=(unsigned int)</c></summary>
    public GFxValueValueUnion? OperatorAssign(uint rhs) =>
        ShareLifetime(GFxValueValueUnion.FromHandle(Bindings.Scaleform.GFxValueValueUnion.OperatorAssignOverload346644cddb03911b(Handle, rhs)));
}
