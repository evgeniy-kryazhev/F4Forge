namespace F4Forge.Animation;

using F4Forge.Bridge;
using F4Forge.Strings;
using F4Forge.World;

/// <summary>Operations on <c>RE::AnimationSystemUtils</c>.</summary>
public static class AnimationSystemUtils
{
    /// <summary><c>RE::AnimationSystemUtils::WillEventChangeState(const RE::TESObjectREFR&amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public static bool WillEventChangeState(TESObjectREFR @ref, DetailBSFixedStringOfCharAndFalse evn)
    {
        ArgumentNullException.ThrowIfNull(@ref);
        ArgumentNullException.ThrowIfNull(evn);

        return Bindings.AnimationSystemUtils.WillEventChangeState(@ref.Handle, evn.Handle);
    }
}
