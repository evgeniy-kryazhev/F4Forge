#pragma once

#include "engine_event.h"
#include "receiver_policies.h"
#include <memory>

namespace f4forge::bindings {

// Automatically discovered event sources are attached on explicit first use,
// not on startup. The sink stays attached until the host stops or data is
// no longer ready; plugin subscription ownership remains in PluginContext.
template<class Event, auto Source>
class StaticSignal final {
public:
    StaticSignal(std::string route, std::string activationRoute)
        : sink_(std::move(route), [](const Event&) -> std::optional<DataValue> {
            return DataValue::object();
        }), activationRoute_(std::move(activationRoute))
    {
    }

    void Start(Channel& channel)
    {
        auto scope = std::make_unique<RegistrationScope>(channel);
        scope->Add(activationRoute_, [this, &channel](const DataValue& arguments) -> DataValue {
            if (!arguments.is_null() && (!arguments.is_object() || !arguments.empty())) {
                throw std::invalid_argument("Signal activation takes no arguments.");
            }
            RequireWorld(channel);
            std::lock_guard lock(lifecycle_);
            sink_.Attach([] { return Source(); });
            return true;
        });
        registrations_ = std::move(scope);
    }

    void OnMessage(game_events::Runtime& runtime, const game_events::Message&)
    {
        if (!runtime.DataReady()) {
            Detach();
        }
    }

    void Detach()
    {
        std::lock_guard lock(lifecycle_);
        sink_.Detach();
    }

    void Stop()
    {
        registrations_.reset();
        Detach();
    }

private:
    EventAdapter<Event> sink_;
    std::string activationRoute_;
    std::mutex lifecycle_;
    std::unique_ptr<RegistrationScope> registrations_;
};

}
