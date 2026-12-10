#include "channel.h"
#include "../modules/game_events/runtime.h"
#include "../modules/papyrus_registration/integer.h"
#include "../modules/prisma_ui/cleanup.h"
#include "../modules/prisma_ui/view_slots.h"
#include "../modules/scaleform/conversion.h"
#include <functional>
#include <iostream>
#include <latch>
#include <limits>
#include <stdexcept>
#include <thread>
#include <variant>
#include <vector>

namespace
{
void Require(bool condition, const char* message)
{
    if (!condition)
    {
        throw std::runtime_error(message);
    }
}

template <class Action>
void RequireFailure(Action action, std::string_view message)
{
    try
    {
        action();
    }
    catch (const std::exception& exception)
    {
        Require(std::string_view(exception.what()).find(message) != std::string_view::npos,
                "Unexpected failure message.");
        return;
    }
    throw std::runtime_error("Expected failure did not occur.");
}

class StrictSerializer final : public f4forge::IDataSerializer
{
public:
    std::string_view Format() const noexcept override { return "strict-json"; }
    std::string Serialize(const f4forge::DataValue& value) const override { return value.dump(); }
    f4forge::DataValue Deserialize(std::string_view bytes) const override
    {
        return f4forge::DataValue::parse(bytes);
    }
};

void CheckErrorTruncation(std::shared_ptr<const f4forge::IDataSerializer> serializer)
{
    f4forge::Channel channel(std::move(serializer));
    std::string failure;
    channel.Add("fail", [&failure](const auto&) -> f4forge::DataValue {
        throw std::runtime_error(failure);
    });
    const auto check = [&](const std::string& message, const std::string& expected) {
        failure = message;
        const auto response = channel.Serializer().Deserialize(
            channel.Call(R"({"method":"fail","arguments":null})"));
        Require(response.at("error").at("code") == "handler_failed", "Error code changed.");
        Require(response.at("error").at("message") == expected, "Error truncation damaged UTF-8.");
    };
    check("Short Ω", "Short Ω");
    check(std::string(4096, 'a'), std::string(4096, 'a'));
    check(std::string(4097, 'a'), std::string(4096, 'a'));
    for (const std::string character : {"Ж", "€", "🌍"})
    {
        for (std::size_t included = 1; included < character.size(); ++included)
        {
            const auto prefix = std::string(4096 - included, 'a');
            check(prefix + character, prefix);
        }
        const auto exact = std::string(4096 - character.size(), 'a') + character;
        check(exact, exact);
        check(exact + "tail", exact);
    }
}

void CheckIntegers()
{
    using f4forge::DataValue;
    using f4forge::papyrus_registration::ReadInteger;
    constexpr auto minimum = std::numeric_limits<std::int32_t>::min();
    constexpr auto maximum = std::numeric_limits<std::int32_t>::max();
    Require(ReadInteger(DataValue(minimum)) == minimum, "Minimum integer rejected.");
    Require(ReadInteger(DataValue(maximum)) == maximum, "Maximum integer rejected.");
    Require(ReadInteger(DataValue(std::uint64_t{maximum})) == maximum, "Unsigned maximum rejected.");
    Require(ReadInteger(DataValue(std::uint64_t{0})) == 0, "Unsigned zero rejected.");
    const std::vector<DataValue> outOfRange{
        std::int64_t{minimum} - 1, std::int64_t{maximum} + 1,
        std::uint64_t{maximum} + 1, std::numeric_limits<std::uint64_t>::max(),
        std::numeric_limits<std::int64_t>::min(), std::numeric_limits<std::int64_t>::max()};
    for (const auto& value : outOfRange)
    {
        bool rejected = false;
        try
        {
            ReadInteger(DataValue::parse(value.dump()));
        }
        catch (const std::out_of_range&)
        {
            rejected = true;
        }
        Require(rejected, "Out-of-range Papyrus integer was accepted.");
    }
    for (const auto& value : std::vector<DataValue>{1.5, true, "42", nullptr})
    {
        bool rejected = false;
        try
        {
            ReadInteger(value);
        }
        catch (const std::invalid_argument&)
        {
            rejected = true;
        }
        Require(rejected, "Non-integer Papyrus value was accepted.");
    }
}

struct Renderer
{
    bool valid = true;
    bool focused = true;
    bool destroyed = false;
    bool destroyedWhileFocused = false;

