namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::GameScript::HandlePolicy</c>.</summary>
public sealed class GameScriptHandlePolicy : CommonLibObject
{
    internal GameScriptHandlePolicy(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameScriptHandlePolicy? FromHandle(nint address) => address == 0 ? null : new GameScriptHandlePolicy(address);

    /// <summary><c>RE::GameScript::HandlePolicy::ConvertHandleToString(unsigned long long, RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public void ConvertHandleToString(ulong handle, DetailBSFixedStringOfCharAndFalse @string)
    {
        ArgumentNullException.ThrowIfNull(@string);

        Bindings.GameScriptHandlePolicy.ConvertHandleToString(Handle, handle, @string.Handle);
    }

    /// <summary><c>RE::GameScript::HandlePolicy::DropSaveLoadRemapData()</c></summary>
    public void DropSaveLoadRemapData() =>
        Bindings.GameScriptHandlePolicy.DropSaveLoadRemapData(Handle);

    /// <summary><c>RE::GameScript::HandlePolicy::EmptyHandle() const</c></summary>
    public ulong EmptyHandle() =>
        Bindings.GameScriptHandlePolicy.EmptyHandle(Handle);

    /// <summary><c>RE::GameScript::HandlePolicy::GetHandleForInventoryID(unsigned short, unsigned int)</c></summary>
    public static ulong GetHandleForInventoryID(ushort uniqueID, uint containerFormID) =>
        Bindings.GameScriptHandlePolicy.GetHandleForInventoryID(uniqueID, containerFormID);

    /// <summary><c>RE::GameScript::HandlePolicy::GetHandleForObject(unsigned int, const void *) const</c></summary>
    public ulong GetHandleForObject(uint type, nint @object) =>
        Bindings.GameScriptHandlePolicy.GetHandleForObject(Handle, type, @object);

    /// <summary><c>RE::GameScript::HandlePolicy::GetHandleScriptsMovedFrom(unsigned long long) const</c></summary>
    public ulong GetHandleScriptsMovedFrom(ulong newHandle) =>
        Bindings.GameScriptHandlePolicy.GetHandleScriptsMovedFrom(Handle, newHandle);

    /// <summary><c>RE::GameScript::HandlePolicy::GetHandleType(unsigned long long, unsigned int &amp;) const</c></summary>
    public unsafe bool GetHandleType(ulong handle, ref uint type)
    {
        fixed (uint* typePointer = &type)
        {
            return Bindings.GameScriptHandlePolicy.GetHandleType(Handle, handle, (nint)typePointer);
        }
    }

    /// <summary><c>RE::GameScript::HandlePolicy::GetInventoryObjFromHandle(unsigned long long, RE::TESObjectREFR *&amp;, unsigned short &amp;, RE::TESObjectREFR *&amp;)</c></summary>
    public unsafe void GetInventoryObjFromHandle(ulong cobj, nint container, ref ushort uniqueID, nint inWorldREFR)
    {
        fixed (ushort* uniqueIDPointer = &uniqueID)
        {
            Bindings.GameScriptHandlePolicy.GetInventoryObjFromHandle(Handle, cobj, container, (nint)uniqueIDPointer, inWorldREFR);
        }
    }

    /// <summary><c>RE::GameScript::HandlePolicy::GetObjectForHandle(unsigned int, unsigned long long) const</c></summary>
    public nint GetObjectForHandle(uint type, ulong handle) =>
        Bindings.GameScriptHandlePolicy.GetObjectForHandle(Handle, type, handle);

    /// <summary><c>RE::GameScript::HandlePolicy::GetParentHandle(unsigned long long) const</c></summary>
    public ulong GetParentHandle(ulong childHandle) =>
        Bindings.GameScriptHandlePolicy.GetParentHandle(Handle, childHandle);

    /// <summary><c>RE::GameScript::HandlePolicy::GetSaveRemappedHandle(unsigned long long) const</c></summary>
    public ulong GetSaveRemappedHandle(ulong saveHandle) =>
        Bindings.GameScriptHandlePolicy.GetSaveRemappedHandle(Handle, saveHandle);

    /// <summary><c>RE::GameScript::HandlePolicy::HandleIsType(unsigned int, unsigned long long) const</c></summary>
    public bool HandleIsType(uint type, ulong handle) =>
        Bindings.GameScriptHandlePolicy.HandleIsType(Handle, type, handle);

    /// <summary><c>RE::GameScript::HandlePolicy::HasParent(unsigned long long) const</c></summary>
    public bool HasParent(ulong childHandle) =>
        Bindings.GameScriptHandlePolicy.HasParent(Handle, childHandle);

    /// <summary><c>RE::GameScript::HandlePolicy::IsHandleLoaded(unsigned long long) const</c></summary>
    public bool IsHandleLoaded(ulong handle) =>
        Bindings.GameScriptHandlePolicy.IsHandleLoaded(Handle, handle);

    /// <summary><c>RE::GameScript::HandlePolicy::IsHandleObjectAvailable(unsigned long long) const</c></summary>
    public bool IsHandleObjectAvailable(ulong handle) =>
        Bindings.GameScriptHandlePolicy.IsHandleObjectAvailable(Handle, handle);

    /// <summary><c>RE::GameScript::HandlePolicy::PersistHandle(unsigned long long)</c></summary>
    public void PersistHandle(ulong handle) =>
        Bindings.GameScriptHandlePolicy.PersistHandle(Handle, handle);

    /// <summary><c>RE::GameScript::HandlePolicy::ReleaseHandle(unsigned long long)</c></summary>
    public void ReleaseHandle(ulong handle) =>
        Bindings.GameScriptHandlePolicy.ReleaseHandle(Handle, handle);

    /// <summary><c>RE::GameScript::HandlePolicy::ShouldAttemptToCleanHandle(unsigned long long) const</c></summary>
    public bool ShouldAttemptToCleanHandle(ulong handle) =>
        Bindings.GameScriptHandlePolicy.ShouldAttemptToCleanHandle(Handle, handle);

    /// <summary><c>RE::GameScript::HandlePolicy::UpdatePersistence()</c></summary>
    public void UpdatePersistence() =>
        Bindings.GameScriptHandlePolicy.UpdatePersistence(Handle);
}
