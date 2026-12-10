namespace F4Forge.Net.Plugins;

// A removal barrier that can be joined from the dispatch lane itself.
internal interface IConcurrentDisposal
{
    void JoinDisposal();
}
