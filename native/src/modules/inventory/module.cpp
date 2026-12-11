#include "../extensions/transport.h"
#include "components.h"
#include <limits>

namespace f4forge::inventory {
namespace {

std::uint64_t PositiveInteger(const DataValue& arguments, const char* name, std::uint64_t maximum)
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

InventoryTarget ResolveTarget(Channel& channel, const DataValue& arguments)
{
    extensions::RequireGameThread();
    constexpr auto maxFormId = std::numeric_limits<std::uint32_t>::max();
    const auto ownerId = static_cast<std::uint32_t>(PositiveInteger(arguments, "formId", maxFormId));
    const auto itemId = static_cast<std::uint32_t>(PositiveInteger(arguments, "itemFormId", maxFormId));
    const auto session = PositiveInteger(arguments, "session", std::numeric_limits<std::uint64_t>::max());

    // Both IDs belong to this generation. Reuse the forms module's world and session check.
    const auto description = extensions::Call(channel, "forms.describe", {{"formId", ownerId}, {"session", session}});
    if (description.is_null()) {
        throw std::invalid_argument("Inventory owner no longer exists: " + std::to_string(ownerId));
    }
    const RE::NiPointer<RE::TESObjectREFR> owner(RE::TESForm::GetFormByID<RE::TESObjectREFR>(ownerId));
    const auto* base = owner ? owner->GetObjectReference() : nullptr;
    if (base == nullptr || base->As<RE::TESContainer>() == nullptr || owner->IsDeleted()) {
        throw std::invalid_argument("Inventory owner must be a live container or actor reference: " + std::to_string(ownerId));
    }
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
    return {owner, item};
}

class InventoryRoutes final {
public:
    explicit InventoryRoutes(Channel& channel) : channel_(channel)
    {
        read_ = channel_.Add("inventory.item_count", [&channel](const DataValue& arguments) -> DataValue {
            const auto target = ResolveTarget(channel, arguments);
            std::uint32_t count = 0;
            if (!target.owner->GetItemCount(count, target.item, false)) {
                return nullptr;
            }
            return count;
        });
        try {
            add_ = channel_.Add("inventory.add_item", [&channel](const DataValue& arguments) -> DataValue {
                const auto count = static_cast<std::int32_t>(
                    PositiveInteger(arguments, "count", std::numeric_limits<std::int32_t>::max()));
                const auto target = ResolveTarget(channel, arguments);
                target.owner->AddObjectToContainer(target.item, {}, count, nullptr, RE::ITEM_REMOVE_REASON::kNone);
                return true;
            });
        } catch (...) {
            channel_.Remove(read_);
            throw;
        }
    }

    ~InventoryRoutes()
    {
        channel_.Remove(add_);
        channel_.Remove(read_);
    }

    InventoryRoutes(const InventoryRoutes&) = delete;
    InventoryRoutes& operator=(const InventoryRoutes&) = delete;

private:
    Channel& channel_;
    std::uint64_t read_;
    std::uint64_t add_;
};

std::unique_ptr<InventoryRoutes> routes;
const ComponentRegistration component({"inventory",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<InventoryRoutes>(channel);
    },
    [] {
        routes.reset();
    }});

}
}
