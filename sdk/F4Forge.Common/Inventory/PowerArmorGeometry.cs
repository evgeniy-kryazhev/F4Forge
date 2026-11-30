namespace F4Forge.Inventory;

using F4Forge.Animation;
using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PowerArmorGeometry</c>.</summary>
public sealed class PowerArmorGeometry : CommonLibObject
{
    internal PowerArmorGeometry(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PowerArmorGeometry? FromHandle(nint address) => address == 0 ? null : new PowerArmorGeometry(address);

    /// <summary>Views the same native address as its primary SimpleAnimationGraphManagerHolder base subobject.</summary>
    public SimpleAnimationGraphManagerHolder AsSimpleAnimationGraphManagerHolder() => ShareLifetime(new SimpleAnimationGraphManagerHolder(Handle));

    /// <summary><c>RE::PowerArmorGeometry::BackgroundTaskFinishedLoading()</c></summary>
    public void BackgroundTaskFinishedLoading() =>
        Bindings.PowerArmorGeometry.BackgroundTaskFinishedLoading(Handle);

    /// <summary><c>RE::PowerArmorGeometry::GetSingleton()</c></summary>
    public static PowerArmorGeometry? GetSingleton()
    {
        var result = Bindings.PowerArmorGeometry.GetSingleton();
        return PowerArmorGeometry.FromHandle(result);
    }

    /// <summary><c>RE::PowerArmorGeometry::HidePipboyPAGeometry()</c></summary>
    public void HidePipboyPAGeometry() =>
        Bindings.PowerArmorGeometry.HidePipboyPAGeometry(Handle);

    /// <summary><c>RE::PowerArmorGeometry::ProcessEvent(const RE::ExitPowerArmor::Event &amp;, RE::BSTEventSource&lt;RE::ExitPowerArmor::Event&gt; *)</c></summary>
    public int ProcessEventOverload78e630ec66009d7e(nint @event, nint source) =>
        Bindings.PowerArmorGeometry.ProcessEventOverload25e7fc6b25eec8c6(Handle, @event, source);

    /// <summary><c>RE::PowerArmorGeometry::ProcessEvent(const RE::PreloadPowerArmor::Event &amp;, RE::BSTEventSource&lt;RE::PreloadPowerArmor::Event&gt; *)</c></summary>
    public int ProcessEventOverloadbcba07e96676faa0(nint @event, nint source) =>
        Bindings.PowerArmorGeometry.ProcessEventOverload8e934a646d7f9bba(Handle, @event, source);

    /// <summary><c>RE::PowerArmorGeometry::ShowPipboyPAGeometry()</c></summary>
    public void ShowPipboyPAGeometry() =>
        Bindings.PowerArmorGeometry.ShowPipboyPAGeometry(Handle);
}
