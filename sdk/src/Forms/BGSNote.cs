namespace F4Forge.Forms;

using F4Forge.Audio;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Dialogue;
using F4Forge.Strings;
using F4Forge.World;

/// <summary>Typed view of <c>RE::BGSNote</c>.</summary>
public sealed class BGSNote : CommonLibObject, IGameForm<BGSNote>
{
    internal BGSNote(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSNote? FromHandle(nint address) => address == 0 ? null : new BGSNote(address);

    /// <summary>Views the same native address as its primary TESBoundObject base subobject.</summary>
    public TESBoundObject AsTESBoundObject() => ShareLifetime(new TESBoundObject(Handle));

    /// <summary>Views the same native address as its primary TESObject base subobject.</summary>
    public TESObject AsTESObject() => ShareLifetime(new TESObject(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x32;

    /// <summary><c>RE::BGSNote::GetNoteProgram()</c></summary>
    public OwnedValue<DetailBSFixedStringOfCharAndFalse> GetNoteProgram()
    {
        var result = Bindings.BGSNote.GetNoteProgram(Handle);
        return OwnedValue<DetailBSFixedStringOfCharAndFalse>.Create(result, static address => new DetailBSFixedStringOfCharAndFalse(address));
    }

    /// <summary><c>RE::BGSNote::GetNoteScene()</c></summary>
    public BGSScene? GetNoteScene()
    {
        var result = Bindings.BGSNote.GetNoteScene(Handle);
        return ShareLifetime(BGSScene.FromHandle(result));
    }

    /// <summary><c>RE::BGSNote::GetNoteSound()</c></summary>
    public BGSSoundDescriptorForm? GetNoteSound()
    {
        var result = Bindings.BGSNote.GetNoteSound(Handle);
        return ShareLifetime(BGSSoundDescriptorForm.FromHandle(result));
    }

    /// <summary><c>RE::BGSNote::GetNoteTerminal()</c></summary>
    public BGSTerminal? GetNoteTerminal()
    {
        var result = Bindings.BGSNote.GetNoteTerminal(Handle);
        return ShareLifetime(BGSTerminal.FromHandle(result));
    }
}
