#pragma once

#include "codec.h"
#include <optional>
#include <vector>

namespace f4forge::bindings {

template<class T>
struct Codec<std::optional<T>> {
    static std::optional<T> Decode(const DataValue& value)
    {
        if (value.is_null()) {
            return std::nullopt;
        }
        return Codec<T>::Decode(value);
    }

    static DataValue Encode(const std::optional<T>& value)
    {
        return value ? Codec<T>::Encode(*value) : DataValue(nullptr);
    }
};

// Collections copy their elements, never engine memory or borrowed pointers.
// The channel still enforces the encoded message size limit.
template<class T>
struct Codec<std::vector<T>> {
    static constexpr std::size_t MaxElements = 16384;

    static std::vector<T> Decode(const DataValue& value)
    {
        if (!value.is_array() || value.size() > MaxElements) {
            throw std::invalid_argument("Expected a bounded array.");
        }
        std::vector<T> result;
        result.reserve(value.size());
        for (const auto& element : value) {
            result.push_back(Codec<T>::Decode(element));
        }
        return result;
    }

    static DataValue Encode(const std::vector<T>& value)
    {
        if (value.size() > MaxElements) {
            throw std::length_error("Collection exceeds the element limit.");
        }
        auto result = DataValue::array();
        for (const auto& element : value) {
            result.push_back(Codec<T>::Encode(element));
        }
        return result;
    }
};

// An enum domain must opt in explicitly; the underlying integer alone does
// not establish that a value is valid for an engine operation.
template<class E, E... Allowed>
struct EnumCodec {
    static_assert(std::is_enum_v<E>);
    using Underlying = std::underlying_type_t<E>;

    static E Decode(const DataValue& value)
    {
        const auto decoded = static_cast<E>(Codec<Underlying>::Decode(value));
        if (!((decoded == Allowed) || ...)) {
            throw std::invalid_argument("Unsupported enum value.");
        }
        return decoded;
    }

    static DataValue Encode(E value)
    {
        if (!((value == Allowed) || ...)) {
            throw std::invalid_argument("Unsupported native enum value.");
        }
        return Codec<Underlying>::Encode(static_cast<Underlying>(value));
    }
};

}
