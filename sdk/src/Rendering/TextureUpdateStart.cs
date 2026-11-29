namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TextureUpdateStart</c>.</summary>
public sealed class TextureUpdateStart : CommonLibObject
{
    internal TextureUpdateStart(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TextureUpdateStart? FromHandle(nint address) => address == 0 ? null : new TextureUpdateStart(address);

    /// <summary><c>RE::TextureUpdateStart::Update()</c></summary>
    public bool Update() =>
        Bindings.TextureUpdateStart.Update(Handle);
}
