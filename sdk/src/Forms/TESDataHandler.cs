namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Handles;
using F4Forge.World;

/// <summary>Typed view of <c>RE::TESDataHandler</c>.</summary>
public sealed class TESDataHandler : CommonLibObject
{
    internal TESDataHandler(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESDataHandler? FromHandle(nint address) => address == 0 ? null : new TESDataHandler(address);

    /// <summary><c>RE::TESDataHandler::AddFormToDataHandler(RE::TESForm*)</c></summary>
    public bool AddFormToDataHandler(TESForm? form) =>
        Bindings.TESDataHandler.AddFormToDataHandler(Handle, form?.Handle ?? 0);

    /// <summary><c>RE::TESDataHandler::CheckModsLoaded(bool)</c></summary>
    public bool CheckModsLoaded(bool everModded) =>
        Bindings.TESDataHandler.CheckModsLoaded(Handle, everModded);

    /// <summary><c>RE::TESDataHandler::CreateReferenceAtLocation(RE::NEW_REFR_DATA&amp;)</c></summary>
    public OwnedValue<WorldReferenceHandle> CreateReferenceAtLocation(NEWREFRDATA data)
    {
        ArgumentNullException.ThrowIfNull(data);

        var result = Bindings.TESDataHandler.CreateReferenceAtLocation(Handle, data.Handle);
        return OwnedValue<WorldReferenceHandle>.Create(result, static address => new WorldReferenceHandle(address));
    }

    /// <summary><c>RE::TESDataHandler::GetLoadedLightModIndex(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public NativeValue GetLoadedLightModIndex(nint modName) =>
        Bindings.TESDataHandler.GetLoadedLightModIndex(Handle, modName);

    /// <summary><c>RE::TESDataHandler::GetLoadedModIndex(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public NativeValue GetLoadedModIndex(nint modName) =>
        Bindings.TESDataHandler.GetLoadedModIndex(Handle, modName);

    /// <summary><c>RE::TESDataHandler::GetModIndex(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public NativeValue GetModIndex(nint modName) =>
        Bindings.TESDataHandler.GetModIndex(Handle, modName);

    /// <summary><c>RE::TESDataHandler::GetSingleton()</c></summary>
    public static TESDataHandler? GetSingleton()
    {
        var result = Bindings.TESDataHandler.GetSingleton();
        return TESDataHandler.FromHandle(result);
    }

    /// <summary><c>RE::TESDataHandler::IsFormIDInuse(unsigned int)</c></summary>
    public bool IsFormIDInuse(uint formID) =>
        Bindings.TESDataHandler.IsFormIDInuse(Handle, formID);

    /// <summary><c>RE::TESDataHandler::LookupForm(unsigned int, std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public TESForm? LookupForm(uint rawFormID, nint modName)
    {
        var result = Bindings.TESDataHandler.LookupForm(Handle, rawFormID, modName);
        return ShareLifetime(TESForm.FromHandle(result));
    }

    /// <summary><c>RE::TESDataHandler::LookupFormID(unsigned int, std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public uint LookupFormID(uint rawFormID, nint modName) =>
        Bindings.TESDataHandler.LookupFormID(Handle, rawFormID, modName);

    /// <summary><c>RE::TESDataHandler::LookupLoadedLightModByIndex(unsigned short)</c></summary>
    public TESFile? LookupLoadedLightModByIndex(ushort index)
    {
        var result = Bindings.TESDataHandler.LookupLoadedLightModByIndex(Handle, index);
        return ShareLifetime(TESFile.FromHandle(result));
    }

    /// <summary><c>RE::TESDataHandler::LookupLoadedLightModByName(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public TESFile? LookupLoadedLightModByName(nint modName)
    {
        var result = Bindings.TESDataHandler.LookupLoadedLightModByName(Handle, modName);
        return ShareLifetime(TESFile.FromHandle(result));
    }

    /// <summary><c>RE::TESDataHandler::LookupLoadedModByIndex(unsigned char)</c></summary>
    public TESFile? LookupLoadedModByIndex(byte index)
    {
        var result = Bindings.TESDataHandler.LookupLoadedModByIndex(Handle, index);
        return ShareLifetime(TESFile.FromHandle(result));
    }

    /// <summary><c>RE::TESDataHandler::LookupLoadedModByName(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public TESFile? LookupLoadedModByName(nint modName)
    {
        var result = Bindings.TESDataHandler.LookupLoadedModByName(Handle, modName);
        return ShareLifetime(TESFile.FromHandle(result));
    }

    /// <summary><c>RE::TESDataHandler::LookupModByName(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public TESFile? LookupModByName(nint modName)
    {
        var result = Bindings.TESDataHandler.LookupModByName(Handle, modName);
        return ShareLifetime(TESFile.FromHandle(result));
    }

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveBGSHotloadCompletedEvent() =>
        Events.BGSHotloadCompletedEvent.ObserveTESDataHandler(Handle);
}
