#pragma once

#include "receiver_policies.h"
#include <string_view>

namespace f4forge::bindings {
namespace detail {

template<class T>
using NativeValue = std::remove_cvref_t<T>;

template<class T>
using NativeForm = std::remove_cv_t<std::remove_pointer_t<std::remove_reference_t<T>>>;

template<class T>
inline constexpr bool IsFormIdentity =
    (std::is_pointer_v<std::remove_reference_t<T>> || std::is_lvalue_reference_v<T>) &&
    std::is_base_of_v<RE::TESForm, NativeForm<T>>;

// Store owned wire values until invocation and result conversion are complete.
// No mutable value reference or arbitrary pointer is admitted by the planner.
template<class T, bool = IsFormIdentity<T>>
struct EngineArgument {
    using Value = NativeValue<T>;
    using Storage = std::conditional_t<std::same_as<Value, std::string_view>, std::string, Value>;

    static Storage Decode(Channel&, const DataValue& data)
    {
        return Codec<Storage>::Decode(data);
    }

    static decltype(auto) Get(Storage& storage)
    {
        if constexpr (std::same_as<Value, std::string_view>) {
            return std::string_view(storage);
        } else if constexpr (std::is_lvalue_reference_v<T>) {
            static_assert(std::is_const_v<std::remove_reference_t<T>>);
            return static_cast<T>(storage);
        } else {
            return std::move(storage);
        }
    }
};

template<class T>
struct EngineArgument<T, true> {
    using Form = NativeForm<T>;
    using Storage = FormLease<Form>;

    static Storage Decode(Channel& channel, const DataValue& data)
    {
        // Nullability is not inferred from a C++ pointer. Require a valid form.
        return ResolveForm<Form>(channel, data);
    }

    static decltype(auto) Get(Storage& storage)
    {
        if constexpr (std::is_pointer_v<std::remove_reference_t<T>>) {
            return static_cast<T>(storage.object);
        } else {
            return static_cast<T>(*storage);
        }
    }
};

inline DataValue DescribeResult(Channel& channel, const RE::TESForm* form)
{
    if (form == nullptr) {
        return nullptr;
    }
    const auto& serializer = channel.Serializer();
    const auto response = serializer.Deserialize(channel.Call(serializer.Serialize(
        DataValue{{"method", "forms.describe"}, {"arguments", {{"formId", form->GetFormID()}}}})));
    if (!response.at("success").get<bool>()) {
        throw std::runtime_error(response.at("error").at("message").get<std::string>());
    }
    return response.at("value");
}

template<class Invoke>
DataValue EncodeEngineResult(Channel& channel, Invoke&& invoke)
{
    using Result = std::invoke_result_t<Invoke>;
    using Value = NativeValue<Result>;
    if constexpr (std::is_void_v<Result>) {
        std::invoke(std::forward<Invoke>(invoke));
        return nullptr;
    } else if constexpr (IsFormIdentity<Result>) {
        if constexpr (std::is_pointer_v<std::remove_reference_t<Result>>) {
            return DescribeResult(channel, std::invoke(std::forward<Invoke>(invoke)));
        } else {
            return DescribeResult(channel, std::addressof(std::invoke(std::forward<Invoke>(invoke))));
        }
    } else if constexpr (std::same_as<Value, std::string_view>) {
        return std::string(std::invoke(std::forward<Invoke>(invoke)));
    } else if constexpr (std::same_as<Value, const char*>) {
        const auto* text = std::invoke(std::forward<Invoke>(invoke));
        return text != nullptr ? DataValue(std::string(text)) : DataValue(nullptr);
    } else {
        static_assert(!std::is_pointer_v<Value>);
        static_assert(!std::is_reference_v<Result> ||
            (std::is_lvalue_reference_v<Result> && std::is_const_v<std::remove_reference_t<Result>>));
        return Codec<Value>::Encode(std::invoke(std::forward<Invoke>(invoke)));
    }
}

template<class... Args, std::size_t... I>
auto DecodeEngineArguments(Channel& channel, const DataValue& value,
    const std::array<std::string, sizeof...(Args)>& names, std::index_sequence<I...>)
{
    // Some instantiations use zero arguments or value-only codecs.
    (void)channel;
    (void)names;
    if constexpr (sizeof...(Args) == 0) {
        if (!value.is_null() && !value.is_object()) {
            throw std::invalid_argument("Expected null or an argument object.");
        }
    } else if (!value.is_object()) {
        throw std::invalid_argument("Expected an argument object.");
    }
    return std::tuple<typename EngineArgument<Args>::Storage...>{
        EngineArgument<Args>::Decode(channel, value.at(names[I]))...};
}

}

template<auto Target, class... Args, class Resolve>
void EngineMethod(RegistrationScope& scope, Channel& channel, std::string route, Resolve resolve,
    std::array<std::string, sizeof...(Args)> names)
{
    static_assert(std::is_member_function_pointer_v<decltype(Target)>);
    detail::ValidateNames(names);
    scope.Add(std::move(route), [&channel, resolve = std::move(resolve), names = std::move(names)](const DataValue& value) {
        auto receiver = std::invoke(resolve, value);
        auto arguments = detail::DecodeEngineArguments<Args...>(channel, value, names, std::index_sequence_for<Args...>{});
        return detail::EncodeEngineResult(channel, [&]() -> decltype(auto) {
            return std::apply([&](auto&... stored) -> decltype(auto) {
                return std::invoke(Target, *receiver, detail::EngineArgument<Args>::Get(stored)...);
            }, arguments);
        });
    });
}

template<auto Target, class... Args>
void EngineFunction(RegistrationScope& scope, Channel& channel, std::string route,
    std::array<std::string, sizeof...(Args)> names)
{
    static_assert(!std::is_member_pointer_v<decltype(Target)>);
    detail::ValidateNames(names);
    scope.Add(std::move(route), [&channel, names = std::move(names)](const DataValue& value) {
        RequireWorld(channel);
        auto arguments = detail::DecodeEngineArguments<Args...>(channel, value, names, std::index_sequence_for<Args...>{});
        return detail::EncodeEngineResult(channel, [&]() -> decltype(auto) {
            return std::apply([](auto&... stored) -> decltype(auto) {
                return std::invoke(Target, detail::EngineArgument<Args>::Get(stored)...);
            }, arguments);
        });
    });
}

}
