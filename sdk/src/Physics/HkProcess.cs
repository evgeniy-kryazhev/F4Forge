namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkProcess</c>.</summary>
public sealed class HkProcess : CommonLibObject
{
    internal HkProcess(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkProcess? FromHandle(nint address) => address == 0 ? null : new HkProcess(address);

    /// <summary><c>RE::hkProcess::ConsumeCommand(unsigned char)</c></summary>
    public void ConsumeCommand(byte command) =>
        Bindings.HkProcess.ConsumeCommand(Handle, command);

    /// <summary><c>RE::hkProcess::GetConsumableCommands(unsigned char **, int *)</c></summary>
    public void GetConsumableCommands(nint commands, nint numCommands) =>
        Bindings.HkProcess.GetConsumableCommands(Handle, commands, numCommands);

    /// <summary><c>RE::hkProcess::GetType()</c></summary>
    public long GetNativeType() =>
        Bindings.HkProcess.GetType(Handle);

    /// <summary><c>RE::hkProcess::Init()</c></summary>
    public void Init() =>
        Bindings.HkProcess.Init(Handle);

    /// <summary><c>RE::hkProcess::IsOk()</c></summary>
    public bool IsOk() =>
        Bindings.HkProcess.IsOk(Handle);

    /// <summary><c>RE::hkProcess::Step(float)</c></summary>
    public void Step(float frameTimeInMs) =>
        Bindings.HkProcess.Step(Handle, frameTimeInMs);

    /// <summary><c>RE::hkProcess::Unk01()</c></summary>
    public void Unk01() =>
        Bindings.HkProcess.Unk01(Handle);
}