    bool IsValid(int handle) const noexcept { return valid && handle == 7; }
    void Unfocus(int) noexcept { focused = false; }
    void Destroy(int) noexcept
    {
        destroyedWhileFocused = focused;
        destroyed = true;
        valid = false;
    }
};

void CheckCleanup()
{
    Renderer renderer;
    std::vector<std::function<void()>> queue;
    const auto enqueue = [&queue](auto task) { queue.emplace_back(std::move(task)); };
    bool delivered = false;
    {
        f4forge::Channel channel;
        f4forge::game_events::Runtime runtime;
        runtime.Start(channel, [](std::string_view) {});
        queue.emplace_back([&] { runtime.Invoke([&] { delivered = true; }); });
        f4forge::prisma_ui::QueueDestruction(&renderer, 7, enqueue);
        Require(!renderer.destroyed, "Cleanup must wait for the game-thread queue.");
        runtime.Stop();
        queue.front()();
        Require(!delivered, "Stopped runtime still delivers notifications.");
        queue.erase(queue.begin());
    }
    // Execute cleanup after both the runtime and channel have been destroyed.
    queue.front()();
    Require(renderer.destroyed && !renderer.focused && !renderer.destroyedWhileFocused,
            "Shutdown cleanup must unfocus before destroying the view.");
    queue.clear();
    renderer.destroyed = false;
    f4forge::prisma_ui::QueueDestruction(&renderer, 7, enqueue);
    queue.back()();
    Require(!renderer.destroyed, "An invalid view was destroyed twice.");
    f4forge::prisma_ui::QueueDestruction(static_cast<Renderer*>(nullptr), 7, enqueue);
    queue.back()();
}

struct TestView
{
    std::string scope;
    std::uint64_t handle = 0;
    std::size_t slot = 0;
};

void CheckPrismaSlots()
{
    f4forge::prisma_ui::ViewSlots<TestView, 256> slots;
    auto view = std::make_shared<TestView>("first plugin");
    for (int attempt = 0; attempt < 300; ++attempt)
    {
        RequireFailure([&] { slots.Create(view, [](std::size_t) noexcept { return 0; }); }, "could not create");
        Require(slots.Capture(view->slot).expired(), "Failed creation retained its callback target.");
    }

    std::weak_ptr<TestView> readyDuringCreation;
    slots.Create(view, [&](std::size_t slot) noexcept {
        // A readiness task queued before CreateView returns must keep the
        // original identity and become usable only after commit.
        readyDuringCreation = slots.Capture(slot);
        return 7;
    });
    const auto firstSlot = view->slot;
    Require(firstSlot == 0 && slots.IsLive(firstSlot, readyDuringCreation.lock()), "Immediate readiness lost its owner.");
    std::latch captured{1};
    std::latch retired{1};
    bool staleDelivered = false;
    std::jthread callback([&] {
        const auto current = slots.Capture(firstSlot).lock();
        captured.count_down();
        retired.wait();
        staleDelivered = slots.IsLive(firstSlot, current);
    });
    captured.wait();
    slots.Retire(firstSlot);
    retired.count_down();
    callback.join();
    Require(!staleDelivered, "An in-flight callback was delivered after retirement.");
    Require(slots.Capture(firstSlot).expired(), "A retired view was reachable by a new callback.");

    // A failed F4SE enqueue leaves the native handle eligible for retry.
    Require(slots.TakePending(firstSlot) == 7, "Retirement did not request game-thread destruction.");
    slots.Retry(firstSlot);
    Require(slots.TakePending(firstSlot) == 7, "Failed task submission lost the native handle.");
    slots.DestroyQueued(firstSlot, [&] {
        const auto reentrant = std::make_shared<TestView>("reentrant");
        RequireFailure([&] { slots.Create(reentrant, [](std::size_t) noexcept { return 7; }); }, "during renderer destruction");
    });
    Require(slots.TakePending(firstSlot) == 0, "Completed destruction was queued again.");

    auto next = std::make_shared<TestView>("second plugin");
    slots.Create(next, [](std::size_t) noexcept { return 7; });
    Require(next->slot != firstSlot && !slots.IsLive(firstSlot, readyDuringCreation.lock()),
            "Stale readiness reached a new plugin after renderer handle reuse.");
    auto queuedMessage = slots.Capture(next->slot);
    slots.RetireAll();
    Require(!slots.IsLive(next->slot, queuedMessage.lock()), "Shutdown left a queued callback deliverable.");
    Require(slots.TakePending(next->slot) == 7, "Shutdown did not queue view destruction.");
    slots.DestroyQueued(next->slot, [] {});

    for (std::size_t slot = 2; slot < 256; ++slot)
    {
        slots.Create(next, [](std::size_t) noexcept { return 7; });
        Require(next->slot == slot, "A used callback slot was recycled.");
        slots.Retire(slot);
        Require(slots.TakePending(slot) == 7, "Sequential destruction lost a handle.");
        slots.DestroyQueued(slot, [] {});
    }
    RequireFailure([&] { slots.Create(next, [](std::size_t) noexcept { return 7; }); }, "capacity exhausted");
}

void CheckPrismaPartialCreation()
{
    f4forge::prisma_ui::ViewSlots<TestView, 4> slots;
    const auto first = std::make_shared<TestView>("first");
    const auto collision = std::make_shared<TestView>("collision");
    slots.Create(first, [](std::size_t) noexcept { return 7; });
    slots.Retire(first->slot);
    Require(slots.TakePending(first->slot) == 7, "Missing pending cleanup.");
    RequireFailure([&] { slots.Create(collision, [](std::size_t) noexcept { return 7; }); }, "ambiguous view handle");
    Require(slots.Capture(collision->slot).expired(), "A partially created view accepted callbacks.");
    bool destroyed = false;
    slots.DestroyQueued(first->slot, [&] { destroyed = true; });
    Require(!destroyed, "Old cleanup could destroy a different view with an aliased handle.");

    const auto partial = std::make_shared<TestView>("invalid after creation");
    slots.Create(partial, [](std::size_t) noexcept { return 8; });
    slots.Retire(partial->slot);
    Require(slots.Capture(partial->slot).expired(), "Rollback left a valid callback target.");
    Require(slots.TakePending(partial->slot) == 8, "Rollback did not retain the native handle for cleanup.");
    slots.DestroyQueued(partial->slot, [] {});
    const auto healthy = std::make_shared<TestView>("healthy");
    slots.Create(healthy, [](std::size_t) noexcept { return 9; });
    Require(healthy->slot != partial->slot, "Rollback reused a callback slot already exposed to the renderer.");
}

struct MovieValue
{
    using Array = std::shared_ptr<std::vector<MovieValue>>;
    enum class ValueType { kUndefined, kNull, kBoolean, kInt, kUInt, kNumber, kString, kArray };
    using Storage = std::variant<std::monostate, std::nullptr_t, bool, std::int32_t, std::uint32_t,
                                 double, std::string, Array>;
    Storage data;

