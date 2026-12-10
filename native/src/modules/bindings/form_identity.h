#pragma once

#include "codec.h"
#include "channel.h"

namespace f4forge::bindings {

// Reuse the existing forms service's session and thread checks without adding
// a second world generation or exposing its private implementation.
struct FormIdentity {
    std::uint32_t formId;
    std::uint64_t session;

    static FormIdentity Decode(const DataValue& value)
    {
        if (!value.is_object()) {
            throw std::invalid_argument("Expected a form identity.");
        }
        FormIdentity result{Codec<std::uint32_t>::Decode(value.at("formId")),
            Codec<std::uint64_t>::Decode(value.at("session"))};
        if (result.formId == 0 || result.session == 0) {
            throw std::invalid_argument("A nonzero form ID and session are required.");
        }
        return result;
    }
};

inline void RequireForm(Channel& channel, const FormIdentity& identity)
{
    const auto& serializer = channel.Serializer();
    const auto request = serializer.Serialize(DataValue{{"method", "forms.describe"},
        {"arguments", {{"formId", identity.formId}, {"session", identity.session}}}});
    const auto response = serializer.Deserialize(channel.Call(request));
    if (!response.at("success").get<bool>()) {
        throw std::runtime_error(response.at("error").at("message").get<std::string>());
    }
    if (response.at("value").is_null()) {
        throw std::runtime_error("Game form no longer exists.");
    }
}

}
