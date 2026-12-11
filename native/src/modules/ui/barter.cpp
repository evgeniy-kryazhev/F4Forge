#include "../extensions/transport.h"
#include "../scaleform/conversion.h"
#include "components.h"
#include <array>
#include <cstring>
#include <exception>
#include <limits>

namespace f4forge::ui
{
namespace
{
using Scaleform::GFx::Value;
using RE::UI_MESSAGE_TYPE;

Scaleform::Ptr<RE::BarterMenu> FindBarterMenu()
{
    const auto* ui = RE::UI::GetSingleton();
    const auto menu = ui != nullptr ? ui->GetMenu(RE::BarterMenu::MENU_NAME) : nullptr;
    if (!menu || !menu->OnStack())
    {
        return nullptr;
    }
    return Scaleform::Ptr<RE::BarterMenu>{RE::fallout_cast<RE::BarterMenu*>(menu.get())};
}

std::uint32_t ReadUnsigned(const DataValue& arguments, const char* name)
{
    const auto& value = arguments.at(name);
    if (value.is_number_integer() &&
        (value.is_number_unsigned() || value.get<std::int64_t>() >= 0))
    {
        const auto number = value.get<std::uint64_t>();
        if (number <= (std::numeric_limits<std::uint32_t>::max)())
        {
            return static_cast<std::uint32_t>(number);
        }
    }
    throw std::invalid_argument(std::string(name) + " must be an unsigned 32-bit integer.");
}

std::int32_t ReadCapsDifferential(const DataValue& arguments)
{
    const auto& value = arguments.at("capsDifferential");
    constexpr auto minimum = (std::numeric_limits<std::int32_t>::min)();
    constexpr auto maximum = (std::numeric_limits<std::int32_t>::max)();
    if (value.is_number_integer() && (!value.is_number_unsigned() || value.get<std::uint64_t>() <= maximum))
    {
        const auto number = value.get<std::int64_t>();
        if (number >= minimum && number <= maximum)
        {
            return static_cast<std::int32_t>(number);
        }
    }
    throw std::invalid_argument("capsDifferential must be a signed 32-bit integer.");
}

DataValue ReferenceId(const RE::ObjectRefHandle& handle)
{
    const auto reference = handle ? handle.get() : nullptr;
    return reference && !reference->IsDeleted() ? DataValue(reference->GetFormID()) : DataValue(nullptr);
}

struct BarterListEntry
{
    const RE::InventoryUserUIInterfaceEntry* item;
    bool sourceIsContainer;
};

BarterListEntry FindListEntry(RE::BarterMenu& menu, bool inContainer, std::uint32_t index)
{
    const auto& tentative = inContainer ? menu.containerTentativeInv : menu.playerTentativeInv;
    const auto& inventory = inContainer ? menu.containerInv : menu.playerInv;
    const auto tentativeCount = tentative.stackedEntries.size();
    const bool isTentative = index < tentativeCount;
    const auto& list = isTentative ? tentative : inventory;
    const auto listIndex = isTentative ? index : index - tentativeCount;
    if (!list.entriesInvalid && listIndex < list.stackedEntries.size())
    {
        const auto* entry = menu.GetInventoryItemByListIndex(inContainer, index);
        // The engine can return a shared empty entry instead of a null pointer.
        if (entry == &list.stackedEntries[listIndex])
        {
            // Tentative rows still belong to the opposite inventory until the trade completes.
            return {entry, inContainer != isTentative};
        }
    }
    return {};
}

BarterListEntry RequireListEntry(RE::BarterMenu& menu, bool inContainer, std::uint32_t index)
{
    const auto entry = FindListEntry(menu, inContainer, index);
    if (entry.item == nullptr || entry.item->stackIndex.empty())
    {
        throw std::invalid_argument("The barter inventory row is unavailable.");
    }
    return entry;
}

DataValue CopyListEntry(const RE::InventoryUserUIInterfaceEntry& entry)
{
    // The pinned header declares bytes, but Fallout 4 stores 16-bit indices in this array.
    const auto* stackData = reinterpret_cast<const std::byte*>(entry.stackIndex.data());
    auto stackIndices = DataValue::array();
    for (std::uint32_t index = 0; index < entry.stackIndex.size(); ++index)
    {
        std::uint16_t stackIndex{};
        std::memcpy(&stackIndex, stackData + index * sizeof(stackIndex), sizeof(stackIndex));
        stackIndices.push_back(stackIndex);
    }
    return {{"inventoryItemHandle", entry.invHandle.id}, {"stackIndices", std::move(stackIndices)}};
}

RE::ObjectRefHandle InventoryReference(const RE::BarterMenu& menu, bool inContainer)
{
    auto handle = menu.containerRef;
    if (!inContainer)
    {
        const auto player = RE::PlayerCharacter::GetSingleton();
        handle = player != nullptr ? player->GetHandle() : RE::ObjectRefHandle{};
    }
    const auto reference = handle ? handle.get() : nullptr;
    if (!reference || reference->IsDeleted())
    {
        throw std::runtime_error("The barter inventory reference is unavailable.");
    }
    return handle;
}

DataValue CopyMenuValue(const Value& value, scaleform::ConversionBudget& budget, unsigned depth = 0)
{
    if (value.GetType() == Value::ValueType::kObject)
    {
        budget.Visit(depth);
        auto result = DataValue::object();
        std::exception_ptr failure;
        value.VisitMembers([&](const char* name, const Value& member) noexcept {
            if (!failure)
            {
                try
                {
                    const auto length = budget.MeasureString(name);
                    result[std::string(name, length)] = CopyMenuValue(member, budget, depth + 1);
                }
                catch (...)
                {
                    failure = std::current_exception();
                }
            }
        });
        if (failure)
        {
            std::rethrow_exception(failure);
        }
        return result;
    }
    if (value.IsArray())
    {
        budget.Visit(depth);
        const auto size = value.GetArraySize();
        budget.CheckArray(size);
        auto result = DataValue::array();
        for (std::uint32_t index = 0; index < size; ++index)
        {
            Value item;
            if (!value.GetElement(index, &item))
            {
                throw std::runtime_error("Cannot copy the barter menu array element.");
            }
            result.push_back(CopyMenuValue(item, budget, depth + 1));
        }
        return result;
    }
    return scaleform::Read(value, budget, depth);
}

DataValue PopulateMenuObject(RE::BarterMenu& menu, bool inContainer, std::uint32_t index)
{
    const auto movie = menu.uiMovie;
    Value object;
    movie->CreateObject(&object);
    if (object.GetType() != Value::ValueType::kObject)
    {
        throw std::runtime_error("Cannot create the barter menu item object.");
    }
    const auto entry = RequireListEntry(menu, inContainer, index);
    menu.PopulateMenuObj(InventoryReference(menu, entry.sourceIsContainer), *entry.item, object);
    scaleform::ConversionBudget budget;
    return CopyMenuValue(object, budget);
}

class BarterMessage final : public RE::UIMessage
{};

// For a full inventory update the engine reads the owner handle and a null item.
class BarterInventoryUpdate final : public RE::IUIMessageData
{
public:
    RE::ObjectRefHandle inventory;            // 18
    const RE::TESBoundObject* item = nullptr; // 20
};
static_assert(sizeof(BarterInventoryUpdate) == 0x28);

DataValue ProcessBarterMessage(RE::BarterMenu& menu, const DataValue& arguments)
{
    const auto type = ReadUnsigned(arguments, "messageType");
    const auto side = arguments.find("inContainer");
    const bool hasSide = side != arguments.end() && !side->is_null();
    if (type == static_cast<std::uint32_t>(UI_MESSAGE_TYPE::kInventoryUpdate))
    {
        if (!hasSide)
        {
            throw std::invalid_argument("An inventory update requires an inventory side.");
        }
        BarterInventoryUpdate message;
        message.menu = RE::BarterMenu::MENU_NAME;
        message.type = UI_MESSAGE_TYPE::kInventoryUpdate;
        message.inventory = InventoryReference(menu, side->get<bool>());
        return static_cast<std::int32_t>(menu.ProcessMessage(message));
    }
    if (hasSide || (type != static_cast<std::uint32_t>(UI_MESSAGE_TYPE::kUpdate) &&
                    type != static_cast<std::uint32_t>(UI_MESSAGE_TYPE::kUpdateController)))
    {
        throw std::invalid_argument("Unsupported barter message type or inventory side.");
    }
    BarterMessage message;
    message.menu = RE::BarterMenu::MENU_NAME;
    message.type = static_cast<UI_MESSAGE_TYPE>(type);
    return static_cast<std::int32_t>(menu.ProcessMessage(message));
}

struct Route
{
    const char* name;
    DataValue (*invoke)(RE::BarterMenu&, const DataValue&);
};

constexpr std::array routes{
    Route{"ui.barter.clear_trading_data", [](RE::BarterMenu& menu, const DataValue&) -> DataValue {
        menu.ClearTradingData();
        return true;
    }},
    Route{"ui.barter.complete_trade", [](RE::BarterMenu& menu, const DataValue&) -> DataValue {
        menu.CompleteTrade();
        return true;
    }},
    Route{"ui.barter.confirm_investment", [](RE::BarterMenu& menu, const DataValue&) -> DataValue {
        menu.ConfirmInvestment();
        return true;
    }},
    Route{"ui.barter.do_item_transfer", [](RE::BarterMenu& menu, const DataValue& args) -> DataValue {
        const auto index = ReadUnsigned(args, "itemIndex");
        const auto count = ReadUnsigned(args, "count");
        const auto fromContainer = args.at("fromContainer").get<bool>();
        constexpr auto maxCount = static_cast<std::uint32_t>((std::numeric_limits<std::int32_t>::max)());
        if (count == 0 || count > maxCount)
        {
            throw std::invalid_argument("Item transfer count must be between 1 and Int32.MaxValue.");
        }
        RequireListEntry(menu, fromContainer, index);
        menu.DoItemTransfer(index, count, fromContainer);
        return true;
    }},
    Route{"ui.barter.get_caps_owed_by_player", [](RE::BarterMenu& menu, const DataValue&) -> DataValue {
        return menu.GetCapsOwedByPlayer();
    }},
    Route{"ui.barter.get_display_barter_values", [](RE::BarterMenu& menu, const DataValue&) -> DataValue {
        return menu.GetDisplayBarterValues();
    }},
    Route{"ui.barter.get_inventory_item_by_list_index", [](RE::BarterMenu& menu, const DataValue& args) -> DataValue {
        const auto entry = FindListEntry(menu, args.at("inContainer").get<bool>(), ReadUnsigned(args, "index"));
        return entry.item != nullptr ? CopyListEntry(*entry.item) : DataValue(nullptr);
    }},
    Route{"ui.barter.get_item_value", [](RE::BarterMenu& menu, const DataValue& args) -> DataValue {
        const auto index = ReadUnsigned(args, "itemIndex");
        const auto inContainer = args.at("inContainer").get<bool>();
        RequireListEntry(menu, inContainer, index);
        return menu.GetItemValue(index, inContainer);
    }},
    Route{"ui.barter.on_button_event_release", [](RE::BarterMenu& menu, const DataValue& args) -> DataValue {
        const auto eventName = args.at("eventName").get<std::string>();
        if (eventName.empty() || eventName.find('\0') != std::string::npos)
        {
            throw std::invalid_argument("eventName must be nonempty and cannot contain null characters.");
        }
        return menu.OnButtonEventRelease(RE::BSFixedString{eventName});
    }},
    Route{"ui.barter.populate_menu_obj", [](RE::BarterMenu& menu, const DataValue& args) -> DataValue {
        return PopulateMenuObject(menu, args.at("inContainer").get<bool>(), ReadUnsigned(args, "index"));
    }},
    Route{"ui.barter.process_message", ProcessBarterMessage},
    Route{"ui.barter.set_menu_suppressed", [](RE::BarterMenu& menu, const DataValue& args) -> DataValue {
        menu.SetMenuSuppressed(args.at("suppressed").get<bool>());
        return true;
    }},
    Route{"ui.barter.update_encumbrance_and_caps", [](RE::BarterMenu& menu, const DataValue& args) -> DataValue {
        menu.UpdateEncumbranceAndCaps(args.at("inContainer").get<bool>(), ReadCapsDifferential(args));
        return true;
    }},
    Route{"ui.barter.update_list", [](RE::BarterMenu& menu, const DataValue& args) -> DataValue {
        menu.UpdateList(args.at("inContainer").get<bool>());
        return true;
    }}
};

Channel* owner = nullptr;
std::array<std::uint64_t, routes.size()> registrations{};
std::uint64_t vendorRegistration = 0;

void Start(Channel& channel, const std::filesystem::path&)
{
    owner = &channel;
    for (std::size_t index = 0; index < routes.size(); ++index)
    {
        const auto& route = routes[index];
        registrations[index] = channel.Add(route.name, [invoke = route.invoke](const DataValue& arguments) {
            extensions::RequireGameThread();
            const auto menu = FindBarterMenu();
            if (!menu || !menu->uiMovie || menu->menuOpening)
            {
                throw std::runtime_error("BarterMenu is not open and ready.");
            }
            return invoke(*menu, arguments);
        });
    }
    vendorRegistration = channel.Add("ui.barter.get_active_vendor", [](const DataValue&) -> DataValue {
        extensions::RequireGameThread();
        const auto menu = FindBarterMenu();
        if (!menu)
        {
            return nullptr;
        }
        if (menu->menuOpening)
        {
            return {{"vendorActorFormId", nullptr}, {"vendorContainerFormId", nullptr}};
        }
        return {
            {"vendorActorFormId", ReferenceId(menu->vendorActor)},
            {"vendorContainerFormId", ReferenceId(menu->vendorChestRef)}
        };
    });
}

void Stop()
{
    if (vendorRegistration != 0)
    {
        owner->Remove(vendorRegistration);
        vendorRegistration = 0;
    }
    for (auto& registration : registrations)
    {
        if (registration != 0)
        {
            owner->Remove(registration);
            registration = 0;
        }
    }
    owner = nullptr;
}

const ComponentRegistration component({"ui.barter", Start, Stop});
}
}
