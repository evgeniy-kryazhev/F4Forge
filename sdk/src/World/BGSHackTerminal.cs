namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSHackTerminal</c>.</summary>
public sealed class BGSHackTerminal : CommonLibObject
{
    internal BGSHackTerminal(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSHackTerminal? FromHandle(nint address) => address == 0 ? null : new BGSHackTerminal(address);

    /// <summary><c>RE::BGSHackTerminal::BGSHackTerminal(RE::TESObjectREFR*, unsigned int)</c></summary>
    public static OwnedValue<BGSHackTerminal> Create(TESObjectREFR? terminal, uint success)
    {
        var result = Bindings.BGSHackTerminal.Create(terminal?.Handle ?? 0, success);
        return OwnedValue<BGSHackTerminal>.Create(result, static address => new BGSHackTerminal(address));
    }

    /// <summary><c>RE::BGSHackTerminal::EVENT_INDEX()</c></summary>
    public static uint EVENTINDEX() =>
        Bindings.BGSHackTerminal.EVENTINDEX();
}
