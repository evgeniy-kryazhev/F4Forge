#pragma once

#include "codec.h"
#include "registration_scope.h"
#include <array>
#include <functional>
#include <tuple>
#include <type_traits>
#include <utility>

namespace f4forge::bindings {
namespace detail {

template<std::size_t N>
void ValidateNames(const std::array<std::string, N>& names)
{
    for (std::size_t i = 0; i < N; ++i) {
        if (names[i].empty()) {
            throw std::invalid_argument("A binding argument name is required.");
        }
        for (std::size_t j = 0; j < i; ++j) {
            if (names[i] == names[j]) {
                throw std::invalid_argument("Duplicate binding argument name.");
            }
        }
    }
}

template<class... Args, std::size_t... I>
auto DecodeArguments(const DataValue& value, const std::array<std::string, sizeof...(Args)>& names,
    std::index_sequence<I...>)
{
    static_assert((std::same_as<Args, std::remove_cvref_t<Args>> && ...),
        "Binding wire arguments must be owned values.");
    if constexpr (sizeof...(Args) == 0) {
        if (!value.is_null() && !value.is_object()) {
            throw std::invalid_argument("Expected null or an argument object.");
        }
    } else if (!value.is_object()) {
        throw std::invalid_argument("Expected an argument object.");
    }
    // List initialization decodes left to right before the native call.
    return std::tuple<Args...>{Codec<Args>::Decode(value.at(names[I]))...};
}

template<class Invoke>
DataValue InvokeEncoded(Invoke&& invoke)
{
    using Result = std::invoke_result_t<Invoke>;
    if constexpr (std::is_void_v<Result>) {
        std::invoke(std::forward<Invoke>(invoke));
        return nullptr;
    } else {
        static_assert(!std::is_reference_v<Result> && !std::is_pointer_v<Result>,
            "Borrowed native results require an explicit copying adapter.");
        return Codec<std::remove_cv_t<Result>>::Encode(std::invoke(std::forward<Invoke>(invoke)));
    }
}

}

// Guard is mandatory and runs before argument decoding or native invocation.
// Use an explicit no-op only for reviewed operations without engine preconditions.
template<auto Target, class... Args, class Guard>
void Function(RegistrationScope& scope, std::string route, Guard guard,
    std::array<std::string, sizeof...(Args)> names)
{
    static_assert(!std::is_member_pointer_v<decltype(Target)>);
    static_assert(std::is_invocable_v<decltype(Target), Args...>);
    detail::ValidateNames(names);
    scope.Add(std::move(route), [guard = std::move(guard), names = std::move(names)](const DataValue& value) {
        std::invoke(guard, value);
        auto arguments = detail::DecodeArguments<Args...>(value, names, std::index_sequence_for<Args...>{});
        return detail::InvokeEncoded([&]() -> decltype(auto) {
            return std::apply(Target, std::move(arguments));
        });
    });
}

// Resolve must check thread, readiness, identity and type as appropriate.
// It returns a scoped receiver lease, dereferenceable until result encoding ends.
template<auto Target, class... Args, class Resolve>
void Method(RegistrationScope& scope, std::string route, Resolve resolve,
    std::array<std::string, sizeof...(Args)> names)
{
    static_assert(std::is_member_function_pointer_v<decltype(Target)>);
    detail::ValidateNames(names);
    scope.Add(std::move(route), [resolve = std::move(resolve), names = std::move(names)](const DataValue& value) {
        auto receiver = std::invoke(resolve, value);
        auto arguments = detail::DecodeArguments<Args...>(value, names, std::index_sequence_for<Args...>{});
        return detail::InvokeEncoded([&]() -> decltype(auto) {
            return std::apply([&](auto&&... decoded) -> decltype(auto) {
                return std::invoke(Target, *receiver, std::forward<decltype(decoded)>(decoded)...);
            }, std::move(arguments));
        });
    });
}

}
