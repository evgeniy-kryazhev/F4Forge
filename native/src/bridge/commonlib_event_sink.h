#pragma once

#include "events.h"
#include <RE/B/BSTEvent.h>
#include <array>
#include <bit>
#include <optional>
#include <string>

namespace f4forge {

// Slots live on the notifying thread's stack until the managed callback returns.
struct EventSnapshot {
    const std::uint64_t* fields;
    std::int32_t count;
};

template <class Event>
struct EventBinding;

// Managed string marshalling reads only bridge-owned storage during synchronous delivery.
template <class Char>
std::optional<std::basic_string<Char>> CopyEventText(const Char* text)
{
    if (!text) {
        return std::nullopt;
    }
    return std::basic_string<Char>(text);
}

template <class Event>
void PublishCommonLibEvent(const Event& event, const void* sender)
{
    EventBinding<Event>::WithSnapshot(event, [sender](const auto& fields) {
        const EventSnapshot snapshot{fields.data(), static_cast<std::int32_t>(fields.size())};
        const F4SEValue payload{ValueType::EventSnapshot, {.pointer = &snapshot}};
        PublishEvent(EventBinding<Event>::Name, sender, payload);
    });
}

template <class Event, void (*Publish)(const Event&, const void*) = PublishCommonLibEvent<Event>>
class CommonLibEventSink final : public RE::BSTEventSink<Event> {
public:
    static CommonLibEventSink& Instance()
    {
        static CommonLibEventSink sink;
        return sink;
    }

    RE::BSEventNotifyControl ProcessEvent(const Event& event, RE::BSTEventSource<Event>* source) override
    {
        Publish(event, source);
        return RE::BSEventNotifyControl::kContinue;
    }
};

}
