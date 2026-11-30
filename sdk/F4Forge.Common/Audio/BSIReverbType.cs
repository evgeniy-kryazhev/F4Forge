namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSIReverbType</c>.</summary>
public sealed class BSIReverbType : CommonLibObject
{
    internal BSIReverbType(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSIReverbType? FromHandle(nint address) => address == 0 ? null : new BSIReverbType(address);

    /// <summary><c>RE::BSIReverbType::DoGetDecayHFRatio() const</c></summary>
    public float DoGetDecayHFRatio() =>
        Bindings.BSIReverbType.DoGetDecayHFRatio(Handle);

    /// <summary><c>RE::BSIReverbType::DoGetDecayTime() const</c></summary>
    public float DoGetDecayTime() =>
        Bindings.BSIReverbType.DoGetDecayTime(Handle);

    /// <summary><c>RE::BSIReverbType::DoGetDensity() const</c></summary>
    public float DoGetDensity() =>
        Bindings.BSIReverbType.DoGetDensity(Handle);

    /// <summary><c>RE::BSIReverbType::DoGetDiffusion() const</c></summary>
    public float DoGetDiffusion() =>
        Bindings.BSIReverbType.DoGetDiffusion(Handle);

    /// <summary><c>RE::BSIReverbType::DoGetHFReference() const</c></summary>
    public float DoGetHFReference() =>
        Bindings.BSIReverbType.DoGetHFReference(Handle);

    /// <summary><c>RE::BSIReverbType::DoGetReflectionDelay() const</c></summary>
    public float DoGetReflectionDelay() =>
        Bindings.BSIReverbType.DoGetReflectionDelay(Handle);

    /// <summary><c>RE::BSIReverbType::DoGetReflectionLevel() const</c></summary>
    public int DoGetReflectionLevel() =>
        Bindings.BSIReverbType.DoGetReflectionLevel(Handle);

    /// <summary><c>RE::BSIReverbType::DoGetReverbDelay() const</c></summary>
    public float DoGetReverbDelay() =>
        Bindings.BSIReverbType.DoGetReverbDelay(Handle);

    /// <summary><c>RE::BSIReverbType::DoGetReverbLevel() const</c></summary>
    public int DoGetReverbLevel() =>
        Bindings.BSIReverbType.DoGetReverbLevel(Handle);

    /// <summary><c>RE::BSIReverbType::DoGetRoomHFLevel() const</c></summary>
    public int DoGetRoomHFLevel() =>
        Bindings.BSIReverbType.DoGetRoomHFLevel(Handle);

    /// <summary><c>RE::BSIReverbType::DoGetRoomLevel() const</c></summary>
    public int DoGetRoomLevel() =>
        Bindings.BSIReverbType.DoGetRoomLevel(Handle);
}
