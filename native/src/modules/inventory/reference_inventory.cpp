#include "reference_inventory_routes.h"
#include "target.h"
#include "components.h"

namespace f4forge::inventory {
namespace {

// Resolves {formId, session} to any live reference, with or without an inventory.
RE::NiPointer<RE::TESObjectREFR> ResolveReference(Channel& channel, const DataValue& arguments)
{
    extensions::RequireGameThread();
    const auto formId = forms::RequiredFormId(arguments, "formId");
    const auto session = forms::RequiredSession(arguments, "session");
    // Reuse the forms module's world and session check.
    if (extensions::Call(channel, "forms.describe", {{"formId", formId}, {"session", session}}).is_null()) {
        throw std::invalid_argument("Reference no longer exists: " + std::to_string(formId));
    }
    RE::NiPointer<RE::TESObjectREFR> reference(RE::TESForm::GetFormByID<RE::TESObjectREFR>(formId));
    if (reference == nullptr || reference->IsDeleted()) {
        throw std::invalid_argument("Form is not a live reference: " + std::to_string(formId));
    }
    return reference;
}

// The arguments that name another container of the same session as the inventory owner.
DataValue OwnerArguments(const DataValue& arguments, std::uint32_t formId)
{
    auto owner = arguments;
    owner["formId"] = formId;
    return owner;
}

RE::NiPointer<RE::TESObjectREFR> OptionalOwner(Channel& channel, const DataValue& arguments, std::optional<std::uint32_t> formId)
{
    return formId ? ResolveOwner(channel, OwnerArguments(arguments, *formId)) : nullptr;
}

ReferenceInventoryBackend Engine(Channel& channel)
{
    ReferenceInventoryBackend backend;
    backend.addInventoryItem = [&channel](const DataValue& arguments, std::int32_t count, std::optional<std::uint32_t> sourceFormId) {
        const auto target = ResolveTarget(channel, arguments);
        const auto source = OptionalOwner(channel, arguments, sourceFormId);
        target.owner->AddInventoryItem(target.item, nullptr, static_cast<std::uint32_t>(count), source.get(), nullptr, nullptr);
    };
    backend.addWornItem = [&channel](const DataValue& arguments, std::int32_t count, bool forceEquip) {
        const auto target = ResolveTarget(channel, arguments);
        return target.owner->AddWornItem(target.item, nullptr, count, forceEquip, RE::BGSEquipIndex{0});
    };
    backend.setEquipLocked = [&channel](const DataValue& arguments, bool locked) {
        const auto target = ResolveTarget(channel, arguments);
        target.owner->SetEquipStateLocked(target.item, locked);
    };
    backend.removeAllWorn = [&channel](const DataValue& arguments) {
        ResolveOwner(channel, arguments)->RemoveAllObjectsWorn();
    };
    backend.sendContainerChanged = [&channel](const DataValue& arguments, const ContainerChange& change) {
        // The event is sent by the receiving container, or by the old one when items leave the world.
        const auto senderId = change.newContainerFormId ? *change.newContainerFormId : *change.oldContainerFormId;
        auto senderArguments = OwnerArguments(arguments, senderId);
        senderArguments["itemFormId"] = change.itemFormId;
        const auto target = ResolveTarget(channel, senderArguments);
        RE::NiPointer<RE::TESObjectREFR> oldContainer = target.owner;
        RE::NiPointer<RE::TESObjectREFR> newContainer;
        if (change.newContainerFormId) {
            newContainer = target.owner;
            oldContainer = OptionalOwner(channel, arguments, change.oldContainerFormId);
        }
        constexpr std::uint32_t noReference = 0;
        constexpr std::uint16_t noUniqueId = 0;
        target.owner->SendContainerChangedEvent(oldContainer.get(), newContainer.get(), target.item, change.count, noReference, noUniqueId);
    };
    backend.weightInContainer = [&channel](const DataValue& arguments) {
        return ResolveReference(channel, arguments)->GetWeightInContainer();
    };
    backend.hasContainer = [&channel](const DataValue& arguments) {
        return ResolveReference(channel, arguments)->HasContainer() != nullptr;
    };
    return backend;
}

std::unique_ptr<ReferenceInventoryRoutes> routes;
const ComponentRegistration component({"inventory.reference_inventory",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<ReferenceInventoryRoutes>(channel, Engine(channel));
    },
    [] {
        routes.reset();
    }});

}
}
