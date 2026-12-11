#include "examine.h"
#include "../../game_events/vtable_hook.h"
#include "../../diagnostics/store.h"
#include "../../inventory/stacks.h"
#include <REL/Relocation.h>

namespace f4forge::game_events {
namespace {

using Handler = void (*)(RE::ExamineMenu*);
VtableHook<Handler> hook;

// Slot 0x2A of ExamineMenu is CreateModdedInventoryItem.
constexpr std::size_t CreateModdedItemSlot = 0x2A;

// The menu tracks the stack being modified by inventory handle and stack index.
// The item is copied under the inventory lock; no engine pointer is retained.
std::optional<ExaminedItem> ReadExaminedItem(RE::ExamineMenu& menu)
{
    const auto owner = menu.inventorySource.get();
    const auto* inventory = RE::BGSInventoryInterface::GetSingleton();
    if (!owner || inventory == nullptr) {
        return std::nullopt;
    }
    const auto* handled = inventory->RequestInventoryItem(menu.modItem.id);
    if (handled == nullptr || handled->object == nullptr) {
        return std::nullopt;
    }
    const auto item = inventory::FindItem(*owner, handled->object);
    const auto* stack = item ? inventory::StackAt(*item, menu.modStack) : nullptr;
    if (stack == nullptr) {
        return std::nullopt;
    }
    ExaminedItem examined{owner->GetFormID(), item->object->GetFormID(), {}};
    for (const auto& mod : inventory::StateOf(*stack).mods) {
        examined.mods.push_back(mod.modFormId);
    }
    return examined;
}

void OnCreateModdedItem(RE::ExamineMenu* menu) noexcept
{
    ForwardModdedItem(Host(), [&]() -> std::optional<ExaminedItem> {
        return menu != nullptr ? ReadExaminedItem(*menu) : std::nullopt;
    }, [&] {
        hook.Original()(menu);
    });
}

REL::Relocation<std::uintptr_t> Table()
{
    // The table address comes from Address Library, never from a hardcoded address.
    return REL::Relocation<std::uintptr_t>(RE::VTABLE::ExamineMenu[0]);
}

Handler ReadSlot()
{
    return reinterpret_cast<Handler>(diagnostics::CheckVtableSlot(Table().address(), CreateModdedItemSlot));
}

void WriteSlot(Handler handler)
{
    auto table = Table();
    table.write_vfunc(CreateModdedItemSlot, handler);
    if (ReadSlot() != handler) {
        throw std::runtime_error("Cannot write the examine menu vtable slot.");
    }
}

void Detach()
{
    hook.Detach(&OnCreateModdedItem, ReadSlot, WriteSlot);
}

const AdapterRegistration adapter({"examine", [](Runtime& runtime, const Message&) {
    if (runtime.DataReady()) {
        diagnostics::CheckAndInstall("ui.examine", "vtable", [] {
            hook.Attach(&OnCreateModdedItem, ReadSlot, WriteSlot);
        });
    } else {
        Detach();
        diagnostics::Global().Hook("ui.examine", "vtable", "inactive", "Game data is unavailable.");
    }
}, [] {
    Detach();
    diagnostics::Global().Hook("ui.examine", "vtable", "inactive", "Host stopped.");
}});

}
}
