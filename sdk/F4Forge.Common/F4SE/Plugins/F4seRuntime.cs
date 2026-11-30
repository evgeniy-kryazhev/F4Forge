namespace F4Forge.F4SE.Plugins;

using F4Forge.Bridge;

/// <summary>Operations from <c>F4SE</c>.</summary>
public static class F4seRuntime
{
    /// <summary><c>F4SE::GetF4SEVersion()</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public static NativeValue GetF4SEVersion() =>
        Bindings.F4SE.GlobalFunctions.GetF4SEVersion();

    /// <summary><c>F4SE::GetPluginAuthor()</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public static NativeValue GetPluginAuthor() =>
        Bindings.F4SE.GlobalFunctions.GetPluginAuthor();

    /// <summary><c>F4SE::GetPluginHandle()</c></summary>
    public static uint GetPluginHandle() =>
        Bindings.F4SE.GlobalFunctions.GetPluginHandle();

    /// <summary><c>F4SE::GetPluginInfo(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public static nint GetPluginInfo(nint plugin) =>
        Bindings.F4SE.GlobalFunctions.GetPluginInfo(plugin);

    /// <summary><c>F4SE::GetPluginName()</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public static NativeValue GetPluginName() =>
        Bindings.F4SE.GlobalFunctions.GetPluginName();

    /// <summary><c>F4SE::GetPluginVersion()</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public static NativeValue GetPluginVersion() =>
        Bindings.F4SE.GlobalFunctions.GetPluginVersion();

    /// <summary><c>F4SE::GetReleaseIndex()</c></summary>
    public static uint GetReleaseIndex() =>
        Bindings.F4SE.GlobalFunctions.GetReleaseIndex();

    /// <summary><c>F4SE::GetSaveFolderName()</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public static NativeValue GetSaveFolderName() =>
        Bindings.F4SE.GlobalFunctions.GetSaveFolderName();

    /// <summary><c>F4SE::Init(const F4SE::LoadInterface *, F4SE::InitInfo)</c></summary>
    public static void Init(LoadInterface? intfc, nint info) =>
        Bindings.F4SE.GlobalFunctions.InitOverloadaaf3dc69bec9d23a(intfc?.Handle ?? 0, info);

    /// <summary><c>F4SE::Init(const F4SE::LoadInterface *, bool)</c></summary>
    public static void Init(LoadInterface? intfc, bool log) =>
        Bindings.F4SE.GlobalFunctions.InitOverload66761516e77422ee(intfc?.Handle ?? 0, log);

    /// <summary><c>F4SE::Init(const F4SE::PreLoadInterface *, F4SE::InitInfo)</c></summary>
    public static void Init(PreLoadInterface? intfc, nint info) =>
        Bindings.F4SE.GlobalFunctions.InitOverloadb4a7b402d01b4555(intfc?.Handle ?? 0, info);
}
