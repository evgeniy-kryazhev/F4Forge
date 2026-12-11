#include "mod_instances.h"
#include "components.h"
#include <limits>

namespace f4forge::inventory {
namespace {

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
                // Optional modifications give the added items one shared modified instance.
                const auto mods = ReadModList(arguments);
                const auto target = ResolveTarget(channel, arguments);
                if (mods.empty()) {
                    target.owner->AddObjectToContainer(target.item, {}, count, nullptr, RE::ITEM_REMOVE_REASON::kNone);
                } else {
                    AddItemWithMods(*target.owner, *target.item, count, mods);
                }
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
