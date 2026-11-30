namespace F4Forge.SaveGames;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSSaveLoadFileEntry</c>.</summary>
public sealed class BGSSaveLoadFileEntry : CommonLibObject
{
    internal BGSSaveLoadFileEntry(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSSaveLoadFileEntry? FromHandle(nint address) => address == 0 ? null : new BGSSaveLoadFileEntry(address);

    /// <summary><c>RE::BGSSaveLoadFileEntry::DeleteGame()</c></summary>
    public void DeleteGame() =>
        Bindings.BGSSaveLoadFileEntry.DeleteGame(Handle);

    /// <summary><c>RE::BGSSaveLoadFileEntry::LoadData()</c></summary>
    public void LoadData() =>
        Bindings.BGSSaveLoadFileEntry.LoadData(Handle);
}
