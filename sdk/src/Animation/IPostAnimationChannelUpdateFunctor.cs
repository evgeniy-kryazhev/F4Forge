namespace F4Forge.Animation;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::IPostAnimationChannelUpdateFunctor</c>.</summary>
public sealed class IPostAnimationChannelUpdateFunctor : CommonLibObject
{
    internal IPostAnimationChannelUpdateFunctor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IPostAnimationChannelUpdateFunctor? FromHandle(nint address) => address == 0 ? null : new IPostAnimationChannelUpdateFunctor(address);

    /// <summary><c>RE::IPostAnimationChannelUpdateFunctor::DoPostAnimationChannelUpdate()</c></summary>
    public void DoPostAnimationChannelUpdate() =>
        Bindings.IPostAnimationChannelUpdateFunctor.DoPostAnimationChannelUpdate(Handle);
}
