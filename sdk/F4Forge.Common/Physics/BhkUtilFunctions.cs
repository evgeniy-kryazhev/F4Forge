namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.Rendering;

/// <summary>Operations on <c>RE::bhkUtilFunctions</c>.</summary>
public static class BhkUtilFunctions
{
    /// <summary><c>RE::bhkUtilFunctions::FindFirstCollisionObject(const RE::NiAVObject*)</c></summary>
    public static BhkNPCollisionObject? FindFirstCollisionObject(NiAVObject? @object)
    {
        var result = Bindings.BhkUtilFunctions.FindFirstCollisionObject(@object?.Handle ?? 0);
        return BhkNPCollisionObject.FromHandle(result);
    }

    /// <summary><c>RE::bhkUtilFunctions::GetAVObjectFromBodyID(const RE::hknpBSWorld*, const RE::hknpBodyId)</c></summary>
    public static NiAVObject? GetAVObjectFromBodyID(HknpBSWorld? world, nint bodyID)
    {
        var result = Bindings.BhkUtilFunctions.GetAVObjectFromBodyID(world?.Handle ?? 0, bodyID);
        return NiAVObject.FromHandle(result);
    }
}
