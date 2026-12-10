#include "../../bindings/engine_event.h"

namespace f4forge::terminal {
namespace {

using Event = RE::TerminalHacked::Event;
bindings::EventAdapter<Event> sink("game.terminal.hacked",
    [](const Event&) -> std::optional<DataValue> { return DataValue::object(); });
std::mutex lifecycle;

const game_events::AdapterRegistration adapter({"terminal.hacked",
    [](game_events::Runtime& runtime, const game_events::Message&) {
        std::lock_guard lock(lifecycle);
        if (runtime.DataReady()) {
            sink.Attach([] { return RE::TerminalHacked::GetEventSource(); });
        } else {
            sink.Detach();
        }
    },
    [] {
        std::lock_guard lock(lifecycle);
        sink.Detach();
    }});

}
}
