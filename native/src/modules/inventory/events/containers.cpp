#include "containers.h"
#include <RE/Fallout.h>

namespace f4forge::game_events {
namespace {

class ContainerSink final : public RE::BSTEventSink<RE::TESContainerChangedEvent> {
public:
    RE::BSEventNotifyControl ProcessEvent(const RE::TESContainerChangedEvent& event, RE::BSTEventSource<RE::TESContainerChangedEvent>*) override
    {
        Host().Invoke([&] {
            ContainerChanged(Host(), {event.oldContainerFormID, event.newContainerFormID,
                event.baseObjectFormID, event.itemCount, event.referenceFormID});
        });
        return RE::BSEventNotifyControl::kContinue;
    }
};

ContainerSink sink;
std::mutex sourceMutex;
RE::BSTEventSource<RE::TESContainerChangedEvent>* source = nullptr;

void Detach()
{
    std::lock_guard lock(sourceMutex);
    if (source != nullptr) {
        source->UnregisterSink(&sink);
        source = nullptr;
    }
}

const AdapterRegistration adapter({"containers", [](Runtime& runtime, const Message&) {
    if (!runtime.DataReady()) {
        Detach();
        return;
    }
    std::lock_guard lock(sourceMutex);
    if (source == nullptr) {
        source = RE::TESContainerChangedEvent::GetEventSource();
        if (source != nullptr) {
            source->RegisterSink(&sink);
        }
    }
}, Detach});

}
}
