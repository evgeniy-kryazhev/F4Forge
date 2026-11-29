namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::ControlMap</c>.</summary>
public sealed class ControlMap : CommonLibObject
{
    internal ControlMap(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ControlMap? FromHandle(nint address) => address == 0 ? null : new ControlMap(address);

    /// <summary><c>RE::ControlMap::GetMappedKey(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;, RE::INPUT_DEVICE, RE::UserEvents::INPUT_CONTEXT_ID) const</c></summary>
    public uint GetMappedKey(nint eventID, int device, int context) =>
        Bindings.ControlMap.GetMappedKey(Handle, eventID, device, context);

    /// <summary><c>RE::ControlMap::GetSingleton()</c></summary>
    public static ControlMap? GetSingleton()
    {
        var result = Bindings.ControlMap.GetSingleton();
        return ControlMap.FromHandle(result);
    }

    /// <summary><c>RE::ControlMap::PopInputContext(RE::UserEvents::INPUT_CONTEXT_ID)</c></summary>
    public bool PopInputContext(int context) =>
        Bindings.ControlMap.PopInputContext(Handle, context);

    /// <summary><c>RE::ControlMap::PushInputContext(RE::UserEvents::INPUT_CONTEXT_ID)</c></summary>
    public void PushInputContext(int context) =>
        Bindings.ControlMap.PushInputContext(Handle, context);

    /// <summary><c>RE::ControlMap::RemapButton(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::INPUT_DEVICE, int)</c></summary>
    public bool RemapButton(DetailBSFixedStringOfCharAndFalse id, int device, int buttonID)
    {
        ArgumentNullException.ThrowIfNull(id);

        return Bindings.ControlMap.RemapButton(Handle, id.Handle, device, buttonID);
    }

    /// <summary><c>RE::ControlMap::SaveRemappings()</c></summary>
    public void SaveRemappings() =>
        Bindings.ControlMap.SaveRemappings(Handle);

    /// <summary><c>RE::ControlMap::SetIgnoreKeyboardMouse(bool)</c></summary>
    public void SetIgnoreKeyboardMouse(bool @value) =>
        Bindings.ControlMap.SetIgnoreKeyboardMouse(Handle, @value);

    /// <summary><c>RE::ControlMap::SetTextEntryMode(bool)</c></summary>
    public void SetTextEntryMode(bool enable) =>
        Bindings.ControlMap.SetTextEntryMode(Handle, enable);
}
