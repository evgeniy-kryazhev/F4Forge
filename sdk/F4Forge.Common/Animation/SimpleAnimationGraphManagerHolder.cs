namespace F4Forge.Animation;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::SimpleAnimationGraphManagerHolder</c>.</summary>
public sealed class SimpleAnimationGraphManagerHolder : CommonLibObject
{
    internal SimpleAnimationGraphManagerHolder(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static SimpleAnimationGraphManagerHolder? FromHandle(nint address) => address == 0 ? null : new SimpleAnimationGraphManagerHolder(address);

    /// <summary><c>RE::SimpleAnimationGraphManagerHolder::BackgroundTaskFinishedLoading()</c></summary>
    public void BackgroundTaskFinishedLoading() =>
        Bindings.SimpleAnimationGraphManagerHolder.BackgroundTaskFinishedLoading(Handle);
}
