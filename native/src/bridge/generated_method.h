#pragma once

#include "method_registry.h"
#include <ffi.h>
#include <array>
#include <bit>
#include <memory>
#include <cstring>
#include <functional>
#include <tuple>
#include <type_traits>

namespace f4forge::bindings {

template<class Result, class... Arguments>
struct SignatureTypes {
    using Return = Result;
    template<std::size_t Index>
    using Argument = std::tuple_element_t<Index, std::tuple<Arguments...>>;
};

// These declarations are used only by decltype. Overload deduction preserves
// native template arguments that the CppSharp AST does not serialize.
template<class R, class... A>
SignatureTypes<R, A...> SignatureOf(R (*)(A...));

template<class R, class C, class... A>
SignatureTypes<R, A...> SignatureOf(R (C::*)(A...));

template<class R, class C, class... A>
SignatureTypes<R, A...> SignatureOf(R (C::*)(A...) const);

inline void Register(MethodRegistry& registry, const char* signature, const char* shortName, MethodHandler handler)
{
    registry.Register(signature, handler);
    registry.Register(shortName, handler);
}

// libffi only sees scalar C arguments. References are borrowed pointers, and C++
// performs member dispatch (including virtual dispatch) inside the compiled thunk.
template<class T> struct WireType { using Type = T; };
template<class T> struct WireType<T*> { using Type = void*; };
template<class T> struct WireType<T&> { using Type = void*; };
template<class T> struct WireType<T&&> { using Type = void*; };
template<> struct WireType<std::nullptr_t> { using Type = void*; };
template<> struct WireType<bool> { using Type = std::uint8_t; };
template<class T> requires std::is_enum_v<T>
struct WireType<T> { using Type = std::underlying_type_t<T>; };
template<class T> requires (std::is_class_v<T> || std::is_union_v<T>)
struct WireType<T> { using Type = void*; };
template<class T> using Wire = typename WireType<T>::Type;

template<class T>
constexpr ValueType Tag()
{
    if constexpr (!std::is_same_v<T, std::remove_cv_t<T>>) {
        return Tag<std::remove_cv_t<T>>();
    } else if constexpr (std::is_enum_v<T>) {
        return Tag<std::underlying_type_t<T>>();
    } else if constexpr (std::is_null_pointer_v<T> || std::is_pointer_v<T> || std::is_reference_v<T> || std::is_class_v<T> || std::is_union_v<T>) {
        return ValueType::Pointer;
    } else if constexpr (std::is_same_v<T, bool>) {
        return ValueType::Bool;
    } else if constexpr (std::is_integral_v<T> && sizeof(T) == 4 && std::is_signed_v<T>) {
        return ValueType::Int32;
    } else if constexpr (std::is_integral_v<T> && sizeof(T) == 4 && !std::is_signed_v<T>) {
        return ValueType::UInt32;
    } else if constexpr (std::is_same_v<T, float>) {
        return ValueType::Float;
    } else if constexpr (std::is_same_v<T, double> || std::is_same_v<T, long double>) {
        static_assert(sizeof(T) == sizeof(double));
        return ValueType::Double;
    } else if constexpr (std::is_integral_v<T> && sizeof(T) == 1) {
        return std::is_signed_v<T> ? ValueType::Int8 : ValueType::UInt8;
    } else if constexpr (std::is_integral_v<T> && sizeof(T) == 2) {
        return std::is_signed_v<T> ? ValueType::Int16 : ValueType::UInt16;
    } else if constexpr (std::is_integral_v<T> && sizeof(T) == 8) {
        return std::is_signed_v<T> ? ValueType::Int64 : ValueType::UInt64;
    } else {
        static_assert(std::is_void_v<T>, "Unsupported binding type");
        return ValueType::Void;
    }
}

template<class T>
ffi_type* FfiType()
{
    if constexpr (Tag<T>() == ValueType::Pointer) {
        return &ffi_type_pointer;
    } else if constexpr (Tag<T>() == ValueType::Bool) {
        return &ffi_type_uint8;
    } else if constexpr (Tag<T>() == ValueType::Int32) {
        return &ffi_type_sint32;
    } else if constexpr (Tag<T>() == ValueType::UInt32) {
        return &ffi_type_uint32;
    } else if constexpr (Tag<T>() == ValueType::Double) {
        return &ffi_type_double;
    } else if constexpr (Tag<T>() == ValueType::Int8) {
        return &ffi_type_sint8;
    } else if constexpr (Tag<T>() == ValueType::UInt8) {
        return &ffi_type_uint8;
    } else if constexpr (Tag<T>() == ValueType::Int16) {
        return &ffi_type_sint16;
    } else if constexpr (Tag<T>() == ValueType::UInt16) {
        return &ffi_type_uint16;
    } else if constexpr (Tag<T>() == ValueType::Int64) {
        return &ffi_type_sint64;
    } else if constexpr (Tag<T>() == ValueType::UInt64) {
        return &ffi_type_uint64;
    } else {
        static_assert(Tag<T>() == ValueType::Float);
        return &ffi_type_float;
    }
}

template<class T>
decltype(auto) Decode(Wire<T> value)
{
    if constexpr (std::is_null_pointer_v<T>) {
        return nullptr;
    } else if constexpr (std::is_rvalue_reference_v<T>) {
        return std::move(*static_cast<std::remove_reference_t<T>*>(value));
    } else if constexpr (std::is_lvalue_reference_v<T>) {
        return *static_cast<std::remove_reference_t<T>*>(value);
    } else if constexpr (std::is_class_v<T> || std::is_union_v<T>) {
        return *static_cast<const T*>(value);
    } else if constexpr (std::is_pointer_v<T>) {
        return reinterpret_cast<T>(value);
    } else {
        return static_cast<T>(value);
    }
}

template<class T>
F4SEValue Encode(T value)
{
    F4SEValue result{Tag<T>(), {}};
    if constexpr (std::is_enum_v<T>) {
        result = Encode(static_cast<std::underlying_type_t<T>>(value));
    } else if constexpr (std::is_null_pointer_v<T>) {
        result.storage = 0;
    } else if constexpr (std::is_pointer_v<T>) {
        result.storage = reinterpret_cast<std::uintptr_t>(value);
    } else {
        static_assert(std::is_arithmetic_v<T> && sizeof(T) <= sizeof(result.storage));
        std::memcpy(&result.storage, &value, sizeof(T));
    }
    return result;
}

template<class... Args>
struct CallSignature {
    std::array<ffi_type*, 1 + sizeof...(Args)> types{&ffi_type_pointer, FfiType<Args>()...};
    ffi_cif cif{};
    ffi_status status = ffi_prep_cif(&cif, FFI_DEFAULT_ABI, static_cast<unsigned>(types.size()), &ffi_type_void, types.data());
};

template<class... Args>
F4SEValue InvokeThunk(std::span<const F4SEValue> arguments, void (*thunk)(F4SEValue*, Wire<Args>...) noexcept)
{
    constexpr std::array<ValueType, sizeof...(Args)> tags{Tag<Args>()...};
    constexpr std::array<bool, sizeof...(Args)> required{(std::is_reference_v<Args> || std::is_class_v<Args> || std::is_union_v<Args>)...};
    if (arguments.size() != tags.size()) {
        return {ValueType::Error, {.error = InvokeError::InvalidArguments}};
    }
    constexpr std::array<bool, sizeof...(Args)> nullOnly{std::is_null_pointer_v<Args>...};
    F4SEValue result{};
    auto* output = &result;
    std::array<void*, 1 + sizeof...(Args)> slots{&output};
    for (std::size_t index = 0; index < arguments.size(); ++index) {
        const auto& value = arguments[index];
        if (value.type != tags[index] || (required[index] && !value.pointer) || (nullOnly[index] && value.pointer)) {
            return {ValueType::Error, {.error = InvokeError::InvalidArguments}};
        }
        slots[index + 1] = const_cast<void*>(static_cast<const void*>(&value.storage));
    }
    // ffi_cif retains the address of its argument-type array.
    static CallSignature<Args...> signature;
    if (signature.status != FFI_OK) {
        return {ValueType::Error, {.error = InvokeError::RegistryUnavailable}};
    }
    ffi_call(&signature.cif, FFI_FN(thunk), nullptr, slots.data());
    return result;
}

template<class T, class... Args>
T Construct(Args... arguments)
{
    return T(std::forward<Args>(arguments)...);
}

template<auto Method, class... Args>
F4SEValue Call(std::span<const F4SEValue> arguments) noexcept
{
    return InvokeThunk<Args...>(arguments, +[](F4SEValue* result, Wire<Args>... values) noexcept {
        try {
            using Result = std::invoke_result_t<decltype(Method), decltype(Decode<Args>(values))...>;
            if constexpr (std::is_void_v<Result>) {
                std::invoke(Method, Decode<Args>(values)...);
                *result = {ValueType::Void, {}};
            } else if constexpr (std::is_reference_v<Result>) {
                auto&& reference = std::invoke(Method, Decode<Args>(values)...);
                *result = Encode(std::addressof(reference));
            } else if constexpr (std::is_class_v<Result> || std::is_union_v<Result>) {
                // Direct initialization supports immovable C++ results.
                struct Storage { Result value; };
                std::shared_ptr<Storage> owner(new Storage{std::invoke(Method, Decode<Args>(values)...)});
                const auto address = std::addressof(owner->value);
                TrackOwnedResult(std::shared_ptr<const void>(std::move(owner), address));
                *result = {ValueType::OwnedValue, {.pointer = address}};
            } else {
                *result = Encode(std::invoke(Method, Decode<Args>(values)...));
            }
        } catch (...) {
            *result = {ValueType::Error, {.error = InvokeError::NativeException}};
        }
    });
}

}
