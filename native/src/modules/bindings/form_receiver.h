#pragma once

#include "form_identity.h"
#include "method.h"
#include "engine_codecs.h"
#include <RE/Fallout.h>

namespace f4forge::bindings {

template<class T>
struct FormLease {
    RE::NiPointer<RE::TESObjectREFR> reference;
    T* object;

    T& operator*() const noexcept { return *object; }
};

template<class T>
FormLease<T> ResolveForm(Channel& channel, const DataValue& value)
{
    const auto identity = FormIdentity::Decode(value);
    RequireForm(channel, identity);
    auto* form = RE::TESForm::GetFormByID(identity.formId);
    if (form == nullptr) {
        throw std::runtime_error("Game form no longer exists.");
    }
    RE::NiPointer<RE::TESObjectREFR> reference(form->As<RE::TESObjectREFR>());
    T* object = nullptr;
    if constexpr (std::same_as<T, RE::TESForm>) {
        object = form;
    } else {
        object = form->As<T>();
    }
    if (object == nullptr) {
        throw std::invalid_argument("The supplied form has an incompatible native type.");
    }
    return {std::move(reference), object};
}

}
