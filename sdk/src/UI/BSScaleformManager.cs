namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScaleformManager</c>.</summary>
public sealed class BSScaleformManager : CommonLibObject
{
    internal BSScaleformManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScaleformManager? FromHandle(nint address) => address == 0 ? null : new BSScaleformManager(address);

    /// <summary><c>RE::BSScaleformManager::GetSingleton()</c></summary>
    public static BSScaleformManager? GetSingleton()
    {
        var result = Bindings.BSScaleformManager.GetSingleton();
        return BSScaleformManager.FromHandle(result);
    }

    /// <summary><c>RE::BSScaleformManager::GetTranslator() const</c></summary>
    public BSScaleformTranslator? GetTranslator()
    {
        var result = Bindings.BSScaleformManager.GetTranslator(Handle);
        return ShareLifetime(BSScaleformTranslator.FromHandle(result));
    }

    /// <summary><c>RE::BSScaleformManager::IsNameValid(const char *)</c></summary>
    public bool IsNameValid(nint name) =>
        Bindings.BSScaleformManager.IsNameValid(Handle, name);

    /// <summary><c>RE::BSScaleformManager::LoadMovie(RE::IMenu&amp;, Scaleform::Ptr&lt;Scaleform::GFx::Movie&gt; &amp;, const char *, const char *, Scaleform::GFx::Movie::ScaleModeType, float)</c></summary>
    public bool LoadMovie(IMenu menu, nint movie, nint menuName, nint menuObjPath, int scaleMode, float backgroundAlpha)
    {
        ArgumentNullException.ThrowIfNull(menu);

        return Bindings.BSScaleformManager.LoadMovie(Handle, menu.Handle, movie, menuName, menuObjPath, scaleMode, backgroundAlpha);
    }

    /// <summary><c>RE::BSScaleformManager::LoadMovieEx(RE::IMenu&amp;, std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;, std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;, Scaleform::GFx::Movie::ScaleModeType, float)</c></summary>
    public bool LoadMovieEx(IMenu menu, nint filePath, nint menuObjPath, int scaleMode, float backgroundAlpha)
    {
        ArgumentNullException.ThrowIfNull(menu);

        return Bindings.BSScaleformManager.LoadMovieEx(Handle, menu.Handle, filePath, menuObjPath, scaleMode, backgroundAlpha);
    }
}
