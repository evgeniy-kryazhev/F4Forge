namespace Other {
template<class EventType>
struct BSTEventSource {};
}

namespace RE {
template<class EventType>
struct BSTEventSource {};

template<class EventType>
struct BSTEventSink {};

struct BSTGlobalEvent {
    template<class EventType>
    struct EventSource : BSTEventSource<EventType> {};
};

template<class EventType>
struct BSTValueEventSource {};

struct Events {
    struct Ready {
        static BSTEventSource<Ready>* GetEventSource();
    };
    struct Menu {};
    struct Seen {};
    struct Unrelated {};
    struct Value {};
    template<class T> struct Typed {};
};

using MenuSource = BSTEventSource<Events::Menu>;

struct Host : MenuSource, BSTEventSink<Events::Seen> {
    MenuSource field;
    static MenuSource& Access();
    static BSTGlobalEvent::EventSource<Events::Typed<int>>* Global();
    BSTEventSource<Events::Typed<float>> typedField;
    BSTValueEventSource<Events::Value> valueField;
    static void Consume(BSTEventSource<Events::Unrelated>* input);
    Other::BSTEventSource<Events::Unrelated> unrelated;
};

template<class EventType>
struct GenericHost : BSTEventSource<EventType> {};

template<class T>
struct GenericPayloadHost : BSTEventSink<Events::Typed<T>> {};
}
