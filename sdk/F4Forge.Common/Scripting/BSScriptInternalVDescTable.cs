namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::Internal::VDescTable</c>.</summary>
public sealed class BSScriptInternalVDescTable : CommonLibObject
{
    internal BSScriptInternalVDescTable(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptInternalVDescTable? FromHandle(nint address) => address == 0 ? null : new BSScriptInternalVDescTable(address);

    /// <summary><c>RE::BSScript::Internal::VDescTable::VDescTable(unsigned short, unsigned short)</c></summary>
    public static OwnedValue<BSScriptInternalVDescTable> Create(ushort @params, ushort locals)
    {
        var result = Bindings.BSScriptInternalVDescTable.Create(@params, locals);
        return OwnedValue<BSScriptInternalVDescTable>.Create(result, static address => new BSScriptInternalVDescTable(address));
    }
}