    ValueType GetType() const { return static_cast<ValueType>(data.index()); }
    bool IsUndefined() const { return GetType() == ValueType::kUndefined; }
    bool IsBoolean() const { return GetType() == ValueType::kBoolean; }
    bool IsInt() const { return GetType() == ValueType::kInt; }
    bool IsUInt() const { return GetType() == ValueType::kUInt; }
    bool IsNumber() const { return GetType() == ValueType::kNumber; }
    bool IsString() const { return GetType() == ValueType::kString; }
    bool IsArray() const { return GetType() == ValueType::kArray; }
    bool GetBoolean() const { return std::get<bool>(data); }
    std::int32_t GetInt() const { return std::get<std::int32_t>(data); }
    std::uint32_t GetUInt() const { return std::get<std::uint32_t>(data); }
    double GetNumber() const { return std::get<double>(data); }
    const char* GetString() const { return std::get<std::string>(data).c_str(); }
    std::uint32_t GetArraySize() const { return static_cast<std::uint32_t>(std::get<Array>(data)->size()); }
    bool GetElement(std::uint32_t index, MovieValue* element) const
    {
        *element = std::get<Array>(data)->at(index);
        return true;
    }
    bool PushBack(const MovieValue& element)
    {
        std::get<Array>(data)->push_back(element);
        return true;
    }
};

struct TestMovie
{
    TestMovie* asMovieRoot = this;
    int arrays = 0;
    int strings = 0;

