namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::IObjectHandlePolicy</c>.</summary>
public sealed class BSScriptIObjectHandlePolicy : CommonLibObject
{
    internal BSScriptIObjectHandlePolicy(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIObjectHandlePolicy? FromHandle(nint address) => address == 0 ? null : new BSScriptIObjectHandlePolicy(address);

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::ConvertHandleToString(unsigned long long, RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public void ConvertHandleToString(ulong handle, DetailBSFixedStringOfCharAndFalse @string)
    {
        ArgumentNullException.ThrowIfNull(@string);

        Bindings.BSScriptIObjectHandlePolicy.ConvertHandleToString(Handle, handle, @string.Handle);
    }

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::EmptyHandle() const</c></summary>
    public ulong EmptyHandle() =>
        Bindings.BSScriptIObjectHandlePolicy.EmptyHandle(Handle);

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::GetHandleForObject(unsigned int, const void *) const</c></summary>
    public ulong GetHandleForObject(uint type, nint @object) =>
        Bindings.BSScriptIObjectHandlePolicy.GetHandleForObject(Handle, type, @object);

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::GetHandleScriptsMovedFrom(unsigned long long) const</c></summary>
    public ulong GetHandleScriptsMovedFrom(ulong newHandle) =>
        Bindings.BSScriptIObjectHandlePolicy.GetHandleScriptsMovedFrom(Handle, newHandle);

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::GetHandleType(unsigned long long, unsigned int &amp;) const</c></summary>
    public unsafe bool GetHandleType(ulong handle, ref uint type)
    {
        fixed (uint* typePointer = &type)
        {
            return Bindings.BSScriptIObjectHandlePolicy.GetHandleType(Handle, handle, (nint)typePointer);
        }
    }

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::GetObjectForHandle(unsigned int, unsigned long long) const</c></summary>
    public nint GetObjectForHandle(uint type, ulong handle) =>
        Bindings.BSScriptIObjectHandlePolicy.GetObjectForHandle(Handle, type, handle);

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::GetParentHandle(unsigned long long) const</c></summary>
    public ulong GetParentHandle(ulong childHandle) =>
        Bindings.BSScriptIObjectHandlePolicy.GetParentHandle(Handle, childHandle);

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::GetSaveRemappedHandle(unsigned long long) const</c></summary>
    public ulong GetSaveRemappedHandle(ulong saveHandle) =>
        Bindings.BSScriptIObjectHandlePolicy.GetSaveRemappedHandle(Handle, saveHandle);

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::HandleIsType(unsigned int, unsigned long long) const</c></summary>
    public bool HandleIsType(uint type, ulong handle) =>
        Bindings.BSScriptIObjectHandlePolicy.HandleIsType(Handle, type, handle);

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::HasParent(unsigned long long) const</c></summary>
    public bool HasParent(ulong childHandle) =>
        Bindings.BSScriptIObjectHandlePolicy.HasParent(Handle, childHandle);

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::IsHandleLoaded(unsigned long long) const</c></summary>
    public bool IsHandleLoaded(ulong handle) =>
        Bindings.BSScriptIObjectHandlePolicy.IsHandleLoaded(Handle, handle);

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::IsHandleObjectAvailable(unsigned long long) const</c></summary>
    public bool IsHandleObjectAvailable(ulong handle) =>
        Bindings.BSScriptIObjectHandlePolicy.IsHandleObjectAvailable(Handle, handle);

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::PersistHandle(unsigned long long)</c></summary>
    public void PersistHandle(ulong handle) =>
        Bindings.BSScriptIObjectHandlePolicy.PersistHandle(Handle, handle);

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::ReleaseHandle(unsigned long long)</c></summary>
    public void ReleaseHandle(ulong handle) =>
        Bindings.BSScriptIObjectHandlePolicy.ReleaseHandle(Handle, handle);

    /// <summary><c>RE::BSScript::IObjectHandlePolicy::ShouldAttemptToCleanHandle(unsigned long long) const</c></summary>
    public bool ShouldAttemptToCleanHandle(ulong handle) =>
        Bindings.BSScriptIObjectHandlePolicy.ShouldAttemptToCleanHandle(Handle, handle);
}
