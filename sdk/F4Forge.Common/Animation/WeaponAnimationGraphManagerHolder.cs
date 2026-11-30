namespace F4Forge.Animation;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::WeaponAnimationGraphManagerHolder</c>.</summary>
public sealed class WeaponAnimationGraphManagerHolder : CommonLibObject
{
    internal WeaponAnimationGraphManagerHolder(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static WeaponAnimationGraphManagerHolder? FromHandle(nint address) => address == 0 ? null : new WeaponAnimationGraphManagerHolder(address);

    /// <summary><c>RE::WeaponAnimationGraphManagerHolder::ProcessEvent(const RE::BSAnimationGraphEvent&amp;, RE::BSTEventSource&lt;RE::BSAnimationGraphEvent&gt; *)</c></summary>
    public int ProcessEvent(nint @event, nint eventSource) =>
        Bindings.WeaponAnimationGraphManagerHolder.ProcessEvent(Handle, @event, eventSource);
}
