namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSXAudio2Graph</c>.</summary>
public sealed class BSXAudio2Graph : CommonLibObject
{
    internal BSXAudio2Graph(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSXAudio2Graph? FromHandle(nint address) => address == 0 ? null : new BSXAudio2Graph(address);

    /// <summary><c>RE::BSXAudio2Graph::Ctor(bool)</c></summary>
    public BSXAudio2Graph? Ctor(bool @protected)
    {
        var result = Bindings.BSXAudio2Graph.Ctor(Handle, @protected);
        return ShareLifetime(BSXAudio2Graph.FromHandle(result));
    }

    /// <summary><c>RE::BSXAudio2Graph::GetSingleton()</c></summary>
    public static BSXAudio2Graph? GetSingleton()
    {
        var result = Bindings.BSXAudio2Graph.GetSingleton();
        return BSXAudio2Graph.FromHandle(result);
    }

    /// <summary><c>RE::BSXAudio2Graph::OnCriticalError(int)</c></summary>
    public void OnCriticalError(int arg0) =>
        Bindings.BSXAudio2Graph.OnCriticalError(Handle, arg0);

    /// <summary><c>RE::BSXAudio2Graph::OnProcessingPassEnd()</c></summary>
    public void OnProcessingPassEnd() =>
        Bindings.BSXAudio2Graph.OnProcessingPassEnd(Handle);

    /// <summary><c>RE::BSXAudio2Graph::OnProcessingPassStart()</c></summary>
    public void OnProcessingPassStart() =>
        Bindings.BSXAudio2Graph.OnProcessingPassStart(Handle);
}
