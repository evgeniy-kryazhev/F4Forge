namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::GameVM</c>.</summary>
public sealed class GameVM : CommonLibObject
{
    internal GameVM(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameVM? FromHandle(nint address) => address == 0 ? null : new GameVM(address);

    /// <summary><c>RE::GameVM::GetSingleton()</c></summary>
    public static GameVM? GetSingleton()
    {
        var result = Bindings.GameVM.GetSingleton();
        return GameVM.FromHandle(result);
    }

    /// <summary><c>RE::GameVM::GetVM() const</c></summary>
    public NativeValue GetVM() =>
        Bindings.GameVM.GetVM(Handle);

    /// <summary><c>RE::GameVM::QueuePostRenderCall(const RE::BSTSmartPointer&lt;RE::GameScript::DelayFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public bool QueuePostRenderCall(nint functor) =>
        Bindings.GameVM.QueuePostRenderCall(Handle, functor);

    /// <summary><c>RE::GameVM::RegisterForAllGameEvents()</c></summary>
    public void RegisterForAllGameEvents() =>
        Bindings.GameVM.RegisterForAllGameEvents(Handle);

    /// <summary><c>RE::GameVM::SendEventToObjectAndRelated(unsigned long long, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const std::function&lt;bool (RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;)&gt; &amp;, const std::function&lt;bool (const RE::BSTSmartPointer&lt;RE::BSScript::Object&gt; &amp;)&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void SendEventToObjectAndRelated(
        ulong @object,
        DetailBSFixedStringOfCharAndFalse eventName,
        nint args,
        nint filter,
        nint callback)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        Bindings.GameVM.SendEventToObjectAndRelated(Handle, @object, eventName.Handle, args, filter, callback);
    }

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveGameScriptStatsEvent() =>
        Events.GameScriptStatsEvent.ObserveGameVM(Handle);
}
