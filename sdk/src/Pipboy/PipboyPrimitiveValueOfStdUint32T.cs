namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyPrimitiveValue&lt;std::uint32_t&gt;</c>.</summary>
public sealed class PipboyPrimitiveValueOfStdUint32T : CommonLibObject
{
    internal PipboyPrimitiveValueOfStdUint32T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyPrimitiveValueOfStdUint32T? FromHandle(nint address) => address == 0 ? null : new PipboyPrimitiveValueOfStdUint32T(address);

    /// <summary><c>RE::PipboyPrimitiveValue&lt;std::uint32_t&gt;::CleanDirtyToGame()</c></summary>
    public void CleanDirtyToGame() =>
        Bindings.PipboyPrimitiveValueOfStdUint32T.CleanDirtyToGame(Handle);

    /// <summary><c>RE::PipboyPrimitiveValue&lt;std::uint32_t&gt;::GetType()</c></summary>
    public byte GetNativeType() =>
        Bindings.PipboyPrimitiveValueOfStdUint32T.GetType(Handle);

    /// <summary><c>RE::PipboyPrimitiveValue&lt;std::uint32_t&gt;::PipboyPrimitiveValue(unsigned int, RE::PipboyValue*)</c></summary>
    public static OwnedValue<PipboyPrimitiveValueOfStdUint32T> Create(uint @value, PipboyValue? parent)
    {
        var result = Bindings.PipboyPrimitiveValueOfStdUint32T.Create(@value, parent?.Handle ?? 0);
        return OwnedValue<PipboyPrimitiveValueOfStdUint32T>.Create(result, static address => new PipboyPrimitiveValueOfStdUint32T(address));
    }

    /// <summary><c>RE::PipboyPrimitiveValue&lt;std::uint32_t&gt;::Serialize(Json::Value *)</c></summary>
    public void Serialize(nint json) =>
        Bindings.PipboyPrimitiveValueOfStdUint32T.Serialize(Handle, json);

    /// <summary><c>RE::PipboyPrimitiveValue&lt;std::uint32_t&gt;::SerializeChanges(RE::BSBinarySerializer&amp;, bool)</c></summary>
    public void SerializeChanges(nint serializer, bool fullSerialization) =>
        Bindings.PipboyPrimitiveValueOfStdUint32T.SerializeChanges(Handle, serializer, fullSerialization);

    /// <summary><c>RE::PipboyPrimitiveValue&lt;std::uint32_t&gt;::ctor(unsigned int, RE::PipboyValue*)</c></summary>
    public void Ctor(uint @value, PipboyValue? parent) =>
        Bindings.PipboyPrimitiveValueOfStdUint32T.Ctor(Handle, @value, parent?.Handle ?? 0);

    /// <summary><c>RE::PipboyPrimitiveValue&lt;std::uint32_t&gt;::operator unsigned int() const</c></summary>
    public uint Convert() =>
        Bindings.PipboyPrimitiveValueOfStdUint32T.Convert(Handle);
}
