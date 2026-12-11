#include "../../extensions/transport.h"

namespace f4forge::game_events {
namespace {

DataValue CopyEvent(const RE::MenuModeChangeEvent& event)
{
    return {{"menuName", event.menuName.c_str()}, {"enteringMenuMode", event.enteringMenuMode}};
}

DataValue CopyEvent(const RE::MenuModeCounterChangedEvent& event)
{
    return {{"menuName", event.menuName.c_str()}, {"incrementing", event.incrementing}};
}

DataValue CopyEvent(const RE::TutorialEvent& event)
{
    return {{"tutorialName", event.eventName.c_str()},
        {"messageFormId", event.assocMsg != nullptr ? event.assocMsg->GetFormID() : 0U}};
}

template<class Event>
class UiEventSink final : public RE::BSTEventSink<Event> {
public:
    explicit UiEventSink(std::string_view eventName) : eventName_(eventName) {}

    RE::BSEventNotifyControl ProcessEvent(const Event& event, RE::BSTEventSource<Event>*) noexcept override
    {
        auto& host = Host();
        host.Invoke([&] {
            if (host.DataReady()) {
                // The engine can notify while holding its source lock. Copy the
                // payload and defer publication so plugins can call back into UI.
                extensions::Queue([name = eventName_, payload = CopyEvent(event)] {
                    if (Host().DataReady()) {
                        Host().Publish(name, payload);
                    }
                });
            }
        });
        return RE::BSEventNotifyControl::kContinue;
    }

private:
    std::string_view eventName_;
};

UiEventSink<RE::MenuModeChangeEvent> modeSink("game.menu.mode.changed");
UiEventSink<RE::MenuModeCounterChangedEvent> counterSink("game.menu.mode.counter.changed");
UiEventSink<RE::TutorialEvent> tutorialSink("game.ui.tutorial");
std::mutex sourceMutex;
RE::UI* eventSource = nullptr;

void DetachLocked()
{
    if (eventSource != nullptr) {
        eventSource->UnregisterSink(&tutorialSink);
        eventSource->UnregisterSink(&counterSink);
        eventSource->UnregisterSink(&modeSink);
        eventSource = nullptr;
    }
}

void Detach()
{
    const std::lock_guard lock(sourceMutex);
    DetachLocked();
}

void OnMessage(Runtime& runtime, const Message&)
{
    const std::lock_guard lock(sourceMutex);
    if (!runtime.DataReady()) {
        DetachLocked();
        return;
    }
    if (eventSource != nullptr) {
        return;
    }
    eventSource = RE::UI::GetSingleton();
    if (eventSource != nullptr) {
        try {
            eventSource->RegisterSink(&modeSink);
            eventSource->RegisterSink(&counterSink);
            eventSource->RegisterSink(&tutorialSink);
        } catch (...) {
            DetachLocked();
            throw;
        }
    }
}

const AdapterRegistration adapter({"ui_events", OnMessage, Detach});

}
}
