#include "method_registry.h"

#include <stdexcept>
#include <mutex>
#include <unordered_map>
#include <utility>

namespace f4forge {

namespace {
struct OwnedResults {
    std::mutex mutex;
    std::unordered_map<const void*, std::shared_ptr<const void>> values;
};

OwnedResults& Results()
{
    static OwnedResults results;
    return results;
}

F4SEValue ReleaseOwnedResult(std::span<const F4SEValue> arguments) noexcept
{
    if (arguments.size() != 1 || arguments.front().type != ValueType::Pointer) {
        return {ValueType::Error, {.error = InvokeError::InvalidArguments}};
    }
    auto& results = Results();
    std::shared_ptr<const void> owner;
    {
        std::lock_guard lock(results.mutex);
        const auto found = results.values.find(arguments.front().pointer);
        if (found == results.values.end()) {
            return {ValueType::Error, {.error = InvokeError::InvalidArguments}};
        }
        owner = std::move(found->second);
        results.values.erase(found);
    }
    // Destroy on the caller's thread, outside the mutex. A destructor may call the bridge.
    owner.reset();
    return {ValueType::Void, {}};
}
}

void TrackOwnedResult(std::shared_ptr<const void> value)
{
    auto& results = Results();
    const auto address = value.get();
    std::lock_guard lock(results.mutex);
    results.values.emplace(address, std::move(value));
}

void MethodRegistry::Register(std::string name, MethodHandler handler)
{
    if (name.empty() || name.find('\0') != std::string::npos || handler == nullptr) {
        throw std::invalid_argument("A bridge method needs a valid name and handler.");
    }

    const auto [entry, inserted] = methods_.try_emplace(std::move(name), handler);
    if (!inserted) {
        throw std::invalid_argument("Duplicate bridge method: " + entry->first);
    }
}

MethodHandler MethodRegistry::Find(std::string_view name) const
{
    const auto entry = methods_.find(name);
    if (entry == methods_.end()) {
        return nullptr;
    }
    return entry->second;
}

const MethodRegistry& GetMethodRegistry()
{
    static const MethodRegistry methods = [] {
        MethodRegistry registry;
        registry.Register("Bridge.ReleaseOwnedValue", ReleaseOwnedResult);
        RegisterCommonLibMethods(registry);
        RegisterHostMethods(registry);
        return registry;
    }();
    return methods;
}

}
