namespace F4Forge.F4SE.Plugins;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>F4SE::QueryInterface</c>.</summary>
public sealed class QueryInterface : CommonLibObject
{
    internal QueryInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static QueryInterface? FromHandle(nint address) => address == 0 ? null : new QueryInterface(address);

    /// <summary><c>F4SE::QueryInterface::EditorVersion() const</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue EditorVersion() =>
        Bindings.F4SE.QueryInterface.EditorVersion(Handle);

    /// <summary><c>F4SE::QueryInterface::F4SEVersion() const</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue F4SEVersion() =>
        Bindings.F4SE.QueryInterface.F4SEVersion(Handle);

    /// <summary><c>F4SE::QueryInterface::GetPluginHandle() const</c></summary>
    public uint GetPluginHandle() =>
        Bindings.F4SE.QueryInterface.GetPluginHandle(Handle);

    /// <summary><c>F4SE::QueryInterface::GetReleaseIndex() const</c></summary>
    public uint GetReleaseIndex() =>
        Bindings.F4SE.QueryInterface.GetReleaseIndex(Handle);

    /// <summary><c>F4SE::QueryInterface::GetSaveFolderName() const</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue GetSaveFolderName() =>
        Bindings.F4SE.QueryInterface.GetSaveFolderName(Handle);

    /// <summary><c>F4SE::QueryInterface::IsEditor() const</c></summary>
    public bool IsEditor() =>
        Bindings.F4SE.QueryInterface.IsEditor(Handle);

    /// <summary><c>F4SE::QueryInterface::RuntimeVersion() const</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue RuntimeVersion() =>
        Bindings.F4SE.QueryInterface.RuntimeVersion(Handle);
}
