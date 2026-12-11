#pragma once

#include "../extensions/transport.h"
#include <limits>
#include <stdexcept>
#include <string>

// Resolution of inventory owners and items shared by the inventory routes.
namespace f4forge::inventory {

inline std::uint64_t PositiveInteger(const DataValue& arguments, const char* name, std::uint64_t maximum)
{
    const auto& value = arguments.at(name);
    if (!value.is_number_integer() || (!value.is_number_unsigned() && value.get<std::int64_t>() <= 0)) {
        throw std::invalid_argument(std::string(name) + " must be a positive integer.");
    }
    const auto number = value.get<std::uint64_t>();
    if (number == 0 || number > maximum) {
        throw std::invalid_argument(std::string(name) + " is out of range.");
    }
    return number;
}

struct InventoryTarget {
    RE::NiPointer<RE::TESObjectREFR> owner;
    RE::TESBoundObject* item;
};

constexpr bool IsInventoryItem(RE::ENUM_FORM_ID type, bool carryableLight = false) noexcept
{
    using enum RE::ENUM_FORM_ID;
    switch (type) {
    case kALCH:
    case kAMMO:
    case kARMO:
    case kBOOK:
    case kINGR:
    case kKEYM:
    case kMISC:
    case kNOTE:
    case kSCRL:
    case kSLGM:
    case kWEAP:
        return true;
    case kLIGH:
        return carryableLight;
    default:
        return false;
    }
}

static_assert(IsInventoryItem(RE::ENUM_FORM_ID::kMISC));
static_assert(!IsInventoryItem(RE::ENUM_FORM_ID::kSTAT));
static_assert(!IsInventoryItem(RE::ENUM_FORM_ID::kLVLI));
static_assert(!IsInventoryItem(RE::ENUM_FORM_ID::kLIGH));
static_assert(IsInventoryItem(RE::ENUM_FORM_ID::kLIGH, true));

// Resolves {formId, session} to a live container or actor reference.
inline RE::NiPointer<RE::TESObjectREFR> ResolveOwner(Channel& channel, const DataValue& arguments)
{
    extensions::RequireGameThread();
    constexpr auto maxFormId = std::numeric_limits<std::uint32_t>::max();
    const auto ownerId = static_cast<std::uint32_t>(PositiveInteger(arguments, "formId", maxFormId));
    const auto session = PositiveInteger(arguments, "session", std::numeric_limits<std::uint64_t>::max());

    // The owner belongs to this generation. Reuse the forms module's world and session check.
    const auto description = extensions::Call(channel, "forms.describe", {{"formId", ownerId}, {"session", session}});
    if (description.is_null()) {
        throw std::invalid_argument("Inventory owner no longer exists: " + std::to_string(ownerId));
    }
    RE::NiPointer<RE::TESObjectREFR> owner(RE::TESForm::GetFormByID<RE::TESObjectREFR>(ownerId));
    const auto* base = owner ? owner->GetObjectReference() : nullptr;
    if (base == nullptr || base->As<RE::TESContainer>() == nullptr || owner->IsDeleted()) {
        throw std::invalid_argument("Inventory owner must be a live container or actor reference: " + std::to_string(ownerId));
    }
    return owner;
}

// Resolves {formId, session, itemFormId} to an owner and a supported base item.
inline InventoryTarget ResolveTarget(Channel& channel, const DataValue& arguments)
{
    extensions::RequireGameThread();
    constexpr auto maxFormId = std::numeric_limits<std::uint32_t>::max();
    PositiveInteger(arguments, "formId", maxFormId);
    const auto itemId = static_cast<std::uint32_t>(PositiveInteger(arguments, "itemFormId", maxFormId));
    auto owner = ResolveOwner(channel, arguments);
    auto* item = RE::TESForm::GetFormByID<RE::TESBoundObject>(itemId);
    if (item == nullptr || item->IsDeleted()) {
        throw std::invalid_argument("Inventory item does not resolve to an existing base object: " + std::to_string(itemId));
    }
    constexpr std::uint32_t canBeCarried = 0x2; // LIGH DATA flag.
    const auto* light = item->As<RE::TESObjectLIGH>();
    const bool carryableLight = light != nullptr && (light->data.flags & canBeCarried) != 0;
    if (!IsInventoryItem(item->GetFormType(), carryableLight)) {
        throw std::invalid_argument("Form is not a supported inventory item: " + std::to_string(itemId));
    }
    return {std::move(owner), item};
}

}
