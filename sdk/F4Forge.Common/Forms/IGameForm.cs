namespace F4Forge.Forms;

/// <summary>A typed SDK view of a TESForm with a specific CommonLibF4 record type.</summary>
public interface IGameForm<TSelf> where TSelf : class, IGameForm<TSelf>
{
    /// <summary>The matching CommonLibF4 ENUM_FORM_ID value.</summary>
    static abstract int FormTypeId { get; }

    /// <summary>Wraps a borrowed address that has already been checked against FormTypeId.</summary>
    static abstract TSelf? FromHandle(nint handle);

    /// <summary>Checks the native type. Views of a base class can override this to accept derived records.</summary>
    static virtual TSelf? FromForm(GameForm form)
    {
        ArgumentNullException.ThrowIfNull(form);
        return GameForm.Match<TSelf>(form.Handle, form.TypeId);
    }
}
