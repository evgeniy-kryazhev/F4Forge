#include "container_entry_routes.h"
#include "../forms/engine.h"
#include "components.h"

namespace f4forge::inventory {
namespace {

// A reference reports the default contents of its base object.
const RE::TESContainer& Container(RE::TESForm& form)
{
    const auto* reference = form.As<RE::TESObjectREFR>();
    const auto* source = reference != nullptr ? reference->GetObjectReference() : &form;
    const auto* container = source != nullptr ? source->As<RE::TESContainer>() : nullptr;
    if (container == nullptr) {
        throw std::invalid_argument("The supplied form does not have container contents.");
    }
    return *container;
}

ContainerEntryBackend Engine()
{
    ContainerEntryBackend backend;
    backend.entries = [](std::uint32_t id) {
        return forms::WithForm(id, [](RE::TESForm& form) {
            ContainerEntries entries;
            Container(form).ForEachContainerObject([&entries](RE::ContainerObject& entry) {
                if (entry.obj != nullptr) {
                    entries.push_back({entry.obj->GetFormID(), entry.count});
                }
                return true;
            });
            return entries;
        });
    };
    return backend;
}

std::unique_ptr<ContainerEntryRoutes> routes;
const ComponentRegistration component({"inventory.container_entries",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<ContainerEntryRoutes>(channel, forms::World(), Engine());
    },
    [] {
        routes.reset();
    }});

}
}
