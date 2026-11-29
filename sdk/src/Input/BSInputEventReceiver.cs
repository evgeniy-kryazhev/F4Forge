namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSInputEventReceiver</c>.</summary>
public sealed class BSInputEventReceiver : CommonLibObject
{
    internal BSInputEventReceiver(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSInputEventReceiver? FromHandle(nint address) => address == 0 ? null : new BSInputEventReceiver(address);

    /// <summary><c>RE::BSInputEventReceiver::PerformInputProcessing(const RE::InputEvent*)</c></summary>
    public void PerformInputProcessing(InputEvent? queueHead) =>
        Bindings.BSInputEventReceiver.PerformInputProcessing(Handle, queueHead?.Handle ?? 0);
}
