namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.Magic;

/// <summary>Operations on <c>RE::BGSCreatedObjectManager::BSTCreatedObjectSmartPointerPolicy&lt;RE::AlchemyItem&gt;</c>.</summary>
public static class BGSCreatedObjectManagerBSTCreatedObjectSmartPointerPolicyOfREAlchemyItem
{
    /// <summary><c>RE::BGSCreatedObjectManager::BSTCreatedObjectSmartPointerPolicy&lt;RE::AlchemyItem&gt;::Acquire(RE::AlchemyItem*)</c></summary>
    public static void Acquire(AlchemyItem? ptr) =>
        Bindings.BGSCreatedObjectManagerBSTCreatedObjectSmartPointerPolicyOfREAlchemyItem.Acquire(ptr?.Handle ?? 0);

    /// <summary><c>RE::BGSCreatedObjectManager::BSTCreatedObjectSmartPointerPolicy&lt;RE::AlchemyItem&gt;::Release(RE::AlchemyItem*)</c></summary>
    public static void Release(AlchemyItem? ptr) =>
        Bindings.BGSCreatedObjectManagerBSTCreatedObjectSmartPointerPolicyOfREAlchemyItem.Release(ptr?.Handle ?? 0);
}
