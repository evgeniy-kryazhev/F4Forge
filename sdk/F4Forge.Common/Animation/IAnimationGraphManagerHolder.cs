namespace F4Forge.Animation;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::IAnimationGraphManagerHolder</c>.</summary>
public sealed class IAnimationGraphManagerHolder : CommonLibObject
{
    internal IAnimationGraphManagerHolder(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IAnimationGraphManagerHolder? FromHandle(nint address) => address == 0 ? null : new IAnimationGraphManagerHolder(address);

    /// <summary><c>RE::IAnimationGraphManagerHolder::ConstructAnimationGraph(RE::BSTSmartPointer&lt;RE::BShkbAnimationGraph, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool ConstructAnimationGraph(nint animGraph) =>
        Bindings.IAnimationGraphManagerHolder.ConstructAnimationGraph(Handle, animGraph);

    /// <summary><c>RE::IAnimationGraphManagerHolder::CreateAnimationChannels(RE::BSTArray&lt;RE::BSTSmartPointer&lt;RE::BSAnimationGraphChannel, RE::BSTSmartPointerIntrusiveRefCount&gt;, RE::BSScrapArrayAllocator&gt; &amp;)</c></summary>
    public bool CreateAnimationChannels(nint channels) =>
        Bindings.IAnimationGraphManagerHolder.CreateAnimationChannels(Handle, channels);

    /// <summary><c>RE::IAnimationGraphManagerHolder::DoFailedToLoadGraph() const</c></summary>
    public void DoFailedToLoadGraph() =>
        Bindings.IAnimationGraphManagerHolder.DoFailedToLoadGraph(Handle);

    /// <summary><c>RE::IAnimationGraphManagerHolder::EventSuccessfullyProcessed()</c></summary>
    public void EventSuccessfullyProcessed() =>
        Bindings.IAnimationGraphManagerHolder.EventSuccessfullyProcessed(Handle);

    /// <summary><c>RE::IAnimationGraphManagerHolder::GetAnimationGraphManagerImpl(RE::BSTSmartPointer&lt;RE::BSAnimationGraphManager, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool GetAnimationGraphManagerImpl(nint animGraphMgr) =>
        Bindings.IAnimationGraphManagerHolder.GetAnimationGraphManagerImpl(Handle, animGraphMgr);

    /// <summary><c>RE::IAnimationGraphManagerHolder::GetGraphVariableCacheSize() const</c></summary>
    public uint GetGraphVariableCacheSize() =>
        Bindings.IAnimationGraphManagerHolder.GetGraphVariableCacheSize(Handle);

    /// <summary><c>RE::IAnimationGraphManagerHolder::GetGraphVariableImpl(unsigned int, bool &amp;) const</c></summary>
    public unsafe bool GetGraphVariableImpl(uint graphVarID, ref bool @out)
    {
        fixed (bool* outPointer = &@out)
        {
            return Bindings.IAnimationGraphManagerHolder.GetGraphVariableImplOverloadc0aa17c5087c2df4(
                Handle,
                graphVarID,
                (nint)outPointer);
        }
    }

    /// <summary><c>RE::IAnimationGraphManagerHolder::GetGraphVariableImpl(unsigned int, float &amp;) const</c></summary>
    public unsafe bool GetGraphVariableImpl(uint graphVarID, ref float @out)
    {
        fixed (float* outPointer = &@out)
        {
            return Bindings.IAnimationGraphManagerHolder.GetGraphVariableImplOverload83859d0edd3a5a1a(
                Handle,
                graphVarID,
                (nint)outPointer);
        }
    }

    /// <summary><c>RE::IAnimationGraphManagerHolder::GetGraphVariableImpl(unsigned int, int &amp;) const</c></summary>
    public unsafe bool GetGraphVariableImpl(uint graphVarID, ref int @out)
    {
        fixed (int* outPointer = &@out)
        {
            return Bindings.IAnimationGraphManagerHolder.GetGraphVariableImplOverloaddca21160fdab7bb1(
                Handle,
                graphVarID,
                (nint)outPointer);
        }
    }

    /// <summary><c>RE::IAnimationGraphManagerHolder::GetGraphVariableImplBool(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, bool &amp;) const</c></summary>
    public unsafe bool GetGraphVariableImplBool(DetailBSFixedStringOfCharAndFalse variable, ref bool @out)
    {
        ArgumentNullException.ThrowIfNull(variable);

        fixed (bool* outPointer = &@out)
        {
            return Bindings.IAnimationGraphManagerHolder.GetGraphVariableImplBool(Handle, variable.Handle, (nint)outPointer);
        }
    }

    /// <summary><c>RE::IAnimationGraphManagerHolder::GetGraphVariableImplFloat(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, float &amp;) const</c></summary>
    public unsafe bool GetGraphVariableImplFloat(DetailBSFixedStringOfCharAndFalse variable, ref float @out)
    {
        ArgumentNullException.ThrowIfNull(variable);

        fixed (float* outPointer = &@out)
        {
            return Bindings.IAnimationGraphManagerHolder.GetGraphVariableImplFloat(Handle, variable.Handle, (nint)outPointer);
        }
    }

    /// <summary><c>RE::IAnimationGraphManagerHolder::GetGraphVariableImplInt(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, int &amp;) const</c></summary>
    public unsafe bool GetGraphVariableImplInt(DetailBSFixedStringOfCharAndFalse variable, ref int @out)
    {
        ArgumentNullException.ThrowIfNull(variable);

        fixed (int* outPointer = &@out)
        {
            return Bindings.IAnimationGraphManagerHolder.GetGraphVariableImplInt(Handle, variable.Handle, (nint)outPointer);
        }
    }

    /// <summary><c>RE::IAnimationGraphManagerHolder::InitializeAnimationGraphVariables(const RE::BSTSmartPointer&lt;RE::BShkbAnimationGraph, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool InitializeAnimationGraphVariables(nint newGraph) =>
        Bindings.IAnimationGraphManagerHolder.InitializeAnimationGraphVariables(Handle, newGraph);

    /// <summary><c>RE::IAnimationGraphManagerHolder::ModifyInitialAnimationStateImpl(bool)</c></summary>
    public void ModifyInitialAnimationStateImpl(bool arg0) =>
        Bindings.IAnimationGraphManagerHolder.ModifyInitialAnimationStateImpl(Handle, arg0);

    /// <summary><c>RE::IAnimationGraphManagerHolder::NotifyAnimationGraphImpl(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool NotifyAnimationGraphImpl(DetailBSFixedStringOfCharAndFalse eventName)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        return Bindings.IAnimationGraphManagerHolder.NotifyAnimationGraphImpl(Handle, eventName.Handle);
    }

