namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::MenuCursor</c>.</summary>
public sealed class MenuCursor : CommonLibObject
{
    internal MenuCursor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static MenuCursor? FromHandle(nint address) => address == 0 ? null : new MenuCursor(address);

    /// <summary><c>RE::MenuCursor::CenterCursor()</c></summary>
    public void CenterCursor() =>
        Bindings.MenuCursor.CenterCursor(Handle);

    /// <summary><c>RE::MenuCursor::ClearConstraints()</c></summary>
    public void ClearConstraints() =>
        Bindings.MenuCursor.ClearConstraints(Handle);

    /// <summary><c>RE::MenuCursor::ConstrainForPipboy()</c></summary>
    public void ConstrainForPipboy() =>
        Bindings.MenuCursor.ConstrainForPipboy(Handle);

    /// <summary><c>RE::MenuCursor::ConstrainForPipboyPA()</c></summary>
    public void ConstrainForPipboyPA() =>
        Bindings.MenuCursor.ConstrainForPipboyPA(Handle);

    /// <summary><c>RE::MenuCursor::GetSingleton()</c></summary>
    public static MenuCursor? GetSingleton()
    {
        var result = Bindings.MenuCursor.GetSingleton();
        return MenuCursor.FromHandle(result);
    }

    /// <summary><c>RE::MenuCursor::RegisterCursor()</c></summary>
    public void RegisterCursor() =>
        Bindings.MenuCursor.RegisterCursor(Handle);

    /// <summary><c>RE::MenuCursor::SetCursorConstraintsRaw(unsigned int, unsigned int, unsigned int, unsigned int)</c></summary>
    public void SetCursorConstraintsRaw(uint tlx, uint tly, uint width, uint height) =>
        Bindings.MenuCursor.SetCursorConstraintsRaw(Handle, tlx, tly, width, height);

    /// <summary><c>RE::MenuCursor::UnregisterCursor()</c></summary>
    public void UnregisterCursor() =>
        Bindings.MenuCursor.UnregisterCursor(Handle);
}
