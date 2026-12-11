#include "engine.h"
#include "keyword_routes.h"
#include "components.h"

namespace f4forge::forms {
namespace {

// A reference carries the keywords of its base object.
const RE::BGSKeywordForm& KeywordForm(RE::TESForm& form)
{
    const auto* reference = form.As<RE::TESObjectREFR>();
    const auto* source = reference != nullptr ? reference->GetObjectReference() : &form;
    const auto* keywords = source != nullptr ? source->As<RE::BGSKeywordForm>() : nullptr;
    if (keywords == nullptr) {
        throw std::invalid_argument("The supplied form does not have keywords.");
    }
    return *keywords;
}

const RE::BGSKeyword& Keyword(std::uint32_t id)
{
    const auto* keyword = RE::TESForm::GetFormByID<RE::BGSKeyword>(id);
    if (keyword == nullptr) {
        throw std::invalid_argument("The supplied form is not a keyword: " + std::to_string(id));
    }
    return *keyword;
}

KeywordBackend Engine()
{
    KeywordBackend backend;
    backend.keywords = [](std::uint32_t id) {
        return WithForm(id, [](RE::TESForm& form) {
            FormIds ids;
            KeywordForm(form).ForEachKeyword([&ids](RE::BGSKeyword* keyword) {
                ids.push_back(keyword->GetFormID());
                return RE::BSContainer::ForEachResult::kContinue;
            });
            return ids;
        });
    };
    backend.hasKeyword = [](std::uint32_t id, std::uint32_t keywordId) {
        const auto& keyword = Keyword(keywordId);
        return WithForm(id, [&keyword](RE::TESForm& form) {
            if (const auto* reference = form.As<RE::TESObjectREFR>()) {
                return reference->HasKeywordHelper(&keyword, nullptr);
            }
            return KeywordForm(form).HasKeyword(&keyword);
        });
    };
    return backend;
}

std::unique_ptr<KeywordRoutes> routes;
const ComponentRegistration component({"forms.keywords",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<KeywordRoutes>(channel, World(), Engine());
    },
    [] {
        routes.reset();
    }});

}
}
