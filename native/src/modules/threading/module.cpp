#include "channel.h"
#include "components.h"
#include "game_thread.h"
#include "game_thread_queue.h"
#include "../game_events/runtime.h"
#include <RE/M/Main.h>

namespace f4forge::threading {

GameThreadIdentity IdentifyGameThread()
{
    const auto* main = RE::Main::GetSingleton();
    return {main != nullptr ? main->threadID : 0, REX::W32::GetCurrentThreadId()};
}

bool IsGameThread()
{
    return IdentifyGameThread().IsCurrent();
}

namespace {

void Post(std::function<void()> task, TaskLifetime lifetime)
{
    const auto* main = RE::Main::GetSingleton();
    if (main == nullptr) {
        throw std::runtime_error("The Fallout 4 game thread is unavailable.");
    }
    PostGameThreadTask(main->hwnd, main->threadID, std::move(task), lifetime);
}

// Start the dispatcher before its consumers and stop it after they detach.
const ComponentRegistration queueComponent({"game_thread.queue",
    [](Channel&, const std::filesystem::path&) { StartGameThreadQueue(); },
    StopGameThreadQueue});

std::vector<std::uint64_t> registrations;
Channel* activeChannel = nullptr;
std::atomic<std::uint64_t> generation = 0;

const ComponentRegistration component({"threading",
    [](Channel& channel, const std::filesystem::path&) {
        activeChannel = &channel;
        ++generation;
        registrations.reserve(2);
        registrations.push_back(channel.Add("threading.is_game_thread", [](const DataValue&) {
            return IsGameThread();
        }));
        registrations.push_back(channel.Add("threading.enqueue", [](const DataValue& arguments) {
            const auto id = arguments.at("taskId").get<std::string>();
            if (id.empty() || id.size() > 128 || id.find('\0') != std::string::npos) {
                throw std::invalid_argument("A valid game-thread task identifier is required.");
            }
            const auto queuedGeneration = generation.load();
            Queue([id, queuedGeneration] {
                if (generation.load() == queuedGeneration) {
                    game_events::Host().Publish("threading.execute", {{"taskId", id}});
                }
            });
            return true;
        }));
    },
    [] {
        ++generation;
        if (activeChannel != nullptr) {
            for (const auto registration : registrations) {
                activeChannel->Remove(registration);
            }
        }
        registrations.clear();
        activeChannel = nullptr;
    }});

}

void Queue(std::function<void()> task)
{
    Post(std::move(task), TaskLifetime::Framework);
}

void QueueCleanup(std::function<void()> task)
{
    Post(std::move(task), TaskLifetime::Process);
}

}
