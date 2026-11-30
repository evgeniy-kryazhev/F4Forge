namespace F4Forge.Magic;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ActiveEffect</c>.</summary>
public sealed class ActiveEffect : CommonLibObject
{
    internal ActiveEffect(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ActiveEffect? FromHandle(nint address) => address == 0 ? null : new ActiveEffect(address);

    /// <summary><c>RE::ActiveEffect::CheckDisplacementSpellOnTarget()</c></summary>
    public bool CheckDisplacementSpellOnTarget() =>
        Bindings.ActiveEffect.CheckDisplacementSpellOnTarget(Handle);
}
