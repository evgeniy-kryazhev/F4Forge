namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyCommand</c>.</summary>
public sealed class PipboyCommand : CommonLibObject
{
    internal PipboyCommand(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyCommand? FromHandle(nint address) => address == 0 ? null : new PipboyCommand(address);

    /// <summary><c>RE::PipboyCommand::DoExecute()</c></summary>
    public PipboyCommandResult? DoExecute()
    {
        var result = Bindings.PipboyCommand.DoExecute(Handle);
        return ShareLifetime(PipboyCommandResult.FromHandle(result));
    }

    /// <summary><c>RE::PipboyCommand::DoValidate()</c></summary>
    public PipboyCommandResult? DoValidate()
    {
        var result = Bindings.PipboyCommand.DoValidate(Handle);
        return ShareLifetime(PipboyCommandResult.FromHandle(result));
    }

    /// <summary><c>RE::PipboyCommand::Init(Json::Value *)</c></summary>
    public void Init(nint json) =>
        Bindings.PipboyCommand.Init(Handle, json);
}
