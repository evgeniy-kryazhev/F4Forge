namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::ByteCode::PackedInstructionStream</c>.</summary>
public sealed class BSScriptByteCodePackedInstructionStream : CommonLibObject
{
    internal BSScriptByteCodePackedInstructionStream(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptByteCodePackedInstructionStream? FromHandle(nint address) => address == 0 ? null : new BSScriptByteCodePackedInstructionStream(address);

    /// <summary><c>RE::BSScript::ByteCode::PackedInstructionStream::PackedInstructionStream()</c></summary>
    public static OwnedValue<BSScriptByteCodePackedInstructionStream> Create()
    {
        var result = Bindings.BSScriptByteCodePackedInstructionStream.CreateOverload29baafc16f4117d4();
        return OwnedValue<BSScriptByteCodePackedInstructionStream>.Create(result, static address => new BSScriptByteCodePackedInstructionStream(address));
    }

    /// <summary><c>RE::BSScript::ByteCode::PackedInstructionStream::PackedInstructionStream(void *, unsigned int, unsigned short, signed char, signed char)</c></summary>
    public static OwnedValue<BSScriptByteCodePackedInstructionStream> Create(
        nint instructions,
        uint numInstrBits,
        ushort jumpTargetBitCount,
        sbyte localVariableBitCount,
        sbyte memberVariableBitCount)
    {
        var result = Bindings.BSScriptByteCodePackedInstructionStream.CreateOverload1025ba934a46c05b(
            instructions,
            numInstrBits,
            jumpTargetBitCount,
            localVariableBitCount,
            memberVariableBitCount);
        return OwnedValue<BSScriptByteCodePackedInstructionStream>.Create(result, static address => new BSScriptByteCodePackedInstructionStream(address));
    }
}
