using System.Runtime.InteropServices;

namespace F4Forge.Bridge;

/// <summary>A tagged scalar or borrowed native address passed to a bridge operation.</summary>
[StructLayout(LayoutKind.Sequential)]
public readonly struct BridgeArgument
{
    private readonly Bridge.F4SEValue _value;

    private BridgeArgument(Bridge.F4SEValue value) => _value = value;

    /// <summary>Pass a signed 32-bit integer.</summary>
    public static implicit operator BridgeArgument(int value) =>
        new(new Bridge.F4SEValue { Type = Bridge.ValueType.Int32, Integer = value });

    /// <summary>Pass an unsigned 32-bit integer.</summary>
    public static implicit operator BridgeArgument(uint value) =>
        new(new Bridge.F4SEValue { Type = Bridge.ValueType.UInt32, UnsignedInteger = value });

    /// <summary>Pass a single-precision floating point value.</summary>
    public static implicit operator BridgeArgument(float value) =>
        new(new Bridge.F4SEValue { Type = Bridge.ValueType.Float, Number = value });

    /// <summary>Pass a Int8 value.</summary>
    public static implicit operator BridgeArgument(sbyte value) =>
        new(new Bridge.F4SEValue { Type = Bridge.ValueType.Int8, Payload = unchecked((ulong)value) });

    /// <summary>Pass a UInt8 value.</summary>
    public static implicit operator BridgeArgument(byte value) =>
        new(new Bridge.F4SEValue { Type = Bridge.ValueType.UInt8, Payload = unchecked((ulong)value) });

    /// <summary>Pass a Int16 value.</summary>
    public static implicit operator BridgeArgument(short value) =>
        new(new Bridge.F4SEValue { Type = Bridge.ValueType.Int16, Payload = unchecked((ulong)value) });

    /// <summary>Pass a UInt16 value.</summary>
    public static implicit operator BridgeArgument(ushort value) =>
        new(new Bridge.F4SEValue { Type = Bridge.ValueType.UInt16, Payload = unchecked((ulong)value) });

    /// <summary>Pass a Int64 value.</summary>
    public static implicit operator BridgeArgument(long value) =>
        new(new Bridge.F4SEValue { Type = Bridge.ValueType.Int64, Payload = unchecked((ulong)value) });

    /// <summary>Pass a UInt64 value.</summary>
    public static implicit operator BridgeArgument(ulong value) =>
        new(new Bridge.F4SEValue { Type = Bridge.ValueType.UInt64, Payload = unchecked((ulong)value) });

    /// <summary>Pass a Double value.</summary>
    public static implicit operator BridgeArgument(double value) =>
        new(new Bridge.F4SEValue { Type = Bridge.ValueType.Double, Payload = BitConverter.DoubleToUInt64Bits(value) });

    /// <summary>Pass a Boolean value.</summary>
    public static implicit operator BridgeArgument(bool value) =>
        new(new Bridge.F4SEValue { Type = Bridge.ValueType.Bool, Boolean = value ? (byte)1 : (byte)0 });

    /// <summary>Pass the address of an object of the exact native type required by the binding.</summary>
    public static implicit operator BridgeArgument(nint value) =>
        new(new Bridge.F4SEValue { Type = Bridge.ValueType.Pointer, Pointer = value });
}
