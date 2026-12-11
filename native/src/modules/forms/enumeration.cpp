#include "engine.h"
#include "enumeration_routes.h"
#include "components.h"

namespace f4forge::forms {
namespace {

// Maps a record signature to the data handler's per-type form array without a type table.
const RE::BSTArray<RE::TESForm*>& FormsOfType(const std::string& name)
{
    const auto type = RE::TESForm::GetFormTypeFromString(name.c_str());
    const auto index = std::to_underlying(type);
    const auto* known = index > std::to_underlying(RE::ENUM_FORM_ID::kNONE)
            && index < std::to_underlying(RE::ENUM_FORM_ID::kTotal)
        ? RE::TESForm::GetFormTypeString(type)
        : nullptr;
    if (known == nullptr || name != known) {
        throw std::invalid_argument("Unknown form type: " + name);
    }
    auto* data = RE::TESDataHandler::GetSingleton();
    if (data == nullptr) {
        throw std::runtime_error("Game data is unavailable.");
    }
    return data->formArrays[index];
}

RE::BGSListForm& FormList(RE::TESForm& form)
{
    auto* list = form.As<RE::BGSListForm>();
    if (list == nullptr) {
        throw std::invalid_argument("The supplied form is not a form list.");
    }
    return *list;
}

EnumerationBackend Engine()
{
    EnumerationBackend backend;
    backend.byType = [](const std::string& type) {
        FormIds ids;
        for (const auto* form : FormsOfType(type)) {
            if (form != nullptr) {
                ids.push_back(form->GetFormID());
            }
        }
        return ids;
    };
    backend.listEntries = [](std::uint32_t id) {
        return WithForm(id, [](RE::TESForm& form) {
            FormIds ids;
            FormList(form).ForEachForm([&ids](RE::TESForm* entry) {
                ids.push_back(entry->GetFormID());
                return RE::BSContainer::ForEachResult::kContinue;
            });
            return ids;
        });
    };
    backend.listContains = [](std::uint32_t id, std::uint32_t itemId) {
        return WithForm(id, [itemId](RE::TESForm& form) {
            const auto& list = FormList(form);
            const auto* item = RE::TESForm::GetFormByID(itemId);
            return item != nullptr && list.ContainsItem(item);
        });
    };
    backend.describe = [](std::uint32_t id) { return Describe(RE::TESForm::GetFormByID(id)); };
    return backend;
}

std::unique_ptr<EnumerationRoutes> routes;
const ComponentRegistration component({"forms.enumeration",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<EnumerationRoutes>(channel, World(), Engine());
    },
    [] {
        routes.reset();
    }});

}
}
