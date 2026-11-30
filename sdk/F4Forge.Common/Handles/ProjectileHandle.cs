namespace F4Forge.Handles;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSPointerHandle&lt;RE::Projectile, RE::BSUntypedPointerHandle&lt;&gt;&gt;</c>.</summary>
public sealed class ProjectileHandle : CommonLibObject
{
    internal ProjectileHandle(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ProjectileHandle? FromHandle(nint address) => address == 0 ? null : new ProjectileHandle(address);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Projectile, RE::BSUntypedPointerHandle&lt;&gt;&gt;::BSPointerHandle(const RE::BSPointerHandle&lt;RE::Projectile, RE::BSUntypedPointerHandle&lt;&gt;&gt; &amp;)</c></summary>
    public static OwnedValue<ProjectileHandle> Create(ProjectileHandle arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSPointerHandleOfREProjectileAndREBSUntypedPointerHandleOf21UAnd5U.CreateOverload9f4868d74018eac7(arg0.Handle);
        return OwnedValue<ProjectileHandle>.Create(result, static address => new ProjectileHandle(address));
    }

    /// <summary><c>RE::BSPointerHandle&lt;RE::Projectile, RE::BSUntypedPointerHandle&lt;&gt;&gt;::get() const</c></summary>
    public NativeValue Get() =>
        Bindings.BSPointerHandleOfREProjectileAndREBSUntypedPointerHandleOf21UAnd5U.Get(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Projectile, RE::BSUntypedPointerHandle&lt;&gt;&gt;::get_handle()</c></summary>
    public uint GetHandle() =>
        Bindings.BSPointerHandleOfREProjectileAndREBSUntypedPointerHandleOf21UAnd5U.GetHandle(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Projectile, RE::BSUntypedPointerHandle&lt;&gt;&gt;::operator bool() const</c></summary>
    public bool Convert() =>
        Bindings.BSPointerHandleOfREProjectileAndREBSUntypedPointerHandleOf21UAnd5U.Convert(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Projectile, RE::BSUntypedPointerHandle&lt;&gt;&gt;::operator*() const</c></summary>
    public NativeValue OperatorMultiply() =>
        Bindings.BSPointerHandleOfREProjectileAndREBSUntypedPointerHandleOf21UAnd5U.OperatorMultiply(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Projectile, RE::BSUntypedPointerHandle&lt;&gt;&gt;::operator-&gt;() const</c></summary>
    public NativeValue OperatorArrow() =>
        Bindings.BSPointerHandleOfREProjectileAndREBSUntypedPointerHandleOf21UAnd5U.OperatorArrow(Handle);

    /// <summary><c>RE::BSPointerHandle&lt;RE::Projectile, RE::BSUntypedPointerHandle&lt;&gt;&gt;::reset()</c></summary>
    public void Reset() =>
        Bindings.BSPointerHandleOfREProjectileAndREBSUntypedPointerHandleOf21UAnd5U.Reset(Handle);
}
