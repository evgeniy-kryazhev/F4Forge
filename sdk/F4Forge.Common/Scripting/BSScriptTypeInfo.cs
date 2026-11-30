namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::TypeInfo</c>.</summary>
public sealed class BSScriptTypeInfo : CommonLibObject
{
    internal BSScriptTypeInfo(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptTypeInfo? FromHandle(nint address) => address == 0 ? null : new BSScriptTypeInfo(address);

    /// <summary><c>RE::BSScript::TypeInfo::GetComplexType() const</c></summary>
    public BSScriptIComplexType? GetComplexType()
    {
        var result = Bindings.BSScriptTypeInfo.GetComplexType(Handle);
        return ShareLifetime(BSScriptIComplexType.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::TypeInfo::GetObjectTypeInfo() const</c></summary>
    public BSScriptObjectTypeInfo? GetObjectTypeInfo()
    {
        var result = Bindings.BSScriptTypeInfo.GetObjectTypeInfo(Handle);
        return ShareLifetime(BSScriptObjectTypeInfo.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::TypeInfo::GetRawType() const</c></summary>
    public uint GetRawType() =>
        Bindings.BSScriptTypeInfo.GetRawType(Handle);

    /// <summary><c>RE::BSScript::TypeInfo::GetStructTypeInfo() const</c></summary>
    public BSScriptStructTypeInfo? GetStructTypeInfo()
    {
        var result = Bindings.BSScriptTypeInfo.GetStructTypeInfo(Handle);
        return ShareLifetime(BSScriptStructTypeInfo.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::TypeInfo::IsArray() const</c></summary>
    public bool IsArray() =>
        Bindings.BSScriptTypeInfo.IsArray(Handle);

    /// <summary><c>RE::BSScript::TypeInfo::IsComplex() const</c></summary>
    public bool IsComplex() =>
        Bindings.BSScriptTypeInfo.IsComplex(Handle);

    /// <summary><c>RE::BSScript::TypeInfo::IsComplexTypeArray() const</c></summary>
    public bool IsComplexTypeArray() =>
        Bindings.BSScriptTypeInfo.IsComplexTypeArray(Handle);

    /// <summary><c>RE::BSScript::TypeInfo::IsObject() const</c></summary>
    public bool IsObject() =>
        Bindings.BSScriptTypeInfo.IsObject(Handle);

    /// <summary><c>RE::BSScript::TypeInfo::IsObjectArray() const</c></summary>
    public bool IsObjectArray() =>
        Bindings.BSScriptTypeInfo.IsObjectArray(Handle);

    /// <summary><c>RE::BSScript::TypeInfo::IsStruct() const</c></summary>
    public bool IsStruct() =>
        Bindings.BSScriptTypeInfo.IsStruct(Handle);

    /// <summary><c>RE::BSScript::TypeInfo::IsStructArray() const</c></summary>
    public bool IsStructArray() =>
        Bindings.BSScriptTypeInfo.IsStructArray(Handle);

    /// <summary><c>RE::BSScript::TypeInfo::SetArray(bool)</c></summary>
    public void SetArray(bool set) =>
        Bindings.BSScriptTypeInfo.SetArray(Handle, set);

    /// <summary><c>RE::BSScript::TypeInfo::TypeInfo()</c></summary>
    public static OwnedValue<BSScriptTypeInfo> Create()
    {
        var result = Bindings.BSScriptTypeInfo.CreateOverloadcced38fedb49bb9f();
        return OwnedValue<BSScriptTypeInfo>.Create(result, static address => new BSScriptTypeInfo(address));
    }

    /// <summary><c>RE::BSScript::TypeInfo::TypeInfo(RE::BSScript::IComplexType *)</c></summary>
    public static OwnedValue<BSScriptTypeInfo> Create(BSScriptIComplexType? type)
    {
        var result = Bindings.BSScriptTypeInfo.CreateOverloadc8de8c069b769531(type?.Handle ?? 0);
        return OwnedValue<BSScriptTypeInfo>.Create(result, static address => new BSScriptTypeInfo(address));
    }

    /// <summary><c>RE::BSScript::TypeInfo::TypeInfo(RE::BSScript::TypeInfo &amp;&amp;)</c></summary>
    public static OwnedValue<BSScriptTypeInfo> Create(nint rhs)
    {
        var result = Bindings.BSScriptTypeInfo.CreateOverload1795a35618177150(rhs);
        return OwnedValue<BSScriptTypeInfo>.Create(result, static address => new BSScriptTypeInfo(address));
    }

    /// <summary><c>RE::BSScript::TypeInfo::TypeInfo(RE::BSScript::TypeInfo::RawType)</c></summary>
    public static OwnedValue<BSScriptTypeInfo> Create(uint type)
    {
        var result = Bindings.BSScriptTypeInfo.CreateOverload5ec504dcf6f349f4(type);
        return OwnedValue<BSScriptTypeInfo>.Create(result, static address => new BSScriptTypeInfo(address));
    }

    /// <summary><c>RE::BSScript::TypeInfo::TypeInfo(const RE::BSScript::TypeInfo &amp;)</c></summary>
    public static OwnedValue<BSScriptTypeInfo> Create(BSScriptTypeInfo rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.BSScriptTypeInfo.CreateOverloadde78dcf74d59249d(rhs.Handle);
        return OwnedValue<BSScriptTypeInfo>.Create(result, static address => new BSScriptTypeInfo(address));
    }

    /// <summary><c>RE::BSScript::TypeInfo::operator=(RE::BSScript::IComplexType *)</c></summary>
    public BSScriptTypeInfo OperatorAssign(BSScriptIComplexType? type)
    {
        var result = Bindings.BSScriptTypeInfo.OperatorAssignOverload95d681847e1c0d90(Handle, type?.Handle ?? 0);
        return ShareLifetime(new BSScriptTypeInfo(result));
    }

    /// <summary><c>RE::BSScript::TypeInfo::operator=(RE::BSScript::TypeInfo &amp;&amp;)</c></summary>
    public BSScriptTypeInfo OperatorAssignOverload308d4af9857199b(nint rhs)
    {
        var result = Bindings.BSScriptTypeInfo.OperatorAssignOverloadaacd26e96a8f5623(Handle, rhs);
        return ShareLifetime(new BSScriptTypeInfo(result));
    }

    /// <summary><c>RE::BSScript::TypeInfo::operator=(RE::BSScript::TypeInfo::RawType)</c></summary>
    public BSScriptTypeInfo OperatorAssign(uint type)
    {
        var result = Bindings.BSScriptTypeInfo.OperatorAssignOverloadaa055ce065d79f45(Handle, type);
        return ShareLifetime(new BSScriptTypeInfo(result));
    }

    /// <summary><c>RE::BSScript::TypeInfo::operator=(const RE::BSScript::TypeInfo &amp;)</c></summary>
    public BSScriptTypeInfo OperatorAssign(BSScriptTypeInfo rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.BSScriptTypeInfo.OperatorAssignOverload1b19a4c23ad0e234(Handle, rhs.Handle);
        return ShareLifetime(new BSScriptTypeInfo(result));
    }
}
