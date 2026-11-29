namespace F4Forge.Combat;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Typed view of <c>RE::Explosion</c>.</summary>
public sealed class Explosion : CommonLibObject
{
    internal Explosion(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static Explosion? FromHandle(nint address) => address == 0 ? null : new Explosion(address);

    /// <summary>Views the same native address as its primary TESObjectREFR base subobject.</summary>
    public TESObjectREFR AsTESObjectREFR() => ShareLifetime(new TESObjectREFR(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::Explosion::FindTargets()</c></summary>
    public void FindTargets() =>
        Bindings.Explosion.FindTargets(Handle);

    /// <summary><c>RE::Explosion::Initialize()</c></summary>
    public void Initialize() =>
        Bindings.Explosion.Initialize(Handle);

    /// <summary><c>RE::Explosion::Update(float)</c></summary>
    public void Update(float delta) =>
        Bindings.Explosion.Update(Handle, delta);
}
