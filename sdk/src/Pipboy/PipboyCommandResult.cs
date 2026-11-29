namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyCommandResult</c>.</summary>
public sealed class PipboyCommandResult : CommonLibObject
{
    internal PipboyCommandResult(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyCommandResult? FromHandle(nint address) => address == 0 ? null : new PipboyCommandResult(address);

    /// <summary><c>RE::PipboyCommandResult::Serialize(Json::Value *)</c></summary>
    public void Serialize(nint json) =>
        Bindings.PipboyCommandResult.Serialize(Handle, json);
}
