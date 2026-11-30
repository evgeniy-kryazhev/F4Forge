namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::TypeInfo::D</c>.</summary>
public sealed class BSScriptTypeInfoD : CommonLibObject
{
    internal BSScriptTypeInfoD(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptTypeInfoD? FromHandle(nint address) => address == 0 ? null : new BSScriptTypeInfoD(address);

    /// <summary><c>RE::BSScript::TypeInfo::D::D()</c></summary>
    public static OwnedValue<BSScriptTypeInfoD> Create()
    {
        var result = Bindings.BSScriptTypeInfoD.Create();
        return OwnedValue<BSScriptTypeInfoD>.Create(result, static address => new BSScriptTypeInfoD(address));
    }
}
