#pragma once

#include "form_receiver.h"

namespace f4forge::bindings {

// A singleton/static operation still runs through the existing world's
// thread and readiness checks. Do not create an independent session.
inline void RequireWorld(Channel& channel)
{
    const auto& serializer = channel.Serializer();
    const auto response = serializer.Deserialize(channel.Call(serializer.Serialize(
        DataValue{{"method", "forms.player"}, {"arguments", nullptr}})));
    if (!response.at("success").get<bool>()) {
        throw std::runtime_error(response.at("error").at("message").get<std::string>());
    }
    if (response.at("value").is_null()) {
        throw std::runtime_error("The game world is not available.");
    }
}

template<class T>
T* ResolveSingleton(Channel& channel)
{
    RequireWorld(channel);
    // Only exact typed singleton accessors are selected by the planner.
    decltype(auto) instance = T::GetSingleton();
    if constexpr (std::is_pointer_v<std::remove_reference_t<decltype(instance)>>) {
        static_assert(std::same_as<std::remove_reference_t<decltype(instance)>, T*>);
        if (instance == nullptr) {
            throw std::runtime_error("The native singleton is not available.");
        }
        return instance;
    } else {
        static_assert(std::same_as<decltype(instance), T&>);
        return std::addressof(instance);
    }
}

}
