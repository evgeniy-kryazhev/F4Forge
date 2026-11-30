namespace F4Forge.SaveGames;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Typed view of <c>RE::BGSSaveGameBuffer</c>.</summary>
public sealed class BGSSaveGameBuffer : CommonLibObject
{
    internal BGSSaveGameBuffer(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSSaveGameBuffer? FromHandle(nint address) => address == 0 ? null : new BGSSaveGameBuffer(address);

    /// <summary><c>RE::BGSSaveGameBuffer::GetActor()</c></summary>
    public Actor? GetActor()
    {
        var result = Bindings.BGSSaveGameBuffer.GetActor(Handle);
        return Actor.FromHandle(result);
    }

    /// <summary><c>RE::BGSSaveGameBuffer::GetForm()</c></summary>
    public TESForm? GetForm()
    {
        var result = Bindings.BGSSaveGameBuffer.GetForm(Handle);
        return ShareLifetime(TESForm.FromHandle(result));
    }

    /// <summary><c>RE::BGSSaveGameBuffer::GetReference()</c></summary>
    public TESObjectREFR? GetReference()
    {
        var result = Bindings.BGSSaveGameBuffer.GetReference(Handle);
        return ShareLifetime(TESObjectREFR.FromHandle(result));
    }

    /// <summary><c>RE::BGSSaveGameBuffer::SaveDataEndian(const void *, unsigned int)</c></summary>
    public void SaveDataEndian(nint data, uint size) =>
        Bindings.BGSSaveGameBuffer.SaveDataEndian(Handle, data, size);
}
