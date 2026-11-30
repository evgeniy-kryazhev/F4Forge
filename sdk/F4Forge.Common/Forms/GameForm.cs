using System.Runtime.InteropServices;

namespace F4Forge.Forms;

using F4Forge.Bridge;

/// <summary>A borrowed TESForm. Its properties query the game on the calling thread.</summary>
public sealed class GameForm
{
    private GameForm(nint handle) => Handle = handle;

    /// <summary>The address of the live TESForm.</summary>
    public nint Handle { get; }

    /// <summary>Accesses the CommonLibF4 base form operations.</summary>
    public TESForm AsTESForm() => new(Handle);

    /// <summary>The runtime form ID including the current load index.</summary>
    public uint Id => Bindings.TESForm.GetFormID(Handle);

    /// <summary>The CommonLibF4 ENUM_FORM_ID record type.</summary>
    public int TypeId => Bindings.TESForm.GetFormType(Handle);

    /// <summary>The editor ID when the record provides one.</summary>
    public string? EditorId => Marshal.PtrToStringUTF8(Bindings.TESForm.GetFormEditorID(Handle));

    /// <summary>Gets a typed view when the record type matches.</summary>
    public T? As<T>() where T : class, IGameForm<T>
    {
        return T.FromForm(this);
    }

    internal static T? Match<T>(nint address, int typeId) where T : class, IGameForm<T>
    {
        return typeId == T.FormTypeId ? T.FromHandle(address) : null;
    }

    /// <summary>Wraps an existing TESForm pointer. A null pointer returns null.</summary>
    public static GameForm? FromHandle(nint handle) => handle == 0 ? null : new GameForm(handle);

    /// <summary>Finds a form by runtime ID. Returns null when the form is missing.</summary>
    public static GameForm? Find(uint formId) => FromHandle(Bindings.TESForm.GetFormByID(formId));

    /// <summary>Finds a form by runtime ID and checks its record type.</summary>
    public static T? Find<T>(uint formId) where T : class, IGameForm<T> => Find(formId)?.As<T>();

    /// <summary>Finds a registered form by its editor ID.</summary>
    public static GameForm? FindByEditorId(string editorId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(editorId);
        if (editorId.Contains('\0'))
        {
            throw new ArgumentException("An editor ID cannot contain a null character.", nameof(editorId));
        }
        var text = Marshal.StringToCoTaskMemUTF8(editorId);
        try
        {
            using var key = Bindings.DetailBSFixedStringOfCharAndFalse.CreateOverloadd476bb224ba048d2(text);
            return FromHandle(Bindings.TESForm.GetFormByEditorID(key.Address));
        }
        finally
        {
            Marshal.FreeCoTaskMem(text);
        }
    }

    /// <summary>Finds a registered form by editor ID and checks its record type.</summary>
    public static T? FindByEditorId<T>(string editorId) where T : class, IGameForm<T> => FindByEditorId(editorId)?.As<T>();
}
