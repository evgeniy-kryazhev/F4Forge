namespace F4Forge.Forms;

using F4Forge.Bridge;

/// <summary>A borrowed TESFile from the current game's load order.</summary>
public sealed class LoadedMod
{
    private LoadedMod(nint handle) => Handle = handle;

    /// <summary>The live TESFile address.</summary>
    public nint Handle { get; }

    /// <summary>Accesses the CommonLibF4 operations on this loaded file.</summary>
    public TESFile AsTESFile() => new(Handle);

    /// <summary>Whether the engine treats the file as light, including light-flagged ESPs.</summary>
    public bool IsLight => Bindings.TESFile.IsLight(Handle);

    /// <summary>The full load index for a regular mod or the small-file index for a light mod.</summary>
    public ushort Index => IsLight ? Bindings.TESFile.GetSmallFileCompileIndex(Handle) : Bindings.TESFile.GetCompileIndex(Handle);

    /// <summary>Tests whether a runtime form ID belongs to this file's ID range.</summary>
    public bool ContainsFormId(uint runtimeId) => Bindings.TESFile.IsFormInMod(Handle, runtimeId);

    /// <summary>Finds a loaded regular mod by its full load index (00 through FD).</summary>
    public static LoadedMod? FindRegular(byte index)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, (byte)0xFD);
        var handler = Bindings.TESDataHandler.GetSingleton();
        return handler == 0 ? null : FromHandle(Bindings.TESDataHandler.LookupLoadedModByIndex(handler, index));
    }

    /// <summary>Finds a loaded light mod by its small-file index (000 through FFF).</summary>
    public static LoadedMod? FindLight(ushort index)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, (ushort)0xFFF);
        var handler = Bindings.TESDataHandler.GetSingleton();
        return handler == 0 ? null : FromHandle(Bindings.TESDataHandler.LookupLoadedLightModByIndex(handler, index));
    }

    /// <summary>Finds a loaded regular or light mod using a native std::string_view returned by a binding.</summary>
    /// <param name="filename">A live string view, for example the result of Bindings.TESFile.GetFilename.
    /// Its backing text must remain alive until this call returns. The caller retains ownership.</param>
    public static LoadedMod? FindByNativeName(NativeValue filename)
    {
        ArgumentNullException.ThrowIfNull(filename);
        var nameAddress = filename.Address;
        var handler = Bindings.TESDataHandler.GetSingleton();
        if (handler == 0)
        {
            return null;
        }
        var file = Bindings.TESDataHandler.LookupLoadedModByName(handler, nameAddress);
        if (file == 0)
        {
            file = Bindings.TESDataHandler.LookupLoadedLightModByName(handler, nameAddress);
        }
        return FromHandle(file);
    }

    /// <summary>Finds the mod owning a runtime form ID. Dynamically created forms have no owning file.</summary>
    public static LoadedMod? FindOwner(uint runtimeId)
    {
        if (DecodeOwner(runtimeId) is not { } owner)
        {
            return null;
        }
        return owner.IsLight ? FindLight(owner.Index) : FindRegular((byte)owner.Index);
    }

    internal static (bool IsLight, ushort Index)? DecodeOwner(uint runtimeId)
    {
        var index = (byte)(runtimeId >> 24);
        if (runtimeId == 0 || index == 0xFF)
        {
            return null;
        }
        if (index == 0xFE)
        {
            return (true, (ushort)((runtimeId >> 12) & 0xFFF));
        }
        return (false, index);
    }

    /// <summary>Resolves a file-local ID against the current load order. The form itself may be absent.</summary>
    public uint? LookupFormId(uint localId)
    {
        CheckLocalId(localId, IsLight);
        var handler = Bindings.TESDataHandler.GetSingleton();
        if (handler == 0)
        {
            return null;
        }
        using var filename = Bindings.TESFile.GetFilename(Handle);
        var id = Bindings.TESDataHandler.LookupFormID(handler, localId, filename.Address);
        return id == 0 ? null : id;
    }

    /// <summary>Finds a live record using its ID within this file.</summary>
    public GameForm? LookupForm(uint localId)
    {
        CheckLocalId(localId, IsLight);
        var handler = Bindings.TESDataHandler.GetSingleton();
        if (handler == 0)
        {
            return null;
        }
        using var filename = Bindings.TESFile.GetFilename(Handle);
        return GameForm.FromHandle(Bindings.TESDataHandler.LookupForm(handler, localId, filename.Address));
    }

    /// <summary>Finds a live record and checks that it matches the requested SDK form type.</summary>
    public T? LookupForm<T>(uint localId) where T : class, IGameForm<T> => LookupForm(localId)?.As<T>();

    internal static void CheckLocalId(uint localId, bool isLight)
    {
        // CommonLib adds the raw ID to the load prefix. Reject values that would spill into a different mod.
        ArgumentOutOfRangeException.ThrowIfGreaterThan(localId, isLight ? 0xFFFu : 0xFFFFFFu);
    }

    private static LoadedMod? FromHandle(nint handle) => handle == 0 ? null : new LoadedMod(handle);
}
