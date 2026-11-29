namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSGraphics::VertexDesc</c>.</summary>
public sealed class BSGraphicsVertexDesc : CommonLibObject
{
    internal BSGraphicsVertexDesc(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSGraphicsVertexDesc? FromHandle(nint address) => address == 0 ? null : new BSGraphicsVertexDesc(address);

    /// <summary><c>RE::BSGraphics::VertexDesc::ClearAttributeOffsets()</c></summary>
    public void ClearAttributeOffsets() =>
        Bindings.BSGraphicsVertexDesc.ClearAttributeOffsets(Handle);

    /// <summary><c>RE::BSGraphics::VertexDesc::ClearFlag(RE::BSGraphics::Vertex::Flags)</c></summary>
    public void ClearFlag(ushort flag) =>
        Bindings.BSGraphicsVertexDesc.ClearFlag(Handle, flag);

    /// <summary><c>RE::BSGraphics::VertexDesc::GetAttributeOffset(RE::BSGraphics::Vertex::Attribute) const</c></summary>
    public uint GetAttributeOffset(byte attribute) =>
        Bindings.BSGraphicsVertexDesc.GetAttributeOffset(Handle, attribute);

    /// <summary><c>RE::BSGraphics::VertexDesc::GetFlags() const</c></summary>
    public ushort GetFlags() =>
        Bindings.BSGraphicsVertexDesc.GetFlags(Handle);

    /// <summary><c>RE::BSGraphics::VertexDesc::GetSize()</c></summary>
    public uint GetSize() =>
        Bindings.BSGraphicsVertexDesc.GetSize(Handle);

    /// <summary><c>RE::BSGraphics::VertexDesc::HasFlag(RE::BSGraphics::Vertex::Flags) const</c></summary>
    public bool HasFlag(ushort flag) =>
        Bindings.BSGraphicsVertexDesc.HasFlag(Handle, flag);

    /// <summary><c>RE::BSGraphics::VertexDesc::SetAttributeOffset(RE::BSGraphics::Vertex::Attribute, unsigned int)</c></summary>
    public void SetAttributeOffset(byte attribute, uint offset) =>
        Bindings.BSGraphicsVertexDesc.SetAttributeOffset(Handle, attribute, offset);

    /// <summary><c>RE::BSGraphics::VertexDesc::SetFlag(RE::BSGraphics::Vertex::Flags)</c></summary>
    public void SetFlag(ushort flag) =>
        Bindings.BSGraphicsVertexDesc.SetFlag(Handle, flag);

    /// <summary><c>RE::BSGraphics::VertexDesc::SetFlags(RE::BSGraphics::Vertex::Flags)</c></summary>
    public void SetFlags(ushort flags) =>
        Bindings.BSGraphicsVertexDesc.SetFlags(Handle, flags);
}
