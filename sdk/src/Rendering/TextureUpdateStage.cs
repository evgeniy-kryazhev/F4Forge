namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TextureUpdateStage</c>.</summary>
public sealed class TextureUpdateStage : CommonLibObject
{
    internal TextureUpdateStage(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TextureUpdateStage? FromHandle(nint address) => address == 0 ? null : new TextureUpdateStage(address);

    /// <summary><c>RE::TextureUpdateStage::Update()</c></summary>
    public bool Update() =>
        Bindings.TextureUpdateStage.Update(Handle);
}
