namespace F4Forge.Forms;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::DEFAULT_OBJECT_DATA</c>.</summary>
public static class DEFAULTOBJECTDATA
{
    /// <summary><c>RE::DEFAULT_OBJECT_DATA::GetDefaultObjectData()</c></summary>
    public static NativeValue GetDefaultObjectData() =>
        Bindings.DEFAULTOBJECTDATA.GetDefaultObjectData();
}
