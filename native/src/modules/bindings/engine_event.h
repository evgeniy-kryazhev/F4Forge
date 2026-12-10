#pragma once

#include "event_adapter.h"
#include <RE/Fallout.h>

namespace f4forge::bindings {

template<class Event>
using EventAdapter = BasicEventAdapter<Event, RE::BSTEventSink<Event>,
    RE::BSTEventSource<Event>, RE::BSEventNotifyControl::kContinue>;

}
