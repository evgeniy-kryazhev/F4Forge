namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::Array</c>.</summary>
public sealed class BSScriptArray : CommonLibObject
{
    internal BSScriptArray(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptArray? FromHandle(nint address) => address == 0 ? null : new BSScriptArray(address);

    /// <summary><c>RE::BSScript::Array::back()</c></summary>
    public BSScriptVariable BackOverloadccc8a5c6e7386a5()
    {
        var result = Bindings.BSScriptArray.BackOverloadccc8a5c6e7386a5(Handle);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Array::back() const</c></summary>
    public BSScriptVariable Back()
    {
        var result = Bindings.BSScriptArray.BackOverloade0fca6350c7a57fa(Handle);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Array::begin()</c></summary>
    public BSScriptVariable? Begin()
    {
        var result = Bindings.BSScriptArray.BeginOverloadd03e848a792805e1(Handle);
        return ShareLifetime(BSScriptVariable.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::Array::begin() const</c></summary>
    public BSScriptVariable? BeginReadOnly()
    {
        var result = Bindings.BSScriptArray.BeginOverload1a659c545d0ff69e(Handle);
        return ShareLifetime(BSScriptVariable.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::Array::cbegin() const</c></summary>
    public BSScriptVariable? Cbegin()
    {
        var result = Bindings.BSScriptArray.Cbegin(Handle);
        return ShareLifetime(BSScriptVariable.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::Array::cend() const</c></summary>
    public BSScriptVariable? Cend()
    {
        var result = Bindings.BSScriptArray.Cend(Handle);
        return ShareLifetime(BSScriptVariable.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::Array::crbegin() const</c></summary>
    public NativeValue Crbegin() =>
        Bindings.BSScriptArray.Crbegin(Handle);

    /// <summary><c>RE::BSScript::Array::crend() const</c></summary>
    public NativeValue Crend() =>
        Bindings.BSScriptArray.Crend(Handle);

    /// <summary><c>RE::BSScript::Array::data()</c></summary>
    public BSScriptVariable? Data()
    {
        var result = Bindings.BSScriptArray.DataOverload9ce1f02877efc14a(Handle);
        return ShareLifetime(BSScriptVariable.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::Array::data() const</c></summary>
    public BSScriptVariable? DataReadOnly()
    {
        var result = Bindings.BSScriptArray.DataOverload424220ecabbc5435(Handle);
        return ShareLifetime(BSScriptVariable.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::Array::empty() const</c></summary>
    public bool Empty() =>
        Bindings.BSScriptArray.Empty(Handle);

    /// <summary><c>RE::BSScript::Array::end()</c></summary>
    public BSScriptVariable? End()
    {
        var result = Bindings.BSScriptArray.EndOverload2fd0ef6b7799686d(Handle);
        return ShareLifetime(BSScriptVariable.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::Array::end() const</c></summary>
    public BSScriptVariable? EndReadOnly()
    {
        var result = Bindings.BSScriptArray.EndOverload5bde054e6497b3a2(Handle);
        return ShareLifetime(BSScriptVariable.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::Array::front()</c></summary>
    public BSScriptVariable Front()
    {
        var result = Bindings.BSScriptArray.FrontOverload3630ad29539d9bcb(Handle);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Array::front() const</c></summary>
    public BSScriptVariable FrontReadOnly()
    {
        var result = Bindings.BSScriptArray.FrontOverload184b1c4f69d93460(Handle);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Array::max_size() const</c></summary>
    public uint MaxSize() =>
        Bindings.BSScriptArray.MaxSize(Handle);

    /// <summary><c>RE::BSScript::Array::operator[](unsigned int)</c></summary>
    public BSScriptVariable OperatorIndex(uint pos)
    {
        var result = Bindings.BSScriptArray.OperatorIndexOverload1c92599358003d00(Handle, pos);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Array::operator[](unsigned int) const</c></summary>
    public BSScriptVariable OperatorIndexReadOnly(uint pos)
    {
        var result = Bindings.BSScriptArray.OperatorIndexOverloadfcf42d88c77bc973(Handle, pos);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Array::rbegin()</c></summary>
    public NativeValue Rbegin() =>
        Bindings.BSScriptArray.RbeginOverload12bd2a614ae026b1(Handle);

    /// <summary><c>RE::BSScript::Array::rbegin() const</c></summary>
    public NativeValue RbeginReadOnly() =>
        Bindings.BSScriptArray.RbeginOverload348e9ece25e0196e(Handle);

    /// <summary><c>RE::BSScript::Array::rend()</c></summary>
    public NativeValue Rend() =>
        Bindings.BSScriptArray.RendOverload50dc227d9e0d5bbd(Handle);

    /// <summary><c>RE::BSScript::Array::rend() const</c></summary>
    public NativeValue RendReadOnly() =>
        Bindings.BSScriptArray.RendOverload33492134128a09f2(Handle);

    /// <summary><c>RE::BSScript::Array::size() const</c></summary>
    public uint Size() =>
        Bindings.BSScriptArray.Size(Handle);

    /// <summary><c>RE::BSScript::Array::type() const</c></summary>
    public uint Type() =>
        Bindings.BSScriptArray.Type(Handle);

    /// <summary><c>RE::BSScript::Array::type_info()</c></summary>
    public BSScriptTypeInfo TypeInfo()
    {
        var result = Bindings.BSScriptArray.TypeInfoOverloadea14cd89c3b459a9(Handle);
        return ShareLifetime(new BSScriptTypeInfo(result));
    }

    /// <summary><c>RE::BSScript::Array::type_info() const</c></summary>
    public BSScriptTypeInfo TypeInfoReadOnly()
    {
        var result = Bindings.BSScriptArray.TypeInfoOverload38155b8258deb8a6(Handle);
        return ShareLifetime(new BSScriptTypeInfo(result));
    }
}
