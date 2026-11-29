namespace F4Forge.Geometry;

using F4Forge.Bridge;
using F4Forge.World;

/// <summary>Operations on <c>RE::SplineUtils</c>.</summary>
public static class SplineUtils
{
    /// <summary><c>RE::SplineUtils::ConnectSpline(RE::TESObjectREFR*, int, RE::TESObjectREFR*, int, RE::TESObjectREFR*)</c></summary>
    public static void ConnectSpline(
        TESObjectREFR? akEndpoint1,
        int linkType1,
        TESObjectREFR? akEndpoint2,
        int linkType2,
        TESObjectREFR? akWireRef) =>
        Bindings.SplineUtils.ConnectSpline(
            akEndpoint1?.Handle ?? 0,
            linkType1,
            akEndpoint2?.Handle ?? 0,
            linkType2,
            akWireRef?.Handle ?? 0);

    /// <summary><c>RE::SplineUtils::DisconnectSpline(RE::TESObjectREFR&amp;)</c></summary>
    public static void DisconnectSpline(TESObjectREFR spline)
    {
        ArgumentNullException.ThrowIfNull(spline);

        Bindings.SplineUtils.DisconnectSpline(spline.Handle);
    }
}
