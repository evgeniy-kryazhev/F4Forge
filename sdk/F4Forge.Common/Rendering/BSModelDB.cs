namespace F4Forge.Rendering;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSModelDB</c>.</summary>
public static class BSModelDB
{
    /// <summary><c>RE::BSModelDB::Demand(const char *, RE::NiPointer&lt;RE::NiNode&gt; *, const RE::BSModelDB::DBTraits::ArgsType &amp;)</c></summary>
    public static uint DemandOverloadb446acd309e7133c(nint name, nint result, nint args) =>
        Bindings.BSModelDB.DemandOverload6a16e7c39d9ec89c(name, result, args);

    /// <summary><c>RE::BSModelDB::Demand(const char *, void *&amp;, const RE::BSModelDB::DBTraits::ArgsType &amp;)</c></summary>
    public static uint DemandOverload558d4366fe2c712f(nint name, nint result, nint args) =>
        Bindings.BSModelDB.DemandOverload7e938f0d6bfae60b(name, result, args);
}
