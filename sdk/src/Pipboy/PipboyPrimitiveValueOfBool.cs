namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyPrimitiveValue&lt;bool&gt;</c>.</summary>
public sealed class PipboyPrimitiveValueOfBool : CommonLibObject
{
    internal PipboyPrimitiveValueOfBool(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyPrimitiveValueOfBool? FromHandle(nint address) => address == 0 ? null : new PipboyPrimitiveValueOfBool(address);

    /// <summary><c>RE::PipboyPrimitiveValue&lt;bool&gt;::CleanDirtyToGame()</c></summary>
    public void CleanDirtyToGame() =>
        Bindings.PipboyPrimitiveValueOfBool.CleanDirtyToGame(Handle);

    /// <summary><c>RE::PipboyPrimitiveValue&lt;bool&gt;::GetType()</c></summary>
    public byte GetNativeType() =>
        Bindings.PipboyPrimitiveValueOfBool.GetType(Handle);

    /// <summary><c>RE::PipboyPrimitiveValue&lt;bool&gt;::PipboyPrimitiveValue(bool, RE::PipboyValue*)</c></summary>
    public static OwnedValue<PipboyPrimitiveValueOfBool> Create(bool @value, PipboyValue? parent)
    {
        var result = Bindings.PipboyPrimitiveValueOfBool.Create(@value, parent?.Handle ?? 0);
        return OwnedValue<PipboyPrimitiveValueOfBool>.Create(result, static address => new PipboyPrimitiveValueOfBool(address));
    }

    /// <summary><c>RE::PipboyPrimitiveValue&lt;bool&gt;::Serialize(Json::Value *)</c></summary>
    public void Serialize(nint json) =>
        Bindings.PipboyPrimitiveValueOfBool.Serialize(Handle, json);

    /// <summary><c>RE::PipboyPrimitiveValue&lt;bool&gt;::SerializeChanges(RE::BSBinarySerializer&amp;, bool)</c></summary>
    public void SerializeChanges(nint serializer, bool fullSerialization) =>
        Bindings.PipboyPrimitiveValueOfBool.SerializeChanges(Handle, serializer, fullSerialization);

    /// <summary><c>RE::PipboyPrimitiveValue&lt;bool&gt;::ctor(bool, RE::PipboyValue*)</c></summary>
    public void Ctor(bool @value, PipboyValue? parent) =>
        Bindings.PipboyPrimitiveValueOfBool.Ctor(Handle, @value, parent?.Handle ?? 0);

    /// <summary><c>RE::PipboyPrimitiveValue&lt;bool&gt;::operator bool() const</c></summary>
    public bool Convert() =>
        Bindings.PipboyPrimitiveValueOfBool.Convert(Handle);
}
