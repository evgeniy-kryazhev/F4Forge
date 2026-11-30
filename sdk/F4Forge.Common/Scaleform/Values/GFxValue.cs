namespace F4Forge.Scaleform.Values;

using System.Runtime.InteropServices;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Scaleform.Movies;

/// <summary>Borrowed view of <c>Scaleform::GFx::Value</c>.</summary>
public sealed class GFxValue : CommonLibObject
{
    internal GFxValue(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxValue? FromHandle(nint address) => address == 0 ? null : new GFxValue(address);

    /// <summary><c>Scaleform::GFx::Value::ClearElements()</c></summary>
    public bool ClearElements() =>
        Bindings.Scaleform.GFxValue.ClearElements(Handle);

    /// <summary><c>Scaleform::GFx::Value::GetArraySize() const</c></summary>
    public uint GetArraySize() =>
        Bindings.Scaleform.GFxValue.GetArraySize(Handle);

    /// <summary><c>Scaleform::GFx::Value::GetBoolean() const</c></summary>
    public bool GetBoolean() =>
        Bindings.Scaleform.GFxValue.GetBoolean(Handle);

    /// <summary><c>Scaleform::GFx::Value::GetDisplayInfo(Scaleform::GFx::Value::DisplayInfo *) const</c></summary>
    public bool GetDisplayInfo(GFxValueDisplayInfo? info) =>
        Bindings.Scaleform.GFxValue.GetDisplayInfo(Handle, info?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::Value::GetElement(unsigned int, Scaleform::GFx::Value *) const</c></summary>
    public bool GetElement(uint idx, GFxValue? val) =>
        Bindings.Scaleform.GFxValue.GetElement(Handle, idx, val?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::Value::GetInt() const</c></summary>
    public int GetInt() =>
        Bindings.Scaleform.GFxValue.GetInt(Handle);

    /// <summary><c>Scaleform::GFx::Value::GetMember(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;, Scaleform::GFx::Value *) const</c></summary>
    public bool GetMember(nint name, GFxValue? val) =>
        Bindings.Scaleform.GFxValue.GetMember(Handle, name, val?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::Value::GetMovie() const</c></summary>
    public GFxMovie? GetMovie() =>
        ShareLifetime(GFxMovie.FromHandle(Bindings.Scaleform.GFxValue.GetMovie(Handle)));

    /// <summary><c>Scaleform::GFx::Value::GetNumber() const</c></summary>
    public double GetNumber() =>
        Bindings.Scaleform.GFxValue.GetNumber(Handle);

    /// <summary><c>Scaleform::GFx::Value::GetString() const</c></summary>
    public string? GetString()
    {
        if (!IsString())
        {
            throw new InvalidOperationException("The Scaleform value does not contain a string.");
        }
        return Marshal.PtrToStringUTF8(Bindings.Scaleform.GFxValue.GetString(Handle));
    }

    /// <summary><c>Scaleform::GFx::Value::GetType() const</c></summary>
    public NativeEnums.Scaleform__GFx__Value__ValueType GetValueType() =>
        (NativeEnums.Scaleform__GFx__Value__ValueType)Bindings.Scaleform.GFxValue.GetType(Handle);

    /// <summary><c>Scaleform::GFx::Value::GetUInt() const</c></summary>
    public uint GetUInt() =>
        Bindings.Scaleform.GFxValue.GetUInt(Handle);

    /// <summary><c>Scaleform::GFx::Value::HasMember(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;) const</c></summary>
    public bool HasMember(nint name) =>
        Bindings.Scaleform.GFxValue.HasMember(Handle, name);

    /// <summary><c>Scaleform::GFx::Value::Invoke(const char *, Scaleform::GFx::Value *)</c></summary>
    public bool Invoke(nint name, GFxValue? result) =>
        Bindings.Scaleform.GFxValue.InvokeOverload8e83abd4ba0ddcf(Handle, name, result?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::Value::Invoke(const char *, Scaleform::GFx::Value *, const Scaleform::GFx::Value *, unsigned long long)</c></summary>
    /// <remarks>Pass the address of a contiguous array of numArgs native GFx values, or zero for an empty array.</remarks>
    public bool Invoke(nint name, GFxValue? result, nint arguments, ulong numArgs) =>
        Bindings.Scaleform.GFxValue.InvokeOverload5cf79cf5714faeaf(Handle, name, result?.Handle ?? 0, arguments, numArgs);

    /// <summary><c>Scaleform::GFx::Value::IsArray() const</c></summary>
    public bool IsArray() =>
        Bindings.Scaleform.GFxValue.IsArray(Handle);

    /// <summary><c>Scaleform::GFx::Value::IsBoolean() const</c></summary>
    public bool IsBoolean() =>
        Bindings.Scaleform.GFxValue.IsBoolean(Handle);

    /// <summary><c>Scaleform::GFx::Value::IsDisplayObject() const</c></summary>
    public bool IsDisplayObject() =>
        Bindings.Scaleform.GFxValue.IsDisplayObject(Handle);

    /// <summary><c>Scaleform::GFx::Value::IsInt() const</c></summary>
    public bool IsInt() =>
        Bindings.Scaleform.GFxValue.IsInt(Handle);

    /// <summary><c>Scaleform::GFx::Value::IsNumber() const</c></summary>
    public bool IsNumber() =>
        Bindings.Scaleform.GFxValue.IsNumber(Handle);

    /// <summary><c>Scaleform::GFx::Value::IsObject() const</c></summary>
    public bool IsObject() =>
        Bindings.Scaleform.GFxValue.IsObject(Handle);

    /// <summary><c>Scaleform::GFx::Value::IsString() const</c></summary>
    public bool IsString() =>
        Bindings.Scaleform.GFxValue.IsString(Handle);

    /// <summary><c>Scaleform::GFx::Value::IsUInt() const</c></summary>
    public bool IsUInt() =>
        Bindings.Scaleform.GFxValue.IsUInt(Handle);

    /// <summary><c>Scaleform::GFx::Value::IsUndefined() const</c></summary>
    public bool IsUndefined() =>
        Bindings.Scaleform.GFxValue.IsUndefined(Handle);

    /// <summary><c>Scaleform::GFx::Value::PushBack(const Scaleform::GFx::Value &amp;)</c></summary>
    public bool PushBack(GFxValue val)
    {
        ArgumentNullException.ThrowIfNull(val);
        return Bindings.Scaleform.GFxValue.PushBack(Handle, val.Handle);
    }

    /// <summary><c>Scaleform::GFx::Value::RemoveElement(unsigned int)</c></summary>
    public bool RemoveElement(uint idx) =>
        Bindings.Scaleform.GFxValue.RemoveElement(Handle, idx);

    /// <summary><c>Scaleform::GFx::Value::RemoveElements(unsigned int, int)</c></summary>
    public bool RemoveElements(uint idx, int count) =>
        Bindings.Scaleform.GFxValue.RemoveElements(Handle, idx, count);

    /// <summary><c>Scaleform::GFx::Value::SetElement(unsigned int, const Scaleform::GFx::Value &amp;)</c></summary>
    public bool SetElement(uint idx, GFxValue val)
    {
        ArgumentNullException.ThrowIfNull(val);
        return Bindings.Scaleform.GFxValue.SetElement(Handle, idx, val.Handle);
    }

    /// <summary><c>Scaleform::GFx::Value::SetMember(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;, const Scaleform::GFx::Value &amp;)</c></summary>
    public bool SetMember(nint name, GFxValue val)
    {
        ArgumentNullException.ThrowIfNull(val);
        return Bindings.Scaleform.GFxValue.SetMember(Handle, name, val.Handle);
    }

    /// <summary><c>Scaleform::GFx::Value::Value()</c></summary>
    public static OwnedValue<GFxValue> Create() =>
        OwnedValue<GFxValue>.Create(Bindings.Scaleform.GFxValue.CreateOverload8b01686cfd69d8f7(), static address => new GFxValue(address));

    /// <summary><c>Scaleform::GFx::Value::Value(Scaleform::GFx::Value &amp;&amp;)</c></summary>
    public static OwnedValue<GFxValue> MoveFrom(GFxValue source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return OwnedValue<GFxValue>.Create(Bindings.Scaleform.GFxValue.CreateOverload3b5afb306defe40b(source.Handle), static address => new GFxValue(address));
    }

    /// <summary><c>Scaleform::GFx::Value::Value(bool)</c></summary>
    public static OwnedValue<GFxValue> Create(bool rhs) =>
        OwnedValue<GFxValue>.Create(Bindings.Scaleform.GFxValue.CreateOverload243805219f328ccf(rhs), static address => new GFxValue(address));

    /// <summary><c>Scaleform::GFx::Value::Value(const Scaleform::GFx::Value &amp;)</c></summary>
    public static OwnedValue<GFxValue> Create(GFxValue rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);
        return OwnedValue<GFxValue>.Create(Bindings.Scaleform.GFxValue.CreateOverload634d221efe622036(rhs.Handle), static address => new GFxValue(address));
    }

    /// <summary><c>Scaleform::GFx::Value::Value(const char *)</c></summary>
    /// <remarks>The native string storage must remain valid while the value refers to it.</remarks>
    public static OwnedValue<GFxValue> CreateFromUtf8Pointer(nint rhs) =>
        OwnedValue<GFxValue>.Create(Bindings.Scaleform.GFxValue.CreateOverloadb192c5696a477664(rhs), static address => new GFxValue(address));

    /// <summary><c>Scaleform::GFx::Value::Value(const wchar_t *)</c></summary>
    /// <remarks>The native string storage must remain valid while the value refers to it.</remarks>
    public static OwnedValue<GFxValue> CreateFromUtf16Pointer(nint rhs) =>
        OwnedValue<GFxValue>.Create(Bindings.Scaleform.GFxValue.CreateOverloadf89e91ab9faa1c28(rhs), static address => new GFxValue(address));

    /// <summary><c>Scaleform::GFx::Value::Value(double)</c></summary>
    public static OwnedValue<GFxValue> Create(double rhs) =>
        OwnedValue<GFxValue>.Create(Bindings.Scaleform.GFxValue.CreateOverloadef77d3c717c708b0(rhs), static address => new GFxValue(address));

    /// <summary><c>Scaleform::GFx::Value::Value(int)</c></summary>
    public static OwnedValue<GFxValue> Create(int rhs) =>
        OwnedValue<GFxValue>.Create(Bindings.Scaleform.GFxValue.CreateOverload219a0a3922526f7c(rhs), static address => new GFxValue(address));

    /// <summary><c>Scaleform::GFx::Value::Value(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    /// <remarks>The native string storage must remain valid while the value refers to it.</remarks>
    public static OwnedValue<GFxValue> CreateFromNativeStringView(nint rhs) =>
        OwnedValue<GFxValue>.Create(Bindings.Scaleform.GFxValue.CreateOverloadda7893cd64e639f6(rhs), static address => new GFxValue(address));

    /// <summary><c>Scaleform::GFx::Value::Value(std::basic_string_view&lt;wchar_t, std::char_traits&lt;wchar_t&gt;&gt;)</c></summary>
    /// <remarks>The native string storage must remain valid while the value refers to it.</remarks>
    public static OwnedValue<GFxValue> CreateFromNativeWideStringView(nint rhs) =>
        OwnedValue<GFxValue>.Create(Bindings.Scaleform.GFxValue.CreateOverloadde02968ad7452e9e(rhs), static address => new GFxValue(address));

    /// <summary><c>Scaleform::GFx::Value::Value(std::nullptr_t)</c></summary>
    public static OwnedValue<GFxValue> CreateNull() =>
        OwnedValue<GFxValue>.Create(Bindings.Scaleform.GFxValue.CreateOverload7b71f6d463134b44(0), static address => new GFxValue(address));

    /// <summary><c>Scaleform::GFx::Value::Value(unsigned int)</c></summary>
    public static OwnedValue<GFxValue> Create(uint rhs) =>
        OwnedValue<GFxValue>.Create(Bindings.Scaleform.GFxValue.CreateOverload61b8ed46b3271339(rhs), static address => new GFxValue(address));

    /// <summary><c>Scaleform::GFx::Value::VisitMembers(Scaleform::GFx::Value::ObjectInterface::ObjVisitor *) const</c></summary>
    public void VisitMembers(GFxValueObjectInterfaceObjVisitor? visitor) =>
        Bindings.Scaleform.GFxValue.VisitMembersOverload88b18667bfeda3be(Handle, visitor?.Handle ?? 0);

    /// <summary><c>Scaleform::GFx::Value::VisitMembers(std::function&lt;void (const char *, const Scaleform::GFx::Value &amp;)&gt; &amp;&amp;) const</c></summary>
    public void VisitMembers(nint visitor) =>
        Bindings.Scaleform.GFxValue.VisitMembersOverload9922b892229a1041(Handle, visitor);

    /// <summary><c>Scaleform::GFx::Value::operator=(Scaleform::GFx::Value &amp;&amp;)</c></summary>
    public GFxValue? AssignMoved(GFxValue source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return ShareLifetime(GFxValue.FromHandle(Bindings.Scaleform.GFxValue.OperatorAssignOverload23cdba555598b679(Handle, source.Handle)));
    }

    /// <summary><c>Scaleform::GFx::Value::operator=(bool)</c></summary>
    public GFxValue? OperatorAssign(bool rhs) =>
        ShareLifetime(GFxValue.FromHandle(Bindings.Scaleform.GFxValue.OperatorAssignOverloade933e72a3275804d(Handle, rhs)));

    /// <summary><c>Scaleform::GFx::Value::operator=(const Scaleform::GFx::Value &amp;)</c></summary>
    public GFxValue? OperatorAssign(GFxValue rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);
        return ShareLifetime(GFxValue.FromHandle(Bindings.Scaleform.GFxValue.OperatorAssignOverload41ac7e6da6f5aa44(Handle, rhs.Handle)));
    }

    /// <summary><c>Scaleform::GFx::Value::operator=(const char *)</c></summary>
    /// <remarks>The native string storage must remain valid while the value refers to it.</remarks>
    public GFxValue? AssignUtf8Pointer(nint rhs) =>
        ShareLifetime(GFxValue.FromHandle(Bindings.Scaleform.GFxValue.OperatorAssignOverloadaf7355528fa46b8e(Handle, rhs)));

    /// <summary><c>Scaleform::GFx::Value::operator=(const wchar_t *)</c></summary>
    /// <remarks>The native string storage must remain valid while the value refers to it.</remarks>
    public GFxValue? AssignUtf16Pointer(nint rhs) =>
        ShareLifetime(GFxValue.FromHandle(Bindings.Scaleform.GFxValue.OperatorAssignOverload8158c457892977c6(Handle, rhs)));

    /// <summary><c>Scaleform::GFx::Value::operator=(double)</c></summary>
    public GFxValue? OperatorAssign(double rhs) =>
        ShareLifetime(GFxValue.FromHandle(Bindings.Scaleform.GFxValue.OperatorAssignOverloade9af5cfcbdc14c6a(Handle, rhs)));

    /// <summary><c>Scaleform::GFx::Value::operator=(int)</c></summary>
    public GFxValue? OperatorAssign(int rhs) =>
        ShareLifetime(GFxValue.FromHandle(Bindings.Scaleform.GFxValue.OperatorAssignOverload1533e043db3eb1fe(Handle, rhs)));

    /// <summary><c>Scaleform::GFx::Value::operator=(std::nullptr_t)</c></summary>
    public GFxValue? AssignNull() =>
        ShareLifetime(GFxValue.FromHandle(Bindings.Scaleform.GFxValue.OperatorAssignOverloadf70927476ee58c3e(Handle, 0)));

    /// <summary><c>Scaleform::GFx::Value::operator=(unsigned int)</c></summary>
    public GFxValue? OperatorAssign(uint rhs) =>
        ShareLifetime(GFxValue.FromHandle(Bindings.Scaleform.GFxValue.OperatorAssignOverloaddf6fb7823f930707(Handle, rhs)));
}
