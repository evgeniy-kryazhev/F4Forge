#include "stacks.h"
#include "components.h"

namespace f4forge::inventory {
namespace {

// Writes a display name into the stack's extra data. The engine calls WriteDataImpl
// from the first virtual table slot, as CommonLib declares it, so the writer derives
// from the engine functor directly and must not add a virtual destructor.
class SetDisplayName final : public RE::BGSInventoryItem::StackDataWriteFunctor {
public:
    explicit SetDisplayName(std::string name) : name_(std::move(name))
    {
        // Split the renamed stack from the rest of its items.
        shouldSplitStacks = true;
    }

    void WriteDataImpl(RE::TESBoundObject&, Stack& stack) override
    {
        if (auto* extra = stack.extra.get()) {
            extra->SetOverrideName(name_.c_str());
            written_ = true;
        }
    }

    bool Written() const noexcept { return written_; }

private:
    std::string name_;
    bool written_ = false;
};

ItemInstanceBackend Engine(Channel& channel)
{
    ItemInstanceBackend backend;
    backend.stacks = [&channel](const DataValue& arguments) { return ReadStacks(channel, arguments); };
    backend.remove = [&channel](const DataValue& arguments, const ItemInstance& instance, std::int32_t count) {
        const auto target = ResolveTarget(channel, arguments);
        RE::TESObjectREFR::RemoveItemData data(target.item, count);
        data.stackData.push_back(instance.stackIndex);
        target.owner->RemoveItem(data);
    };
    backend.rename = [&channel](const DataValue& arguments, const ItemInstance& instance, const std::string& name) {
        const auto target = ResolveTarget(channel, arguments);
        MatchStack match(instance);
        SetDisplayName write(name);
        target.owner->FindAndWriteStackDataForInventoryItem(target.item, match, write);
        if (!match.Matched()) {
            throw std::runtime_error("The inventory item changed. Read the inventory again.");
        }
        if (!write.Written()) {
            throw std::runtime_error("The inventory item has no extra data to hold a display name.");
        }
    };
    return backend;
}

std::unique_ptr<ItemInstanceRoutes> routes;
const ComponentRegistration component({"inventory.items",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<ItemInstanceRoutes>(channel, Engine(channel));
    },
    [] {
        routes.reset();
    }});

}
}
