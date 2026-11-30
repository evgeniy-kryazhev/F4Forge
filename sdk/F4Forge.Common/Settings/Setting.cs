namespace F4Forge.Settings;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::Setting</c>.</summary>
public sealed class Setting : CommonLibObject
{
    internal Setting(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static Setting? FromHandle(nint address) => address == 0 ? null : new Setting(address);

    /// <summary><c>RE::Setting::GetBinary() const</c></summary>
    public bool GetBinary() =>
        Bindings.Setting.GetBinary(Handle);

    /// <summary><c>RE::Setting::GetChar() const</c></summary>
    public sbyte GetChar() =>
        Bindings.Setting.GetChar(Handle);

    /// <summary><c>RE::Setting::GetFloat() const</c></summary>
    public float GetFloat() =>
        Bindings.Setting.GetFloat(Handle);

    /// <summary><c>RE::Setting::GetInt() const</c></summary>
    public int GetInt() =>
        Bindings.Setting.GetInt(Handle);

    /// <summary><c>RE::Setting::GetKey() const</c></summary>
    public NativeValue GetKey() =>
        Bindings.Setting.GetKey(Handle);

    /// <summary><c>RE::Setting::GetRGB() const</c></summary>
    public NativeValue GetRGB() =>
        Bindings.Setting.GetRGB(Handle);

    /// <summary><c>RE::Setting::GetRGBA() const</c></summary>
    public NativeValue GetRGBA() =>
        Bindings.Setting.GetRGBA(Handle);

    /// <summary><c>RE::Setting::GetString() const</c></summary>
    public NativeValue GetString() =>
        Bindings.Setting.GetString(Handle);

    /// <summary><c>RE::Setting::GetType() const</c></summary>
    public int GetNativeType() =>
        Bindings.Setting.GetType(Handle);

    /// <summary><c>RE::Setting::GetUChar() const</c></summary>
    public byte GetUChar() =>
        Bindings.Setting.GetUChar(Handle);

    /// <summary><c>RE::Setting::GetUInt() const</c></summary>
    public uint GetUInt() =>
        Bindings.Setting.GetUInt(Handle);

    /// <summary><c>RE::Setting::IsPrefSetting()</c></summary>
    public bool IsPrefSetting() =>
        Bindings.Setting.IsPrefSetting(Handle);

    /// <summary><c>RE::Setting::SetBinary(bool)</c></summary>
    public void SetBinary(bool @value) =>
        Bindings.Setting.SetBinary(Handle, @value);

    /// <summary><c>RE::Setting::SetChar(char)</c></summary>
    public void SetChar(sbyte @value) =>
        Bindings.Setting.SetChar(Handle, @value);

    /// <summary><c>RE::Setting::SetFloat(float)</c></summary>
    public void SetFloat(float @value) =>
        Bindings.Setting.SetFloat(Handle, @value);

    /// <summary><c>RE::Setting::SetInt(int)</c></summary>
    public void SetInt(int @value) =>
        Bindings.Setting.SetInt(Handle, @value);

    /// <summary><c>RE::Setting::SetRGB(std::span&lt;const unsigned char, 3&gt;)</c></summary>
    public void SetRGB(nint @value) =>
        Bindings.Setting.SetRGB(Handle, @value);

    /// <summary><c>RE::Setting::SetRGBA(std::span&lt;const unsigned char, 4&gt;)</c></summary>
    public void SetRGBA(nint @value) =>
        Bindings.Setting.SetRGBA(Handle, @value);

    /// <summary><c>RE::Setting::SetString(char *)</c></summary>
    public void SetString(nint @value) =>
        Bindings.Setting.SetString(Handle, @value);

    /// <summary><c>RE::Setting::SetUChar(unsigned char)</c></summary>
    public void SetUChar(byte @value) =>
        Bindings.Setting.SetUChar(Handle, @value);

    /// <summary><c>RE::Setting::SetUInt(unsigned int)</c></summary>
    public void SetUInt(uint @value) =>
        Bindings.Setting.SetUInt(Handle, @value);

    /// <summary><c>RE::Setting::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.Setting.OperatorDeleteOverload7f8e26fe9e8b746a(ptr);

    /// <summary><c>RE::Setting::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadf27baf2032ec85b3(nint ptr, ulong arg1) =>
        Bindings.Setting.OperatorDeleteOverload44f88b20236bfdd1(ptr, arg1);

    /// <summary><c>RE::Setting::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload55ad032c8a02653d(nint ptr, ulong arg1) =>
        Bindings.Setting.OperatorDeleteOverload723edd50161d246b(ptr, arg1);

    /// <summary><c>RE::Setting::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload85b923743081872(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.Setting.OperatorDeleteOverload51b87f1dc5441608(ptr, arg1, arg2);

    /// <summary><c>RE::Setting::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.Setting.OperatorDeleteOverloada6891404bc93bc94(arg0, arg1);

    /// <summary><c>RE::Setting::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.Setting.OperatorDeleteArrayOverloaddcab2f382bf95b8e(ptr);

    /// <summary><c>RE::Setting::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloadb494bdecba858fe7(nint ptr, ulong arg1) =>
        Bindings.Setting.OperatorDeleteArrayOverload55a90e5641c006dd(ptr, arg1);

    /// <summary><c>RE::Setting::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload5b240e54bcbd5501(nint ptr, ulong arg1) =>
        Bindings.Setting.OperatorDeleteArrayOverload34452e8b2d453727(ptr, arg1);

    /// <summary><c>RE::Setting::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.Setting.OperatorDeleteArrayOverload3934bab1dfee198c(ptr, arg1, arg2);

    /// <summary><c>RE::Setting::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.Setting.OperatorDeleteArrayOverload3489eb372fb9fe40(arg0, arg1);

    /// <summary><c>RE::Setting::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.Setting.OperatorNewOverload88986c2d17808de4(count);

    /// <summary><c>RE::Setting::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.Setting.OperatorNewOverload959aef156406e77b(count, alignment);

    /// <summary><c>RE::Setting::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.Setting.OperatorNewOverloadd0655fc0b0a5c47f(arg0, arg1, ptr);

    /// <summary><c>RE::Setting::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.Setting.OperatorNewOverloadabc0ccae71d20946(arg0, ptr);

    /// <summary><c>RE::Setting::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.Setting.OperatorNewArrayOverloadb55d419f9248f474(count);

    /// <summary><c>RE::Setting::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.Setting.OperatorNewArrayOverload51a11acf9d9b488b(count, alignment);

    /// <summary><c>RE::Setting::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.Setting.OperatorNewArrayOverload565ceef81f5cf14f(arg0, arg1, ptr);

    /// <summary><c>RE::Setting::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.Setting.OperatorNewArrayOverloadc3ea8bf4759ad1d6(arg0, ptr);
}
