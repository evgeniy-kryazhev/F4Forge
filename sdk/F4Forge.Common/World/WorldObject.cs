using System.Numerics;

namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.Forms;

/// <summary>A borrowed reference to a placed Fallout 4 object, including actors and projectiles.</summary>
public sealed partial class WorldObject : IGameForm<WorldObject>
{
    internal WorldObject(nint handle) => Handle = handle;

    /// <summary>The REFR record type. Derived record types are recognized through TESForm.IsReference.</summary>
    public static int FormTypeId => 0x40;

    /// <summary>The TESObjectREFR address, valid for the lifetime of the native reference.</summary>
    public nint Handle { get; }

    /// <summary>Accesses the CommonLibF4 reference operations on the same live object.</summary>
    public TESObjectREFR AsTESObjectREFR() => new(Handle);

    /// <summary>The reference's runtime form ID.</summary>
    public uint FormId => Bindings.TESForm.GetFormID(Handle);

    /// <summary>Wraps a known TESObjectREFR pointer. Zero returns null.</summary>
    public static WorldObject? FromHandle(nint handle) => handle == 0 ? null : new WorldObject(handle);

    /// <summary>Asks the game for the reference subobject. Base forms such as weapons return null.</summary>
    public static WorldObject? FromForm(GameForm form)
    {
        ArgumentNullException.ThrowIfNull(form);
        return FromHandle(Bindings.TESForm.IsReferenceOverloade1a2c6c37faec067(form.Handle));
    }

    /// <summary>Finds a live world reference by runtime form ID.</summary>
    public static WorldObject? Find(uint formId) => GameForm.Find<WorldObject>(formId);

    /// <summary>Gets or sets the reference position in game units.</summary>
    public Vector3 Position
    {
        get => ReadPosition(Handle);
        set => SetPosition(value);
    }

    internal static Vector3 ReadPosition(nint handle) => CopyVector(Bindings.TESObjectREFR.GetPosition(handle));

    internal static Vector3 CopyVector(NativeValue vector)
    {
        using (vector)
        {
            var address = vector.Address;
            return new Vector3(
                NativeData.RE__NiPoint3.Read_x(address),
                NativeData.RE__NiPoint3.Read_y(address),
                NativeData.RE__NiPoint3.Read_z(address));
        }
    }

    private unsafe void SetPosition(Vector3 position) =>
        Bindings.TESObjectREFR.SetLocationOnReference(Handle, (nint)(&position));

    /// <summary>Gets the engine's distance to another reference. The flags are passed to GetDistanceFromReference.</summary>
    public float DistanceTo(WorldObject other, bool disabled = false, bool sameSpace = true)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Bindings.TESObjectREFR.GetDistanceFromReference(Handle, other.Handle, disabled, sameSpace);
    }

    /// <summary>Gets the engine's distance to a point in game units.</summary>
    public unsafe float DistanceTo(Vector3 point) =>
        Bindings.TESObjectREFR.GetDistanceFromPoint(Handle, (nint)(&point));

    /// <summary>Gets the squared distance using CommonLibF4's disabled, same-space and height flags.</summary>
    public float DistanceSquaredTo(WorldObject other, bool disabled = false, bool sameSpace = true, bool diffZHeight = true)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Bindings.TESObjectREFR.GetDistanceSqFromReference(Handle, other.Handle, disabled, sameSpace, diffZHeight);
    }

    /// <summary>Gets the squared distance to a point.</summary>
    public unsafe float DistanceSquaredTo(Vector3 point) =>
        Bindings.TESObjectREFR.GetDistanceSqFromPoint(Handle, (nint)(&point));

    /// <summary>The engine-computed center of the reference.</summary>
    public unsafe Vector3 Center
    {
        get
        {
            Vector3 center = default;
            Bindings.TESObjectREFR.GetObjectCenter(Handle, (nint)(&center));
            return center;
        }
    }

    /// <summary>The current linear velocity of the reference.</summary>
    public unsafe Vector3 LinearVelocity
    {
        get
        {
            Vector3 velocity = default;
            Bindings.TESObjectREFR.GetLinearVelocity(Handle, (nint)(&velocity));
            return velocity;
        }
    }

    /// <summary>Queries the original editor position, angles and location form.</summary>
    public unsafe bool TryGetEditorLocation(out Vector3 position, out Vector3 angles, out GameForm? location, GameForm? locationForm = null)
    {
        Vector3 nativePosition = default;
        Vector3 nativeAngles = default;
        nint nativeLocation = 0;
        var found = Bindings.TESObjectREFR.GetEditorLocationOverload3f9a937f8cf8fa49(Handle,
            (nint)(&nativePosition), (nint)(&nativeAngles), (nint)(&nativeLocation), locationForm?.Handle ?? 0);
        position = nativePosition;
        angles = nativeAngles;
        location = GameForm.FromHandle(nativeLocation);
        return found;
    }

    /// <summary>The native object reference handle ID. Handle holds the separate borrowed memory address.</summary>
    public uint ReferenceHandleId
    {
        get
        {
            using var value = Bindings.TESObjectREFR.GetHandle(Handle);
            return Bindings.BSPointerHandleOfRETESObjectREFRAndREBSUntypedPointerHandleOf21UAnd5U.GetHandle(value.Address);
        }
    }

    /// <summary>Formats the borrowed address without querying the game.</summary>
    public override string ToString() => $"WorldObject(0x{Handle:X})";
}
