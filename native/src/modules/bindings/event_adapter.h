#pragma once

#include "../game_events/runtime.h"
#include <functional>
#include <mutex>
#include <optional>
#include <utility>

namespace f4forge::bindings {

// Source selection and payload ownership are explicit policies. The engine's
// lifecycle callback owns attachment; the Runtime owns publication leases.
template<class Event, class Sink, class Source, auto Continue>
class BasicEventAdapter final : public Sink {
public:
    using Result = decltype(Continue);
    using Mapper = std::function<std::optional<DataValue>(const Event&)>;
    using SourceProvider = std::function<Source*()>;

    BasicEventAdapter(std::string route, Mapper mapper)
        : route_(std::move(route)), mapper_(std::move(mapper))
    {
        if (route_.empty() || route_.size() > 256 || !mapper_) {
            throw std::invalid_argument("A valid event route and mapper are required.");
        }
    }

    BasicEventAdapter(const BasicEventAdapter&) = delete;
    BasicEventAdapter& operator=(const BasicEventAdapter&) = delete;

    // Lifecycle calls for one adapter must be serialized by its owner.
    // Never hold an adapter lock while the engine unregisters a sink.
    bool Attach(const SourceProvider& provider)
    {
        if (source_ != nullptr) {
            return true;
        }
        auto* source = provider();
        if (source != nullptr) {
            source->RegisterSink(this);
            source_ = source;
        }
        return source_ != nullptr;
    }

    void Detach()
    {
        if (source_ != nullptr) {
            source_->UnregisterSink(this);
            source_ = nullptr;
        }
    }

    Result ProcessEvent(const Event& event, Source*) override
    {
        game_events::Host().Invoke([&] {
            if (auto payload = mapper_(event)) {
                game_events::Host().Publish(route_, *payload);
            }
        });
        return Continue;
    }

private:
    std::string route_;
    Mapper mapper_;
    Source* source_ = nullptr;
};

}
