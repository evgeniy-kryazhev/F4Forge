namespace F4Forge.Runtime;

using F4Forge.Bridge;
using F4Forge.Rendering;

/// <summary>Operations on <c>RE::BSVisit</c>.</summary>
public static class BSVisit
{
    /// <summary><c>RE::BSVisit::TraverseScenegraphCollision(const RE::NiAVObject*, std::function&lt;RE::BSVisitControl (RE::bhkNPCollisionObject *)&gt;)</c></summary>
    public static int TraverseScenegraphCollision(NiAVObject? @object, nint func) =>
        Bindings.BSVisit.TraverseScenegraphCollision(@object?.Handle ?? 0, func);

    /// <summary><c>RE::BSVisit::TraverseScenegraphGeometries(RE::NiAVObject*, std::function&lt;RE::BSVisitControl (RE::BSGeometry *)&gt;)</c></summary>
    public static int TraverseScenegraphGeometries(NiAVObject? @object, nint func) =>
        Bindings.BSVisit.TraverseScenegraphGeometries(@object?.Handle ?? 0, func);

    /// <summary><c>RE::BSVisit::TraverseScenegraphObjects(RE::NiAVObject*, std::function&lt;RE::BSVisitControl (RE::NiAVObject *)&gt;)</c></summary>
    public static int TraverseScenegraphObjects(NiAVObject? @object, nint func) =>
        Bindings.BSVisit.TraverseScenegraphObjects(@object?.Handle ?? 0, func);
}
