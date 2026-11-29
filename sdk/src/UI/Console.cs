namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Handles;

/// <summary>Typed view of <c>RE::Console</c>.</summary>
public sealed class Console : CommonLibObject
{
    internal Console(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static Console? FromHandle(nint address) => address == 0 ? null : new Console(address);

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::Console::ExecuteCommand(const char *)</c></summary>
    public static void ExecuteCommand(nint command) =>
        Bindings.Console.ExecuteCommand(command);

    /// <summary><c>RE::Console::GetCurrentPickIndex()</c></summary>
    public static nint GetCurrentPickIndex() =>
        Bindings.Console.GetCurrentPickIndex();

    /// <summary><c>RE::Console::GetCurrentPickREFR()</c></summary>
    public static OwnedValue<WorldReferenceHandle> GetCurrentPickREFR()
    {
        var result = Bindings.Console.GetCurrentPickREFR();
        return OwnedValue<WorldReferenceHandle>.Create(result, static address => new WorldReferenceHandle(address));
    }

    /// <summary><c>RE::Console::GetPickRef()</c></summary>
    public static WorldReferenceHandle GetPickRef()
    {
        var result = Bindings.Console.GetPickRef();
        return new WorldReferenceHandle(result);
    }

    /// <summary><c>RE::Console::GetPickRefs()</c></summary>
    public static nint GetPickRefs() =>
        Bindings.Console.GetPickRefs();

    /// <summary><c>RE::Console::SetCurrentPickREFR(RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt; *)</c></summary>
    public void SetCurrentPickREFR(WorldReferenceHandle? refr) =>
        Bindings.Console.SetCurrentPickREFR(Handle, refr?.Handle ?? 0);
}
