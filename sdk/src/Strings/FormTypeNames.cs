namespace F4Forge.Strings;

using System.Runtime.InteropServices;
using F4Forge.Bridge;
using F4Forge.Forms;

/// <summary>Names for CommonLib form record types.</summary>
public static class FormTypeNames
{
    // TESForm::GetFormEnumString returns a span of 159 entries; both native lookups index it directly.
    private const int RecordTypeCount = 159;

    /// <summary>Copies the record type name to a managed string.</summary>
    public static string? GetName(int formType)
    {
        ValidateRecordType(formType);
        return Marshal.PtrToStringUTF8(TESForm.GetFormTypeString(formType));
    }

    /// <summary><c>std::to_string(RE::ENUM_FORM_ID)</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public static NativeValue ToNativeString(int formType)
    {
        ValidateRecordType(formType);
        return Bindings.Std.GlobalFunctions.ToString(formType);
    }

    private static void ValidateRecordType(int formType)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(formType);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(formType, RecordTypeCount);
    }
}
