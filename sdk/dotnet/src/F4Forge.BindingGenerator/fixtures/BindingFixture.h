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
    Actor* GetOther() const noexcept;
    void SetOther(const Actor& value);
    void SetCount(int value) noexcept;
    static bool Global();
    void* GetUnsafe();
    bool Internal();
};

namespace Utilities {
    bool IsReady(int value);
}

struct Service {
    static Service* GetSingleton();
    bool Test() const;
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
