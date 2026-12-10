namespace RE {

template<class EventType>
struct BSTEventSource {};

template<class EventType>
struct BSTEventSink {};

struct Actor {
    bool GetReady() const;
    bool SetReady(bool value);
    bool SetReady(float value);
    bool HasFlag();
    static bool Global();
    void* GetUnsafe();
    bool Internal();
};

struct TerminalHacked {
    struct Event {};
    static BSTEventSource<Event>* GetEventSource();
};

struct OtherEvent {
    static BSTEventSource<OtherEvent>* GetEventSource();
};

struct ExcludedEvent {
    static BSTEventSource<ExcludedEvent>* GetEventSource();
};

struct Seen {};
struct Observer : BSTEventSink<Seen> {};

}
