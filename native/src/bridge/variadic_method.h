#pragma once

#include "generated_method.h"
#include <bit>
#include <vector>

namespace f4forge::bindings {

// C varargs promote float to double and all narrow integral arguments to int.
inline ffi_type* PromoteVariadic(const F4SEValue& argument, std::uint64_t& slot)
{
    slot = argument.storage;
    switch (argument.type) {
    case ValueType::Bool:
    case ValueType::UInt8:
        slot = static_cast<std::uint8_t>(slot);
        return &ffi_type_sint32;
    case ValueType::Int8:
        slot = static_cast<std::uint32_t>(static_cast<std::int8_t>(slot));
        return &ffi_type_sint32;
    case ValueType::UInt16:
        slot = static_cast<std::uint16_t>(slot);
        return &ffi_type_sint32;
    case ValueType::Int16:
        slot = static_cast<std::uint32_t>(static_cast<std::int16_t>(slot));
        return &ffi_type_sint32;
    case ValueType::Int32: return &ffi_type_sint32;
    case ValueType::UInt32: return &ffi_type_uint32;
    case ValueType::Int64: return &ffi_type_sint64;
    case ValueType::UInt64: return &ffi_type_uint64;
    case ValueType::Pointer: return &ffi_type_pointer;
    case ValueType::Double: return &ffi_type_double;
    case ValueType::Float:
        slot = std::bit_cast<std::uint64_t>(static_cast<double>(argument.number));
        return &ffi_type_double;
    default: return nullptr;
    }
}

template<auto Method, class Result, class... Fixed>
F4SEValue CallVariadic(std::span<const F4SEValue> arguments) noexcept
{
    // The MS x64 member-pointer representation starts with the entry point.
    // The generator takes the member on its declaring class and passes that
    // exact subobject as self, so no base-to-derived adjustment is involved.
#if !defined(_MSC_VER) || !defined(_M_X64)
#error Variadic bindings require the Microsoft x64 calling convention
#endif
    const auto method = Method;
    void (*entry)();
    static_assert(sizeof(method) >= sizeof(entry));
    std::memcpy(&entry, &method, sizeof(entry));
    constexpr std::array<ValueType, sizeof...(Fixed)> tags{Tag<Fixed>()...};
    constexpr std::array<bool, sizeof...(Fixed)> required{std::is_reference_v<Fixed>...};
    if (arguments.size() < tags.size()) {
        return {ValueType::Error, {.error = InvokeError::InvalidArguments}};
    }
    try {
        std::vector<ffi_type*> types{FfiType<Fixed>()...};
        types.reserve(arguments.size());
        std::vector<std::uint64_t> storage(arguments.size());
        std::vector<void*> slots(arguments.size());
        for (std::size_t index = 0; index < arguments.size(); ++index) {
            const auto& argument = arguments[index];
            if (index < tags.size()) {
                if (argument.type != tags[index] || (required[index] && !argument.pointer)) {
                    return {ValueType::Error, {.error = InvokeError::InvalidArguments}};
                }
                storage[index] = argument.storage;
            } else {
                auto* type = PromoteVariadic(argument, storage[index]);
                if (!type) {
                    return {ValueType::Error, {.error = InvokeError::InvalidArguments}};
                }
                types.push_back(type);
            }
            slots[index] = &storage[index];
        }
        ffi_type* resultType = &ffi_type_void;
        if constexpr (!std::is_void_v<Result>) {
            resultType = FfiType<Result>();
        }
        ffi_cif signature{};
        if (ffi_prep_cif_var(&signature, FFI_DEFAULT_ABI, static_cast<unsigned>(tags.size()),
                static_cast<unsigned>(types.size()), resultType, types.data()) != FFI_OK) {
            return {ValueType::Error, {.error = InvokeError::InvalidArguments}};
        }
        F4SEValue result{};
        if constexpr (std::is_void_v<Result>) {
            result.type = ValueType::Void;
        } else {
            result.type = Tag<Result>();
        }
        ffi_call(&signature, entry, &result.storage, slots.data());
        return result;
    } catch (...) {
        return {ValueType::Error, {.error = InvokeError::NativeException}};
    }
}

}