    /// <summary><c>RE::IAnimationGraphManagerHolder::PopulateGraphNodesToTarget(RE::BSTArray&lt;RE::NiAVObject *, RE::BSScrapArrayAllocator&gt; &amp;) const</c></summary>
    public bool PopulateGraphNodesToTarget(nint nodesToAnimate) =>
        Bindings.IAnimationGraphManagerHolder.PopulateGraphNodesToTarget(Handle, nodesToAnimate);

    /// <summary><c>RE::IAnimationGraphManagerHolder::PostChangeAnimationManager(const RE::BSTSmartPointer&lt;RE::BSAnimationGraphManager, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSAnimationGraphManager, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void PostChangeAnimationManager(nint newAnimGraphMgr, nint oldAnimGraphMgr) =>
        Bindings.IAnimationGraphManagerHolder.PostChangeAnimationManager(Handle, newAnimGraphMgr, oldAnimGraphMgr);

    /// <summary><c>RE::IAnimationGraphManagerHolder::PostCreateAnimationGraphManager(RE::BSTSmartPointer&lt;RE::BSAnimationGraphManager, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void PostCreateAnimationGraphManager(nint animGraphMgr) =>
        Bindings.IAnimationGraphManagerHolder.PostCreateAnimationGraphManager(Handle, animGraphMgr);

