namespace F4Forge.AI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSNavmeshInfoMap</c>.</summary>
public sealed class BSNavmeshInfoMap : CommonLibObject
{
    internal BSNavmeshInfoMap(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSNavmeshInfoMap? FromHandle(nint address) => address == 0 ? null : new BSNavmeshInfoMap(address);

    /// <summary><c>RE::BSNavmeshInfoMap::BuildListOfConnectedInfos(const RE::BSNavmeshInfo*, RE::BSTArray&lt;RE::BSNavmeshInfo *, RE::BSTArrayHeapAllocator&gt; *)</c></summary>
    public void BuildListOfConnectedInfos(nint navMeshInfo, nint returnArray) =>
        Bindings.BSNavmeshInfoMap.BuildListOfConnectedInfos(Handle, navMeshInfo, returnArray);

    /// <summary><c>RE::BSNavmeshInfoMap::ForEach(RE::BSNavmeshInfoMap::IVisitor &amp;)</c></summary>
    public void ForEach(nint visitor) =>
        Bindings.BSNavmeshInfoMap.ForEach(Handle, visitor);

    /// <summary><c>RE::BSNavmeshInfoMap::GetAllNavMeshInfo(RE::BSTArray&lt;RE::BSNavmeshInfo *, RE::BSTArrayHeapAllocator&gt; *)</c></summary>
    public void GetAllNavMeshInfo(nint returnArray) =>
        Bindings.BSNavmeshInfoMap.GetAllNavMeshInfo(Handle, returnArray);

    /// <summary><c>RE::BSNavmeshInfoMap::GetNavMeshInfoFixID(unsigned int)</c></summary>
    public nint GetNavMeshInfoFixID(uint navMeshID) =>
        Bindings.BSNavmeshInfoMap.GetNavMeshInfoFixID(Handle, navMeshID);

    /// <summary><c>RE::BSNavmeshInfoMap::GetNavmeshInfo(unsigned int)</c></summary>
    public nint GetNavmeshInfo(uint navMeshID) =>
        Bindings.BSNavmeshInfoMap.GetNavmeshInfo(Handle, navMeshID);
}
