#include "container_edit_routes.h"
#include "target.h"
#include "../forms/engine.h"
#include "components.h"
#include <map>

namespace f4forge::inventory {
namespace {

// Edits change a base form, so a reference is rejected rather than silently
// changing every reference that shares its base object.
RE::TESContainer& BaseContainer(RE::TESForm& form)
{
    if (form.As<RE::TESObjectREFR>() != nullptr) {
        throw std::invalid_argument("Pass the container or actor base form; edits apply to every reference that uses it.");
    }
    auto* container = form.As<RE::TESContainer>();
    if (container == nullptr) {
        throw std::invalid_argument("The supplied form does not have container contents.");
    }
    return *container;
}

// An item a container entry can hold: an inventory item or a leveled item list.
RE::TESBoundObject& EntryItem(std::uint32_t itemFormId)
{
    auto* item = RE::TESForm::GetFormByID<RE::TESBoundObject>(itemFormId);
    if (item == nullptr || item->IsDeleted()) {
        throw std::invalid_argument("Container entry item does not resolve to an existing base object: " + std::to_string(itemFormId));
    }
    constexpr bool carryableLight = true;
    const auto type = item->GetFormType();
    if (type != RE::ENUM_FORM_ID::kLVLI && !IsInventoryItem(type, carryableLight)) {
        throw std::invalid_argument("Form cannot be a container entry: " + std::to_string(itemFormId));
    }
    return *item;
}

ContainerEditBackend Engine()
{
    ContainerEditBackend backend;
    backend.add = [](std::uint32_t containerFormId, const ContainerEntry& entry) {
        return forms::WithForm(containerFormId, [&entry](RE::TESForm& form) {
            auto& item = EntryItem(entry.itemFormId);
            return BaseContainer(form).AddObject(&item, entry.count, nullptr);
        });
    };
    backend.addMany = [](std::uint32_t containerFormId, const ContainerEntries& entries) {
        forms::WithForm(containerFormId, [&entries](RE::TESForm& form) {
            auto& container = BaseContainer(form);
            std::map<RE::TESBoundObject*, std::int32_t> objects;
            for (const auto& entry : entries) {
                objects.emplace(&EntryItem(entry.itemFormId), entry.count);
            }
            container.AddObjectsToContainer(objects, nullptr);
        });
    };
    backend.remove = [](std::uint32_t containerFormId, std::uint32_t itemFormId) {
        return forms::WithForm(containerFormId, [itemFormId](RE::TESForm& form) {
            auto& container = BaseContainer(form);
            const auto* item = &EntryItem(itemFormId);
            std::vector<RE::ContainerObject*> kept;
            bool removed = false;
            container.ForEachContainerObject([item, &kept, &removed](RE::ContainerObject& entry) {
                if (entry.obj == item) {
                    removed = true;
                } else {
                    kept.push_back(&entry);
                }
                return true;
            });
            if (!removed) {
                return false;
            }
            // Removed entries are left allocated: the engine may have created them
            // while loading the form, and nothing else frees them.
            container.CopyObjectList(kept);
            return true;
        });
    };
    return backend;
}

std::unique_ptr<ContainerEditRoutes> routes;
const ComponentRegistration component({"inventory.container_edits",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<ContainerEditRoutes>(channel, forms::World(), Engine());
    },
    [] {
        routes.reset();
    }});

}
}
