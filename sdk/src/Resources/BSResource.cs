namespace F4Forge.Resources;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSResource</c>.</summary>
public static class BSResource
{
    /// <summary><c>RE::BSResource::GetOrCreateStream(const char *, RE::BSTSmartPointer&lt;RE::BSResource::Stream, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, bool, RE::BSResource::Location *)</c></summary>
    public static uint GetOrCreateStream(nint fileName, nint result, bool writable, BSResourceLocation? optionalStart) =>
        Bindings.BSResource.GetOrCreateStream(fileName, result, writable, optionalStart?.Handle ?? 0);

    /// <summary><c>RE::BSResource::RegisterLocation(RE::BSResource::Location *, unsigned int)</c></summary>
    public static void RegisterLocation(BSResourceLocation? location, uint priority) =>
        Bindings.BSResource.RegisterLocation(location?.Handle ?? 0, priority);
}
