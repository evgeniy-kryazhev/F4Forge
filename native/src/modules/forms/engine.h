#pragma once

#include "service.h"
#include "../threading/game_thread.h"
#include <RE/Fallout.h>
#include <stdexcept>
#include <string>

// Engine access shared by every forms translation unit. World() is an inline
// function outside an anonymous namespace, so all routes share one Session.
namespace f4forge::forms {

inline Session& World()
{
    static Session session(threading::IsGameThread);
    return session;
}

template<class Read>
auto WithForm(std::uint32_t id, Read&& read)
{
    auto* form = id != 0 ? RE::TESForm::GetFormByID(id) : nullptr;
    if (form == nullptr) {
        throw std::runtime_error("Game form no longer exists: " + std::to_string(id));
    }
    // References are ref-counted engine objects. Keep one native strong reference
    // during the operation; SDK wrappers never own or serialize a native pointer.
    const RE::NiPointer<RE::TESObjectREFR> reference(form->As<RE::TESObjectREFR>());
    return read(*form);
}

inline DataValue Describe(RE::TESForm* form)
{
    if (form == nullptr) {
        return nullptr;
    }
    const RE::NiPointer<RE::TESObjectREFR> reference(form->As<RE::TESObjectREFR>());
    const auto* editorId = form->GetFormEditorID();
    const auto* type = form->GetFormTypeString();
    return {{"formId", form->GetFormID()}, {"type", type != nullptr ? type : ""},
        {"name", std::string(RE::TESFullName::GetFullName(*form))},
        {"editorId", editorId != nullptr ? editorId : ""},
        {"isReference", reference != nullptr}, {"isActor", form->As<RE::Actor>() != nullptr},
        {"isActorValue", form->As<RE::ActorValueInfo>() != nullptr}};
}

}
