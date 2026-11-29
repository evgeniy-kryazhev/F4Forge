namespace F4Forge.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSThread</c>.</summary>
public sealed class BSThread : CommonLibObject
{
    internal BSThread(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSThread? FromHandle(nint address) => address == 0 ? null : new BSThread(address);

    /// <summary><c>RE::BSThread::ThreadProc()</c></summary>
    public uint ThreadProc() =>
        Bindings.BSThread.ThreadProc(Handle);
}
