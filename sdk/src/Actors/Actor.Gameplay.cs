using System.Numerics;
using System.Runtime.InteropServices;

namespace F4Forge.Actors;

using F4Forge.Bridge;

public sealed partial record Actor
{
    /// <summary>Finds a live actor reference by its form ID.</summary>
    public static Actor? Find(uint formId)
    {
        var address = Bindings.TESForm.GetFormByID(formId);
        return address != 0 && Bindings.TESForm.IsActor(address) ? FromHandle(address) : null;
    }

    /// <summary>The reference's world position.</summary>
    public Vector3 Position => ReadVector(Bindings.TESObjectREFR.GetPosition(Handle));

    /// <summary>Copies the response text from the game's string pool.</summary>
    public string? ResponseString
    {
        get
        {
            var fixedString = Bindings.Actor.GetResponseString(Handle);
            var text = Bindings.DetailBSFixedStringOfCharAndFalse.CStr(fixedString);
            return Marshal.PtrToStringUTF8(text);
        }
    }

    /// <summary>Reads both eye angles in one call.</summary>
    public unsafe (float Heading, float Looking) GetEyeAngles()
    {
        float heading = 0;
        float looking = 0;
        Bindings.Actor.GetEyeAngles(Handle, (nint)(&heading), (nint)(&looking));
        return (heading, looking);
    }

    /// <summary>Gets the current aim direction.</summary>
    public unsafe Vector3 GetAimVector()
    {
        Vector3 direction = default;
        Bindings.Actor.GetAimVector(Handle, (nint)(&direction));
        return direction;
    }

    /// <summary>Gets eye origin and direction together, optionally including the camera offset.</summary>
    public unsafe (Vector3 Origin, Vector3 Direction) GetEyeVector(bool includeCameraOffset)
    {
        Vector3 origin = default;
        Vector3 direction = default;
        Bindings.Actor.GetEyeVector(Handle, (nint)(&origin), (nint)(&direction), includeCameraOffset);
        return (origin, direction);
    }

    /// <summary>Gets the firing position for an equipment index when available.</summary>
    public unsafe bool TryGetCurrentFireLocation(uint equipIndex, out Vector3 location)
    {
        Vector3 position = default;
        var found = Bindings.Actor.GetCurrentFireLocation(Handle, (nint)(&equipIndex), (nint)(&position));
        location = position;
        return found;
    }

    /// <summary>Applies the engine's adjustments to the supplied movement and rotation deltas.</summary>
    public unsafe void ModifyMovementData(float delta, ref Vector3 movement, ref Vector3 rotation)
    {
        fixed (Vector3* moveAddress = &movement)
        fixed (Vector3* rotationAddress = &rotation)
        {
            Bindings.Actor.ModifyMovementData(Handle, delta, (nint)moveAddress, (nint)rotationAddress);
        }
    }

    /// <summary>Sets up the dialogue actor and returns the updated talking activator by reference.</summary>
    public unsafe Actor? SetUpTalkingActivatorActor(Actor? target, ref Actor? talkingActivator)
    {
        var address = talkingActivator?.Handle ?? 0;
        var result = Bindings.Actor.SetUpTalkingActivatorActor(Handle, target?.Handle ?? 0, (nint)(&address));
        talkingActivator = FromHandle(address);
        return FromHandle(result);
    }

    /// <summary>Tests a borrowed MagicItem and returns the engine's CannotCastReason code.</summary>
    public unsafe bool CheckCast(nint spell, bool dualCast, out int reason)
    {
        int nativeReason = 0;
        var allowed = Bindings.Actor.CheckCast(Handle, spell, dualCast, (nint)(&nativeReason));
        reason = nativeReason;
        return allowed;
    }

    /// <summary>Checks a borrowed TESBoundObject and updates the matching PACKAGE_OBJECT_TYPE.</summary>
    public unsafe bool HasObjects(nint boundObject, int packageObjectType, int count, uint id, ref int matchType)
    {
        fixed (int* matchAddress = &matchType)
        {
            return Bindings.Actor.HasObjects(Handle, boundObject, packageObjectType, count, id, (nint)matchAddress);
        }
    }

    /// <summary>Drops a borrowed BGSObjectInstance with optional native stack data, position, and rotation.</summary>
    /// <returns>An owned ObjectRefHandle. Dispose it after use.</returns>
    public unsafe NativeValue DropObject(nint item, nint stackData, int count, Vector3? position = null, Vector3? rotation = null)
    {
        var point = position.GetValueOrDefault();
        var angles = rotation.GetValueOrDefault();
        return Bindings.Actor.DropObject(Handle, item, stackData, count,
            position.HasValue ? (nint)(&point) : 0, rotation.HasValue ? (nint)(&angles) : 0);
    }

    /// <summary>Plays an editor-named sound using a live BSSoundHandle.</summary>
    /// <returns>The borrowed address of the resulting BSSoundHandle.</returns>
    public nint PlaySoundByEditorName(nint soundHandle, string editorName, bool loop, uint usageFlags)
    {
        ArgumentNullException.ThrowIfNull(editorName);
        if (editorName.Contains('\0'))
        {
            throw new ArgumentException("A native editor name cannot contain a null character.", nameof(editorName));
        }
        var name = Marshal.StringToCoTaskMemUTF8(editorName);
        try
        {
            return Bindings.Actor.PlaySoundByEditorName(Handle, soundHandle, name, loop, usageFlags);
        }
        finally
        {
            Marshal.FreeCoTaskMem(name);
        }
    }

    // A NiPoint3 returned by value owns three floats. Copy them before releasing the native value.
    private static unsafe Vector3 ReadVector(NativeValue vector)
    {
        using (vector)
        {
            return *(Vector3*)vector.Address;
        }
    }
}
