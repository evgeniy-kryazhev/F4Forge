namespace F4Forge.Animation;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Handles;
using F4Forge.Memory;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::BipedAnim</c>.</summary>
public sealed class BipedAnim : CommonLibObject
{
    internal BipedAnim(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BipedAnim? FromHandle(nint address) => address == 0 ? null : new BipedAnim(address);

    /// <summary>Views the same native address as its primary BSIntrusiveRefCounted base subobject.</summary>
    public BSIntrusiveRefCounted AsBSIntrusiveRefCounted() => ShareLifetime(new BSIntrusiveRefCounted(Handle));

    /// <summary><c>RE::BipedAnim::GetBipObject(RE::BIPED_OBJECT)</c></summary>
    public nint GetBipObject(int bipedObject) =>
        Bindings.BipedAnim.GetBipObjectOverload976b190d071b2c60(Handle, bipedObject);

    /// <summary><c>RE::BipedAnim::GetBipObject(RE::BIPED_OBJECT) const</c></summary>
    public nint GetBipObjectOverloaddf79222a7a56ac0(int bipedObject) =>
        Bindings.BipedAnim.GetBipObjectOverloade7732d6651f20153(Handle, bipedObject);

    /// <summary><c>RE::BipedAnim::GetRequester() const</c></summary>
    public OwnedValue<WorldReferenceHandle> GetRequester()
    {
        var result = Bindings.BipedAnim.GetRequester(Handle);
        return OwnedValue<WorldReferenceHandle>.Create(result, static address => new WorldReferenceHandle(address));
    }

    /// <summary><c>RE::BipedAnim::GetRoot() const</c></summary>
    public NiNode? GetRoot()
    {
        var result = Bindings.BipedAnim.GetRoot(Handle);
        return ShareLifetime(NiNode.FromHandle(result));
    }
}
