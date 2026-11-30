namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSTalkingActivator</c>.</summary>
public sealed class BGSTalkingActivator : CommonLibObject, IGameForm<BGSTalkingActivator>
{
    internal BGSTalkingActivator(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSTalkingActivator? FromHandle(nint address) => address == 0 ? null : new BGSTalkingActivator(address);

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x1C;

    /// <summary><c>RE::BGSTalkingActivator::GetReflectedByAutoWater()</c></summary>
    public bool GetReflectedByAutoWater() =>
        Bindings.BGSTalkingActivator.GetReflectedByAutoWater(Handle);
}
