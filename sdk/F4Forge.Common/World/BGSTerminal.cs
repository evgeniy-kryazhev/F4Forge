namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSTerminal</c>.</summary>
public sealed class BGSTerminal : CommonLibObject, IGameForm<BGSTerminal>
{
    internal BGSTerminal(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSTerminal? FromHandle(nint address) => address == 0 ? null : new BGSTerminal(address);

    /// <summary>Views the same native address as its primary TESFurniture base subobject.</summary>
    public TESFurniture AsTESFurniture() => ShareLifetime(new TESFurniture(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x37;

    /// <summary><c>RE::BGSTerminal::GetHackDifficultyLockLevel(RE::TESObjectREFR*)</c></summary>
    public int GetHackDifficultyLockLevel(TESObjectREFR? refr) =>
        Bindings.BGSTerminal.GetHackDifficultyLockLevel(Handle, refr?.Handle ?? 0);

    /// <summary><c>RE::BGSTerminal::IsTerminalRefInUse(RE::TESObjectREFR*)</c></summary>
    public static bool IsTerminalRefInUse(TESObjectREFR? refr) =>
        Bindings.BGSTerminal.IsTerminalRefInUse(refr?.Handle ?? 0);

    /// <summary><c>RE::BGSTerminal::Show(RE::TESObjectREFR*)</c></summary>
    public static void Show(TESObjectREFR? refr) =>
        Bindings.BGSTerminal.Show(refr?.Handle ?? 0);
}
