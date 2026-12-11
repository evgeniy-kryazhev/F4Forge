#include "objects.h"
#include <RE/Fallout.h>

namespace f4forge::game_events {
namespace {

class ObjectSink final : public RE::BSTEventSink<RE::TESObjectLoadedEvent> {
public:
    RE::BSEventNotifyControl ProcessEvent(const RE::TESObjectLoadedEvent& event, RE::BSTEventSource<RE::TESObjectLoadedEvent>*) override
    {
        Host().Invoke([&] {
            ObjectLoaded(Host(), event.formID, event.loaded);
        });
        return RE::BSEventNotifyControl::kContinue;
    }
};

ObjectSink sink;
std::mutex sourceMutex;
RE::BSTEventSource<RE::TESObjectLoadedEvent>* source = nullptr;

void Detach()
{
    std::lock_guard lock(sourceMutex);
    if (source != nullptr) {
        source->UnregisterSink(&sink);
        source = nullptr;
    }
}

const AdapterRegistration adapter({"objects", [](Runtime& runtime, const Message&) {
    if (!runtime.DataReady()) {
        Detach();
        return;
    }
    std::lock_guard lock(sourceMutex);
    if (source == nullptr) {
        source = RE::TESObjectLoadedEvent::GetEventSource();
        if (source != nullptr) {
            source->RegisterSink(&sink);
        }
    }
}, Detach});

}
}
