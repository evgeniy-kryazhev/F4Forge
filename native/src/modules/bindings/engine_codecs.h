#pragma once

#include "value_codecs.h"
#include <RE/Fallout.h>

namespace f4forge::bindings {

// Engine-specific value conversions run only after the owning binding's
// thread/readiness guard. Interned strings are copied at the wire boundary.
template<>
struct Codec<RE::BSFixedString> {
    static RE::BSFixedString Decode(const DataValue& value)
    {
        const auto text = Codec<std::string>::Decode(value);
        if (text.find('\0') != std::string::npos) {
            throw std::invalid_argument("An engine string cannot contain NUL.");
        }
        return RE::BSFixedString(text);
    }

    static DataValue Encode(const RE::BSFixedString& value)
    {
        const auto* text = value.c_str();
        return Codec<std::string>::Encode(text != nullptr ? std::string(text) : std::string{});
    }
};

template<>
struct Codec<RE::NiPoint3> {
    static RE::NiPoint3 Decode(const DataValue& value)
    {
        if (!value.is_object()) {
            throw std::invalid_argument("Expected a three-dimensional point.");
        }
        RE::NiPoint3 point{};
        point.x = Codec<float>::Decode(value.at("x"));
        point.y = Codec<float>::Decode(value.at("y"));
        point.z = Codec<float>::Decode(value.at("z"));
        return point;
    }

    static DataValue Encode(const RE::NiPoint3& value)
    {
        return {{"x", Codec<float>::Encode(value.x)}, {"y", Codec<float>::Encode(value.y)},
            {"z", Codec<float>::Encode(value.z)}};
    }
};

}
