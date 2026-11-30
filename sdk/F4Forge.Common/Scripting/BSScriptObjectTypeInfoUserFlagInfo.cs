namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::ObjectTypeInfo::UserFlagInfo</c>.</summary>
public sealed class BSScriptObjectTypeInfoUserFlagInfo : CommonLibObject
{
    internal BSScriptObjectTypeInfoUserFlagInfo(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptObjectTypeInfoUserFlagInfo? FromHandle(nint address) => address == 0 ? null : new BSScriptObjectTypeInfoUserFlagInfo(address);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::UserFlagInfo::GetUserFlag() const</c></summary>
    public OwnedValue<DetailBSFixedStringOfCharAndFalse> GetUserFlag()
    {
        var result = Bindings.BSScriptObjectTypeInfoUserFlagInfo.GetUserFlag(Handle);
        return OwnedValue<DetailBSFixedStringOfCharAndFalse>.Create(result, static address => new DetailBSFixedStringOfCharAndFalse(address));
    }
}
