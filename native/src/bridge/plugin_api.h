#pragma once

#include "events.h"
#include <utility>
#include <array>
#include <atomic>
#include <bit>
#include <cstring>
#include <type_traits>

namespace f4forge::plugins {

using Export = void (*)();
Export LoadedExport(const char* name) noexcept;

// Each generated resolver has its own cache. An early miss is retried after plugin load.
template<class Getter, class Query>
auto Resolve(const char* name, Query query) noexcept
{
    using Pointer = decltype(query(std::declval<Getter>()));
    static std::atomic<Pointer> cached{};
    auto table = cached.load();
    if (!table) {
        if (const auto proc = LoadedExport(name)) {
            table = query(std::bit_cast<Getter>(proc));
            if (table) {
                cached.store(table);
            }
        }
    }
    return table;
}

struct CallbackMessage {
    const std::uint64_t* values;
    std::int32_t count;
    std::uint64_t reply;
};

template<class T>
std::uint64_t CallbackArgument(const T& argument) noexcept
{
    if constexpr (std::is_class_v<T> || std::is_union_v<T>) {
        return reinterpret_cast<std::uintptr_t>(&argument);
    } else {
        std::uint64_t bits{};
        static_assert(sizeof(argument) <= sizeof(bits));
        std::memcpy(&bits, &argument, sizeof(argument));
        return bits;
    }
}

template<class Result, class... Args>
Result Notify(const char* event, std::uint64_t failure, const Args&... args) noexcept
{
    const std::array<std::uint64_t, sizeof...(Args)> values{CallbackArgument(args)...};
    CallbackMessage message{values.data(), static_cast<std::int32_t>(values.size()), failure};
    const F4SEValue payload{ValueType::Callback, {.pointer = &message}};
    if (!PublishEvent(event, nullptr, payload)) {
        message.reply = failure;
    }
    if constexpr (!std::is_void_v<Result>) {
        Result result{};
        static_assert(sizeof(result) <= sizeof(message.reply));
        std::memcpy(&result, &message.reply, sizeof(result));
        return result;
    }
}

}