    void CreateArray(MovieValue* value)
    {
        ++arrays;
        value->data = std::make_shared<std::vector<MovieValue>>();
    }
    void CreateString(MovieValue* value, const char* text)
    {
        ++strings;
        value->data = std::string(text);
    }
};

void CheckScaleformConversion()
{
    using f4forge::DataValue;
    using namespace f4forge::scaleform;
    TestMovie movie;
    const auto primitiveArray = DataValue::array({nullptr, true, -3, 4.5, "Ω", DataValue::array({42, false})});
    ConversionBudget write;
    ConversionBudget read;
    Require(Read(Write<MovieValue>(movie, primitiveArray, write), read) == primitiveArray, "Primitive array round trip failed.");
    Require(Read(MovieValue{}, read).is_null(), "Undefined no longer converts to null.");
    Require(Read(MovieValue{std::uint32_t{4}}, read) == 4, "Unsigned Scaleform primitive was lost.");
    const auto largestUnsigned = (std::numeric_limits<std::uint64_t>::max)();
    Require(Write<MovieValue>(movie, largestUnsigned, write).GetNumber() > 0, "Unsigned value wrapped during conversion.");

    MovieValue depthValue{nullptr};
    DataValue depthData = nullptr;
    for (unsigned depth = 0; depth != 32; ++depth)
    {
        depthValue = MovieValue{std::make_shared<std::vector<MovieValue>>(1, depthValue)};
        depthData = DataValue::array({depthData});
    }
    Require(Read(depthValue, read) == depthData, "Maximum supported depth was rejected.");
    Write<MovieValue>(movie, depthData, write);
    RequireFailure([&] {
        Read(MovieValue{std::make_shared<std::vector<MovieValue>>(1, depthValue)}, read);
    }, "nesting limit");
    RequireFailure([&] { Write<MovieValue>(movie, DataValue::array({depthData}), write); }, "nesting limit");

    const auto cycle = std::make_shared<std::vector<MovieValue>>();
    cycle->push_back(MovieValue{cycle});
    RequireFailure([&] { Read(MovieValue{cycle}, read); }, "nesting limit");
    cycle->clear();

    const auto repeated = std::make_shared<std::vector<MovieValue>>(40'000, MovieValue{nullptr});
    const MovieValue large{std::make_shared<std::vector<MovieValue>>(2, MovieValue{repeated})};
    ConversionBudget readWide;
    RequireFailure([&] { Read(large, readWide); }, "total node limit");
    const DataValue wideArray(std::vector<int>(40'000));
    ConversionBudget writeWide;
    RequireFailure([&] { Write<MovieValue>(movie, DataValue::array({wideArray, wideArray}), writeWide); }, "total node limit");

    const auto tooWide = std::make_shared<std::vector<MovieValue>>(65'537);
    RequireFailure([&] { Read(MovieValue{tooWide}, read); }, "array is too large");
    const auto createdBefore = movie.arrays;
    RequireFailure([&] { Write<MovieValue>(movie, DataValue(std::vector<int>(65'537)), write); }, "array is too large");
    Require(movie.arrays == createdBefore, "Oversized output array was allocated.");
}

void CheckScaleformBudget()
{
    using f4forge::DataValue;
    using namespace f4forge::scaleform;
    TestMovie movie;

    ConversionBudget exact({3, 4, 40});
    const auto arguments = WriteArguments<MovieValue>(movie, DataValue::array({"ab", "cd"}), exact);
    Require(arguments.size() == 2 && Read(MovieValue{nullptr}, exact).is_null(), "Exact budget rejected.");
    RequireFailure([&] { Read(MovieValue{nullptr}, exact); }, "total node limit");

    ConversionBudget strings({8, 5, 1'000});
    const auto stringsBefore = movie.strings;
    RequireFailure([&] { WriteArguments<MovieValue>(movie, DataValue::array({"abc", "def"}), strings); },
                   "cumulative string byte limit");
    Require(movie.strings == stringsBefore + 1, "String exceeding the shared budget was copied.");

    const MovieValue stringArray{std::make_shared<std::vector<MovieValue>>(
        std::initializer_list<MovieValue>{{std::string("abc")}, {std::string("def")}})};
    ConversionBudget readStrings({8, 5, 1'000});
    RequireFailure([&] { Read(stringArray, readStrings); }, "cumulative string byte limit");

    ConversionBudget smallOutput({100, 100, 27});
    RequireFailure([&] { Read(stringArray, smallOutput); }, "estimated output size limit");
    ConversionBudget scan({1, 100, 15});
    RequireFailure([&] { Read(MovieValue{std::string("abcd")}, scan); }, "estimated output size limit");
    ConversionBudget writeOutput({100, 100, 27});
    RequireFailure([&] { Write<MovieValue>(movie, DataValue::array({"abc", "def"}), writeOutput); },
                   "estimated output size limit");

    const auto maximum = (std::numeric_limits<std::size_t>::max)();
    ConversionBudget overflow({maximum, maximum, maximum});
    overflow.Visit(0);
    RequireFailure([&] { overflow.CopyString(maximum); }, "estimated output size limit");
    RequireFailure([&] { overflow.CheckArray(maximum); }, "array is too large");

    f4forge::Channel channel(std::make_shared<StrictSerializer>());
    channel.Add("test.scaleform", [&](const DataValue& input) -> DataValue {
        ConversionBudget budget({10, 5, 1'000});
        return Read(Write<MovieValue>(movie, input, budget), budget);
    });
    const auto error = channel.Serializer().Deserialize(channel.Call(R"({"method":"test.scaleform","arguments":"abcdef"})"));
    Require(error.at("error").at("code") == "handler_failed", "Scaleform bypassed the Channel error protocol.");
    Require(error.at("error").at("message") == "Scaleform conversion exceeds the cumulative string byte limit.",
            "Scaleform limit was not reported through Channel.");
}
}

int main()
{
    try
    {
        CheckErrorTruncation(f4forge::CreateDataSerializer());
        CheckErrorTruncation(std::make_shared<StrictSerializer>());
        CheckIntegers();
        CheckCleanup();
        CheckPrismaSlots();
        CheckPrismaPartialCreation();
        CheckScaleformConversion();
        CheckScaleformBudget();
        std::cout << "UTF-8, Papyrus, PrismaUI and Scaleform regressions passed\n";
        return 0;
    }
    catch (const std::exception& exception)
    {
        std::cerr << exception.what() << '\n';
        return 1;
    }
}
