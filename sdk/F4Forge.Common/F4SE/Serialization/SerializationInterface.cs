namespace F4Forge.F4SE.Serialization;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>F4SE::SerializationInterface</c>.</summary>
public sealed class SerializationInterface : CommonLibObject
{
    internal SerializationInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static SerializationInterface? FromHandle(nint address) => address == 0 ? null : new SerializationInterface(address);

    /// <summary><c>F4SE::GetSerializationInterface()</c></summary>
    public static SerializationInterface? GetInterface() =>
        SerializationInterface.FromHandle(Bindings.F4SE.GlobalFunctions.GetSerializationInterface());

    /// <summary><c>F4SE::SerializationInterface::GetNextRecordInfo(unsigned int &amp;, unsigned int &amp;, unsigned int &amp;) const</c></summary>
    public unsafe bool GetNextRecordInfo(out uint type, out uint version, out uint length)
    {
        uint recordType = 0;
        uint recordVersion = 0;
        uint recordLength = 0;
        var found = Bindings.F4SE.SerializationInterface.GetNextRecordInfo(
            Handle, (nint)(&recordType), (nint)(&recordVersion), (nint)(&recordLength));
        type = recordType;
        version = recordVersion;
        length = recordLength;
        return found;
    }

    /// <summary><c>F4SE::SerializationInterface::OpenRecord(unsigned int, unsigned int) const</c></summary>
    public bool OpenRecord(uint type, uint version) =>
        Bindings.F4SE.SerializationInterface.OpenRecord(Handle, type, version);

    /// <summary><c>F4SE::SerializationInterface::ReadRecordData(void *, unsigned int) const</c></summary>
    public unsafe uint ReadRecordData(Span<byte> destination)
    {
        fixed (byte* buffer = destination)
        {
            return Bindings.F4SE.SerializationInterface.ReadRecordData(Handle, (nint)buffer, (uint)destination.Length);
        }
    }

    /// <summary><c>F4SE::SerializationInterface::ResolveFormID(unsigned int) const</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue ResolveFormID(uint formID) =>
        Bindings.F4SE.SerializationInterface.ResolveFormID(Handle, formID);

    /// <summary><c>F4SE::SerializationInterface::ResolveHandle(unsigned long long) const</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue ResolveHandle(ulong handle) =>
        Bindings.F4SE.SerializationInterface.ResolveHandle(Handle, handle);

    /// <summary><c>F4SE::SerializationInterface::SetFormDeleteCallback(void (*)(unsigned long long)) const</c></summary>
    /// <remarks>Subscribe to the generated callback channel with Bridge.On&lt;Bridge.NativeCallback&gt; before enabling it.</remarks>
    public void SetFormDeleteCallback(bool enableCallback) =>
        Bindings.F4SE.SerializationInterface.SetFormDeleteCallback(Handle, enableCallback);

    /// <summary><c>F4SE::SerializationInterface::SetLoadCallback(void (*)(const F4SE::SerializationInterface *)) const</c></summary>
    /// <remarks>Subscribe to the generated callback channel with Bridge.On&lt;Bridge.NativeCallback&gt; before enabling it.</remarks>
    public void SetLoadCallback(bool enableCallback) =>
        Bindings.F4SE.SerializationInterface.SetLoadCallback(Handle, enableCallback);

    /// <summary><c>F4SE::SerializationInterface::SetRevertCallback(void (*)(const F4SE::SerializationInterface *)) const</c></summary>
    /// <remarks>Subscribe to the generated callback channel with Bridge.On&lt;Bridge.NativeCallback&gt; before enabling it.</remarks>
    public void SetRevertCallback(bool enableCallback) =>
        Bindings.F4SE.SerializationInterface.SetRevertCallback(Handle, enableCallback);

    /// <summary><c>F4SE::SerializationInterface::SetSaveCallback(void (*)(const F4SE::SerializationInterface *)) const</c></summary>
    /// <remarks>Subscribe to the generated callback channel with Bridge.On&lt;Bridge.NativeCallback&gt; before enabling it.</remarks>
    public void SetSaveCallback(bool enableCallback) =>
        Bindings.F4SE.SerializationInterface.SetSaveCallback(Handle, enableCallback);

    /// <summary><c>F4SE::SerializationInterface::SetUniqueID(unsigned int) const</c></summary>
    public void SetUniqueID(uint uid) =>
        Bindings.F4SE.SerializationInterface.SetUniqueID(Handle, uid);

    /// <summary><c>F4SE::SerializationInterface::Version() const</c></summary>
    public uint Version() =>
        Bindings.F4SE.SerializationInterface.Version(Handle);

    /// <summary><c>F4SE::SerializationInterface::WriteRecord(unsigned int, unsigned int, const void *, unsigned int) const</c></summary>
    public unsafe bool WriteRecord(uint type, uint version, ReadOnlySpan<byte> data)
    {
        fixed (byte* buffer = data)
        {
            return Bindings.F4SE.SerializationInterface.WriteRecord(Handle, type, version, (nint)buffer, (uint)data.Length);
        }
    }

    /// <summary><c>F4SE::SerializationInterface::WriteRecordData(const void *, unsigned int) const</c></summary>
    public unsafe bool WriteRecordData(ReadOnlySpan<byte> data)
    {
        fixed (byte* buffer = data)
        {
            return Bindings.F4SE.SerializationInterface.WriteRecordData(Handle, (nint)buffer, (uint)data.Length);
        }
    }
}
