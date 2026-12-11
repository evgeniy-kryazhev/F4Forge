#include "../extensions/transport.h"
#include "components.h"
#include <algorithm>
#include <limits>

namespace f4forge::ui
{
namespace
{
std::uint32_t ReadPositiveInteger(const DataValue& arguments, const char* name, std::uint32_t maximum)
{
    const auto& value = arguments.at(name);
    if (value.is_number_integer() && (value.is_number_unsigned() || value.get<std::int64_t>() > 0))
    {
        const auto number = value.get<std::uint64_t>();
        if (number != 0 && number <= maximum)
        {
            return static_cast<std::uint32_t>(number);
        }
    }
    throw std::invalid_argument(std::string(name) + " is out of range.");
}

DataValue AddBarterVendorCaps(const DataValue& arguments)
{
    extensions::RequireGameThread();
    constexpr auto maxFormId = (std::numeric_limits<std::uint32_t>::max)();
    constexpr auto maxCount = (std::numeric_limits<std::int32_t>::max)();
    const auto vendorId = ReadPositiveInteger(arguments, "vendorContainerFormId", maxFormId);
    const auto count = static_cast<std::int32_t>(
        ReadPositiveInteger(arguments, "count", static_cast<std::uint32_t>(maxCount)));

    const auto* ui = RE::UI::GetSingleton();
    const auto menu = ui != nullptr ? ui->GetMenu(RE::BarterMenu::MENU_NAME) : nullptr;
    if (!menu || !menu->OnStack())
    {
        return nullptr;
    }

    auto* barter = RE::fallout_cast<RE::BarterMenu*>(menu.get());
    if (barter == nullptr || barter->menuOpening || !barter->uiMovie)
    {
        return nullptr;
    }

    const auto vendorHandle = barter->vendorChestRef;
    const auto tradeHandle = barter->containerRef;
    const auto vendor = vendorHandle ? vendorHandle.get() : nullptr;
    const auto trade = tradeHandle ? tradeHandle.get() : nullptr;
    if (!vendor || vendor->IsDeleted() || vendor->GetFormID() != vendorId || !trade || trade->IsDeleted())
    {
        return nullptr;
    }
    constexpr RE::TESFormID capsFormId = 0x0000000F;
    auto* caps = RE::TESForm::GetFormByID<RE::TESBoundObject>(capsFormId);
    if (caps == nullptr || caps->IsDeleted())
    {
        throw std::runtime_error("Could not resolve Caps001 in Fallout4.esm.");
    }
    const auto vendorBefore = vendor->GetGoldAmount();
    const auto tradeBefore = trade->GetGoldAmount();
    if (vendorBefore > maxCount - count || tradeBefore > maxCount - count)
    {
        throw std::invalid_argument("The requested change would overflow the barter cap balance.");
    }

    vendor->AddObjectToContainer(caps, {}, count, nullptr, RE::ITEM_REMOVE_REASON::kNone);
    const auto vendorAfter = vendor->GetGoldAmount();
    const auto confirmed = std::clamp(vendorAfter - vendorBefore, std::int64_t{0}, static_cast<std::int64_t>(count));
    auto tradeAfter = trade->GetGoldAmount();
    bool refreshed = false;
    const auto sameTrade = [&] {
        return barter->OnStack() && !barter->menuOpening && barter->uiMovie &&
               barter->vendorChestRef == vendorHandle && barter->containerRef == tradeHandle;
    };
    if (confirmed > 0 && sameTrade())
    {
        // The temporary trade inventory may not resolve as a world form. Mirror the
        // confirmed change through its handle, without adding a second time to the vendor.
        const auto expectedTradeBalance = tradeBefore + confirmed;
        if (vendor.get() != trade.get() && tradeAfter < expectedTradeBalance)
        {
            const auto missing = static_cast<std::int32_t>(std::min(confirmed, expectedTradeBalance - tradeAfter));
            trade->AddObjectToContainer(caps, {}, missing, nullptr, RE::ITEM_REMOVE_REASON::kNone);
            tradeAfter = trade->GetGoldAmount();
        }
        if (sameTrade() && tradeAfter >= expectedTradeBalance)
        {
            barter->UpdateList(true);
            refreshed = true;
        }
    }
    return {
        {"vendorCapsBefore", vendorBefore},
        {"vendorCapsAfter", vendorAfter},
        {"tradeCapsAfter", tradeAfter},
        {"tradeRefreshed", refreshed}
    };
}

Channel* owner = nullptr;
std::uint64_t registration = 0;

const ComponentRegistration component({"ui.barter.inventory",
    [](Channel& channel, const std::filesystem::path&) {
        owner = &channel;
        registration = channel.Add("ui.barter.add_vendor_caps", AddBarterVendorCaps);
    },
    [] {
        if (registration != 0)
        {
            owner->Remove(registration);
            registration = 0;
        }
        owner = nullptr;
    }});
}
}
