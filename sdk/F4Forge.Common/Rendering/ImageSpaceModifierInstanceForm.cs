namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::ImageSpaceModifierInstanceForm</c>.</summary>
public sealed class ImageSpaceModifierInstanceForm : CommonLibObject
{
    internal ImageSpaceModifierInstanceForm(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ImageSpaceModifierInstanceForm? FromHandle(nint address) => address == 0 ? null : new ImageSpaceModifierInstanceForm(address);

    /// <summary><c>RE::ImageSpaceModifierInstanceForm::Apply()</c></summary>
    public void Apply() =>
        Bindings.ImageSpaceModifierInstanceForm.Apply(Handle);

    /// <summary><c>RE::ImageSpaceModifierInstanceForm::IsExpired()</c></summary>
    public bool IsExpired() =>
        Bindings.ImageSpaceModifierInstanceForm.IsExpired(Handle);

    /// <summary><c>RE::ImageSpaceModifierInstanceForm::IsForm()</c></summary>
    public ImageSpaceModifierInstanceForm? IsForm()
    {
        var result = Bindings.ImageSpaceModifierInstanceForm.IsForm(Handle);
        return ShareLifetime(ImageSpaceModifierInstanceForm.FromHandle(result));
    }

    /// <summary><c>RE::ImageSpaceModifierInstanceForm::PrintInfo(char *)</c></summary>
    public void PrintInfo(nint buffer) =>
        Bindings.ImageSpaceModifierInstanceForm.PrintInfo(Handle, buffer);

    /// <summary><c>RE::ImageSpaceModifierInstanceForm::Stop(RE::TESImageSpaceModifier*)</c></summary>
    public static void Stop(TESImageSpaceModifier? mod) =>
        Bindings.ImageSpaceModifierInstanceForm.StopOverload27363b3d0cd9b32b(mod?.Handle ?? 0);

    /// <summary><c>RE::ImageSpaceModifierInstanceForm::Stop(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public static void Stop(DetailBSFixedStringOfCharAndFalse name)
    {
        ArgumentNullException.ThrowIfNull(name);

        Bindings.ImageSpaceModifierInstanceForm.StopOverload50a95607c0df5be2(name.Handle);
    }

    /// <summary><c>RE::ImageSpaceModifierInstanceForm::Trigger(RE::TESImageSpaceModifier*, float, RE::NiAVObject*)</c></summary>
    public static ImageSpaceModifierInstanceForm? Trigger(TESImageSpaceModifier? mod, float strength, NiAVObject? target)
    {
        var result = Bindings.ImageSpaceModifierInstanceForm.TriggerOverloaddb451211a72a1409(mod?.Handle ?? 0, strength, target?.Handle ?? 0);
        return ImageSpaceModifierInstanceForm.FromHandle(result);
    }

    /// <summary><c>RE::ImageSpaceModifierInstanceForm::Trigger(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public static ImageSpaceModifierInstanceForm? Trigger(DetailBSFixedStringOfCharAndFalse name)
    {
        ArgumentNullException.ThrowIfNull(name);

        var result = Bindings.ImageSpaceModifierInstanceForm.TriggerOverloadb8f2644d1d1744d4(name.Handle);
        return ImageSpaceModifierInstanceForm.FromHandle(result);
    }
}
