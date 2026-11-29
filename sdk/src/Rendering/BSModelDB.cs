namespace F4Forge.Rendering;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSModelDB</c>.</summary>
public static class BSModelDB
{
    /// <summary><c>RE::BSModelDB::Demand(const char *, RE::NiPointer&lt;RE::NiNode&gt; *, const RE::BSModelDB::DBTraits::ArgsType &amp;)</c></summary>
    public static uint DemandOverloadb446acd309e7133c(nint name, nint result, nint args) =>
        Bindings.BSModelDB.DemandOverloadb446acd309e7133c(name, result, args);

    /// <summary><c>RE::BSModelDB::Demand(const char *, void *&amp;, const RE::BSModelDB::DBTraits::ArgsType &amp;)</c></summary>
    public static uint DemandOverload558d4366fe2c712f(nint name, nint result, nint args) =>
        Bindings.BSModelDB.DemandOverload558d4366fe2c712f(name, result, args);
}
