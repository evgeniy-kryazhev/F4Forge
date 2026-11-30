namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TextureUpdateDone</c>.</summary>
public sealed class TextureUpdateDone : CommonLibObject
{
    internal TextureUpdateDone(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TextureUpdateDone? FromHandle(nint address) => address == 0 ? null : new TextureUpdateDone(address);

    /// <summary><c>RE::TextureUpdateDone::Update()</c></summary>
    public bool Update() =>
        Bindings.TextureUpdateDone.Update(Handle);
}
