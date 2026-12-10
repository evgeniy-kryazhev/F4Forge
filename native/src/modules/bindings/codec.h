#pragma once

#include "serialization.h"
#include <cmath>
#include <concepts>
#include <limits>
#include <stdexcept>
#include <type_traits>

namespace f4forge::bindings {

// No fallback to implicit JSON conversion: native pointers and unknown types
// must be mapped explicitly by the owning adapter.
template<class T>
struct Codec;

template<>
struct Codec<bool> {
    static bool Decode(const DataValue& value)
    {
        if (!value.is_boolean()) {
            throw std::invalid_argument("Expected a boolean.");
        }
        return value.get<bool>();
    }
    static DataValue Encode(bool value) { return value; }
};

template<class T>
    requires (std::integral<T> && !std::same_as<T, bool> && sizeof(T) <= sizeof(std::uint64_t))
struct Codec<T> {
    static T Decode(const DataValue& value)
    {
        if (!value.is_number_integer()) {
            throw std::invalid_argument("Expected an integer.");
        }
        if (value.is_number_unsigned()) {
            const auto number = value.get<std::uint64_t>();
            if (number > static_cast<std::uint64_t>((std::numeric_limits<T>::max)())) {
                throw std::out_of_range("Integer argument is out of range.");
            }
            return static_cast<T>(number);
        }
        const auto number = value.get<std::int64_t>();
        if constexpr (std::is_unsigned_v<T>) {
            if (number < 0 || static_cast<std::uint64_t>(number) >
                static_cast<std::uint64_t>((std::numeric_limits<T>::max)())) {
                throw std::out_of_range("Integer argument is out of range.");
            }
        } else if (number < static_cast<std::int64_t>((std::numeric_limits<T>::min)()) ||
            number > static_cast<std::int64_t>((std::numeric_limits<T>::max)())) {
            throw std::out_of_range("Integer argument is out of range.");
        }
        return static_cast<T>(number);
    }

    static DataValue Encode(T value) { return value; }
};

template<class T>
    requires (std::same_as<T, float> || std::same_as<T, double>)
struct Codec<T> {
    static T Decode(const DataValue& value)
    {
        if (!value.is_number()) {
            throw std::invalid_argument("Expected a number.");
        }
        const auto number = value.get<double>();
        if (!std::isfinite(number) ||
            std::abs(number) > static_cast<double>((std::numeric_limits<T>::max)())) {
            throw std::out_of_range("Number is not finite or is out of range.");
        }
        return static_cast<T>(number);
    }

    static DataValue Encode(T value)
    {
        if (!std::isfinite(value)) {
            throw std::out_of_range("Native result must be finite.");
        }
        return value;
    }
};

template<>
struct Codec<std::string> {
    static std::string Decode(const DataValue& value)
    {
        if (!value.is_string()) {
            throw std::invalid_argument("Expected a string.");
        }
        return value.get<std::string>();
    }
    static DataValue Encode(const std::string& value) { return value; }
};

}
