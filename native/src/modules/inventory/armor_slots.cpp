#include "armor_slot_routes.h"
#include "../forms/engine.h"
#include "components.h"

namespace f4forge::inventory {
namespace {

RE::TESObjectARMO& Armor(std::uint32_t formId)
{
    auto* armor = RE::TESForm::GetFormByID<RE::TESObjectARMO>(formId);
    if (armor == nullptr || armor->IsDeleted()) {
        throw std::invalid_argument("Form is not an existing armor: " + std::to_string(formId));
    }
    return *armor;
}

ArmorSlotBackend Engine()
{
    ArmorSlotBackend backend;
    backend.overlap = [](std::uint32_t armorFormId, std::uint32_t otherArmorFormId) {
        return RE::PipboyInventoryUtils::DoSlotsOverlap(&Armor(armorFormId), &Armor(otherArmorFormId));
    };
    return backend;
}

std::unique_ptr<ArmorSlotRoutes> routes;
const ComponentRegistration component({"inventory.armor_slots",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<ArmorSlotRoutes>(channel, forms::World(), Engine());
    },
    [] {
        routes.reset();
    }});

}
}
