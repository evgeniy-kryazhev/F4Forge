namespace F4Forge.SaveGames;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::SavefileMetadata</c>.</summary>
public sealed class SavefileMetadata : CommonLibObject
{
    internal SavefileMetadata(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static SavefileMetadata? FromHandle(nint address) => address == 0 ? null : new SavefileMetadata(address);

    /// <summary><c>RE::SavefileMetadata::FillDataFromFileName(const char *)</c></summary>
    public void FillDataFromFileName(nint saveName) =>
        Bindings.SavefileMetadata.FillDataFromFileName(Handle, saveName);
}
