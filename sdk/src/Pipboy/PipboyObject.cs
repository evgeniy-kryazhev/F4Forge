namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::PipboyObject</c>.</summary>
public sealed class PipboyObject : CommonLibObject
{
    internal PipboyObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyObject? FromHandle(nint address) => address == 0 ? null : new PipboyObject(address);

    /// <summary><c>RE::PipboyObject::AddMember(const RE::detail::BSFixedString&lt;char, false&gt; *, RE::PipboyValue*)</c></summary>
    public void AddMember(DetailBSFixedStringOfCharAndFalse? name, PipboyValue? member) =>
        Bindings.PipboyObject.AddMember(Handle, name?.Handle ?? 0, member?.Handle ?? 0);

    /// <summary><c>RE::PipboyObject::CleanDirtyToGame()</c></summary>
    public void CleanDirtyToGame() =>
        Bindings.PipboyObject.CleanDirtyToGame(Handle);

    /// <summary><c>RE::PipboyObject::GetType()</c></summary>
    public byte GetNativeType() =>
        Bindings.PipboyObject.GetType(Handle);

    /// <summary><c>RE::PipboyObject::Serialize(Json::Value *)</c></summary>
    public void Serialize(nint json) =>
        Bindings.PipboyObject.Serialize(Handle, json);

    /// <summary><c>RE::PipboyObject::SerializeChanges(RE::BSBinarySerializer&amp;, bool)</c></summary>
    public void SerializeChanges(nint serializer, bool fullSerialize) =>
        Bindings.PipboyObject.SerializeChanges(Handle, serializer, fullSerialize);
}
