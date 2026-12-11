#pragma once

#include "item_mods.h"
#include "target.h"

// Engine helpers for object modifications (OMODs) on inventory items.
namespace f4forge::inventory {

using ObjectMod = RE::BGSMod::Attachment::Mod;

inline ObjectMod& RequireObjectMod(std::uint32_t id)
{
    auto* mod = RE::TESForm::GetFormByID<ObjectMod>(id);
    if (mod == nullptr || mod->IsDeleted()) {
        throw std::invalid_argument("The supplied form is not an object modification: " + std::to_string(id));
    }
    return *mod;
}

// Adds count items that share one new instance with the requested modifications.
inline void AddItemWithMods(RE::TESObjectREFR& owner, RE::TESBoundObject& item, std::int32_t count, const std::vector<ModRequest>& requests)
{
    // Resolve every modification before allocating engine objects.
    std::vector<ObjectMod*> mods;
    for (const auto& request : requests) {
        auto& mod = RequireObjectMod(request.modFormId);
        if (mod.targetFormType.get() != item.GetFormType()) {
            throw std::invalid_argument("The modification does not target this item type: " + std::to_string(request.modFormId));
        }
        mods.push_back(&mod);
    }

    auto* instance = new RE::BGSObjectInstanceExtra(nullptr, &item, nullptr);
    for (std::size_t index = 0; index < mods.size(); ++index) {
        instance->AddMod(*mods[index], requests[index].attachIndex.value_or(0), requests[index].rank, false);
    }
    RE::BSTSmartPointer<RE::ExtraDataList> extra(new RE::ExtraDataList());
    extra->AddExtra(instance);
    extra->CreateInstanceData(&item, true);
    owner.AddObjectToContainer(&item, extra, count, nullptr, RE::ITEM_REMOVE_REASON::kNone);
}

}
