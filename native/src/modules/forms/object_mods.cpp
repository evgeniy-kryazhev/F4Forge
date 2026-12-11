#include "engine.h"
#include "object_mod_routes.h"
#include "components.h"

namespace f4forge::forms {
namespace {

using ObjectMod = RE::BGSMod::Attachment::Mod;

RE::BGSKeyword* TypedKeyword(RE::KeywordType type, std::uint16_t index)
{
    return RE::BGSKeyword::GetTypedKeywordByIndex(type, index);
}

std::uint32_t KeywordId(const RE::BGSKeyword* keyword)
{
    return keyword != nullptr ? keyword->GetFormID() : 0;
}

template<RE::KeywordType Type>
DataValue KeywordIds(const RE::BGSTypedKeywordValueArray<Type>& keywords)
{
    auto ids = DataValue::array();
    for (std::uint32_t index = 0; index < keywords.size; ++index) {
        if (const auto* keyword = TypedKeyword(Type, keywords.array[index].keywordIndex)) {
            ids.push_back(keyword->GetFormID());
        }
    }
    return ids;
}

ObjectMod& RequireObjectMod(RE::TESForm& form)
{
    auto* mod = form.As<ObjectMod>();
    if (mod == nullptr) {
        throw std::invalid_argument("The supplied form is not an object modification.");
    }
    return *mod;
}

DataValue DescribeObjectMod(ObjectMod& mod)
{
    // Mod::GetData has no address in this CommonLib version and must not be called.
    // The base container decodes the attachment and property buffers instead.
    RE::BGSMod::Container::Data data{};
    static_cast<const RE::BGSMod::Container&>(mod).GetData(&data);

    const auto* targetType = RE::TESForm::GetFormTypeString(mod.targetFormType.get());
    const auto* looseMod = mod.GetLooseMod();
    return {{"attachPointKeywordFormId", KeywordId(TypedKeyword(RE::KeywordType::kAttachPoint, mod.attachPoint.keywordIndex))},
        {"attachParentKeywordFormIds", KeywordIds(mod.attachParents)},
        {"filterKeywordFormIds", KeywordIds(mod.filterKeywords)},
        {"targetFormType", targetType != nullptr ? targetType : ""},
        {"maxRank", mod.maxRank},
        {"priority", mod.priority},
        {"optional", static_cast<bool>(mod.optional)},
        {"childrenExclusive", static_cast<bool>(mod.childrenExclusive)},
        {"looseModFormId", looseMod != nullptr ? looseMod->GetFormID() : 0},
        {"attachmentCount", data.attachmentCount},
        {"propertyModCount", data.propertyModCount}};
}

ObjectModBackend Engine()
{
    ObjectModBackend backend;
    backend.describe = [](std::uint32_t id) {
        return WithForm(id, [](RE::TESForm& form) { return DescribeObjectMod(RequireObjectMod(form)); });
    };
    backend.forLooseMod = [](std::uint32_t id) {
        return WithForm(id, [](RE::TESForm& form) {
            auto* looseMod = form.As<RE::TESObjectMISC>();
            if (looseMod == nullptr) {
                throw std::invalid_argument("The supplied form is not a miscellaneous item.");
            }
            RE::BSScrapArray<ObjectMod*> mods;
            ObjectMod::FindModsForLooseMod(looseMod, mods);
            FormIds ids;
            for (const auto* mod : mods) {
                if (mod != nullptr) {
                    ids.push_back(mod->GetFormID());
                }
            }
            return ids;
        });
    };
    return backend;
}

std::unique_ptr<ObjectModRoutes> routes;
const ComponentRegistration component({"forms.object_mods",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<ObjectModRoutes>(channel, World(), Engine());
    },
    [] {
        routes.reset();
    }});

}
}
