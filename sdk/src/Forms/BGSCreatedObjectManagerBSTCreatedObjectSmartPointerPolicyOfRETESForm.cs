namespace F4Forge.Forms;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BGSCreatedObjectManager::BSTCreatedObjectSmartPointerPolicy&lt;RE::TESForm&gt;</c>.</summary>
public static class BGSCreatedObjectManagerBSTCreatedObjectSmartPointerPolicyOfRETESForm
{
    /// <summary><c>RE::BGSCreatedObjectManager::BSTCreatedObjectSmartPointerPolicy&lt;RE::TESForm&gt;::Acquire(RE::TESForm*)</c></summary>
    public static void Acquire(TESForm? ptr) =>
        Bindings.BGSCreatedObjectManagerBSTCreatedObjectSmartPointerPolicyOfRETESForm.Acquire(ptr?.Handle ?? 0);

    /// <summary><c>RE::BGSCreatedObjectManager::BSTCreatedObjectSmartPointerPolicy&lt;RE::TESForm&gt;::Release(RE::TESForm*)</c></summary>
    public static void Release(TESForm? ptr) =>
        Bindings.BGSCreatedObjectManagerBSTCreatedObjectSmartPointerPolicyOfRETESForm.Release(ptr?.Handle ?? 0);
}
