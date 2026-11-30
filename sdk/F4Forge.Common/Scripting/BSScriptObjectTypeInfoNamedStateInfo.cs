namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::ObjectTypeInfo::NamedStateInfo</c>.</summary>
public sealed class BSScriptObjectTypeInfoNamedStateInfo : CommonLibObject
{
    internal BSScriptObjectTypeInfoNamedStateInfo(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptObjectTypeInfoNamedStateInfo? FromHandle(nint address) => address == 0 ? null : new BSScriptObjectTypeInfoNamedStateInfo(address);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::NamedStateInfo::GetFuncIter()</c></summary>
    public nint GetFuncIter() =>
        Bindings.BSScriptObjectTypeInfoNamedStateInfo.GetFuncIterOverload85f958c88c8cf3d0(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::NamedStateInfo::GetFuncIter() const</c></summary>
    public nint GetFuncIterReadOnly() =>
        Bindings.BSScriptObjectTypeInfoNamedStateInfo.GetFuncIterOverload674d01e312161003(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::NamedStateInfo::GetNumFuncs() const</c></summary>
    public uint GetNumFuncs() =>
        Bindings.BSScriptObjectTypeInfoNamedStateInfo.GetNumFuncs(Handle);
}
