namespace F4Forge.F4SE.Plugins;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>F4SE::PluginVersionData</c>.</summary>
public sealed class PluginVersionData : CommonLibObject
{
    internal PluginVersionData(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static PluginVersionData? FromHandle(nint address) => address == 0 ? null : new PluginVersionData(address);

    /// <summary><c>F4SE::PluginVersionData::AuthorName(const std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public void AuthorName(nint name) =>
        Bindings.F4SE.PluginVersionData.AuthorName(Handle, name);

    /// <summary><c>F4SE::PluginVersionData::CompatibleVersions(std::initializer_list&lt;REL::VersionBase&lt;REL::VersionPackInfo&gt;&gt;)</c></summary>
    public void CompatibleVersions(nint versions) =>
        Bindings.F4SE.PluginVersionData.CompatibleVersions(Handle, versions);

    /// <summary><c>F4SE::PluginVersionData::GetAuthorName() const</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue GetAuthorName() =>
        Bindings.F4SE.PluginVersionData.GetAuthorName(Handle);

    /// <summary><c>F4SE::PluginVersionData::GetPluginName() const</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue GetPluginName() =>
        Bindings.F4SE.PluginVersionData.GetPluginName(Handle);

    /// <summary><c>F4SE::PluginVersionData::GetPluginVersion() const</c></summary>
    /// <returns>An owned native value. Dispose it after use.</returns>
    public NativeValue GetPluginVersion() =>
        Bindings.F4SE.PluginVersionData.GetPluginVersion(Handle);

    /// <summary><c>F4SE::PluginVersionData::GetSingleton()</c></summary>
    public static PluginVersionData? GetSingleton() =>
        PluginVersionData.FromHandle(Bindings.F4SE.PluginVersionData.GetSingleton());

    /// <summary><c>F4SE::PluginVersionData::HasNoStructUse(bool)</c></summary>
    public void HasNoStructUse(bool value) =>
        Bindings.F4SE.PluginVersionData.HasNoStructUse(Handle, value);

    /// <summary><c>F4SE::PluginVersionData::IsLayoutDependent(bool)</c></summary>
    public void IsLayoutDependent(bool value) =>
        Bindings.F4SE.PluginVersionData.IsLayoutDependent(Handle, value);

    /// <summary><c>F4SE::PluginVersionData::MinimumRequiredXSEVersion(const REL::VersionBase&lt;REL::VersionPackInfo&gt;)</c></summary>
    public void MinimumRequiredXSEVersion(nint version) =>
        Bindings.F4SE.PluginVersionData.MinimumRequiredXSEVersion(Handle, version);

    /// <summary><c>F4SE::PluginVersionData::PluginName(const std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public void PluginName(nint plugin) =>
        Bindings.F4SE.PluginVersionData.PluginName(Handle, plugin);

    /// <summary><c>F4SE::PluginVersionData::PluginVersion(const REL::VersionBase&lt;REL::VersionPackInfo&gt;)</c></summary>
    public void PluginVersion(nint version) =>
        Bindings.F4SE.PluginVersionData.PluginVersion(Handle, version);

    /// <summary><c>F4SE::PluginVersionData::UsesAddressLibrary(bool)</c></summary>
    public void UsesAddressLibrary(bool value) =>
        Bindings.F4SE.PluginVersionData.UsesAddressLibrary(Handle, value);

    /// <summary><c>F4SE::PluginVersionData::UsesSigScanning(bool)</c></summary>
    public void UsesSigScanning(bool value) =>
        Bindings.F4SE.PluginVersionData.UsesSigScanning(Handle, value);
}