    /// <summary><c>RE::IAnimationGraphManagerHolder::PostLoadAnimationGraphManager(const RE::BSTSmartPointer&lt;RE::BSAnimationGraphManager, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void PostLoadAnimationGraphManager(nint animGraphMgr) =>
        Bindings.IAnimationGraphManagerHolder.PostLoadAnimationGraphManager(Handle, animGraphMgr);

    /// <summary><c>RE::IAnimationGraphManagerHolder::PostUpdateAnimationGraphManager(const RE::BSTSmartPointer&lt;RE::BSAnimationGraphManager, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public void PostUpdateAnimationGraphManager(nint animGraphMgr) =>
        Bindings.IAnimationGraphManagerHolder.PostUpdateAnimationGraphManager(Handle, animGraphMgr);

    /// <summary><c>RE::IAnimationGraphManagerHolder::PreLoadAnimationGraphManager(const RE::BSTSmartPointer&lt;RE::BSAnimationGraphManager, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void PreLoadAnimationGraphManager(nint animGraphMgr) =>
        Bindings.IAnimationGraphManagerHolder.PreLoadAnimationGraphManager(Handle, animGraphMgr);

    /// <summary><c>RE::IAnimationGraphManagerHolder::PreUpdateAnimationGraphManager(const RE::BSTSmartPointer&lt;RE::BSAnimationGraphManager, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public void PreUpdateAnimationGraphManager(nint animGraphMgr) =>
        Bindings.IAnimationGraphManagerHolder.PreUpdateAnimationGraphManager(Handle, animGraphMgr);

    /// <summary><c>RE::IAnimationGraphManagerHolder::RevertAnimationGraphManager(bool)</c></summary>
    public bool RevertAnimationGraphManager(bool performModifyInitialAnimationStateC) =>
        Bindings.IAnimationGraphManagerHolder.RevertAnimationGraphManager(Handle, performModifyInitialAnimationStateC);

    /// <summary><c>RE::IAnimationGraphManagerHolder::SetAnimationGraphManagerImpl(const RE::BSTSmartPointer&lt;RE::BSAnimationGraphManager, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool SetAnimationGraphManagerImpl(nint animGraphMgr) =>
        Bindings.IAnimationGraphManagerHolder.SetAnimationGraphManagerImpl(Handle, animGraphMgr);

    /// <summary><c>RE::IAnimationGraphManagerHolder::SetGraphVariableBool(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, bool)</c></summary>
    public bool SetGraphVariableBool(DetailBSFixedStringOfCharAndFalse variable, bool @var)
    {
        ArgumentNullException.ThrowIfNull(variable);

        return Bindings.IAnimationGraphManagerHolder.SetGraphVariableBool(Handle, variable.Handle, @var);
    }

    /// <summary><c>RE::IAnimationGraphManagerHolder::SetGraphVariableFloat(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, float)</c></summary>
    public bool SetGraphVariableFloat(DetailBSFixedStringOfCharAndFalse variable, float @var)
    {
        ArgumentNullException.ThrowIfNull(variable);

        return Bindings.IAnimationGraphManagerHolder.SetGraphVariableFloat(Handle, variable.Handle, @var);
    }

    /// <summary><c>RE::IAnimationGraphManagerHolder::SetGraphVariableInt(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, int)</c></summary>
    public bool SetGraphVariableInt(DetailBSFixedStringOfCharAndFalse variable, int @var)
    {
        ArgumentNullException.ThrowIfNull(variable);

        return Bindings.IAnimationGraphManagerHolder.SetGraphVariableInt(Handle, variable.Handle, @var);
    }

    /// <summary><c>RE::IAnimationGraphManagerHolder::SetupAnimEventSinks(const RE::BSTSmartPointer&lt;RE::BShkbAnimationGraph, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool SetupAnimEventSinks(nint newGraph) =>
        Bindings.IAnimationGraphManagerHolder.SetupAnimEventSinks(Handle, newGraph);

    /// <summary><c>RE::IAnimationGraphManagerHolder::ShouldUpdateAnimation()</c></summary>
    public bool ShouldUpdateAnimation() =>
        Bindings.IAnimationGraphManagerHolder.ShouldUpdateAnimation(Handle);
}
