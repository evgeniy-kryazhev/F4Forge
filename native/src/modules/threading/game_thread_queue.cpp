#include "../game_events/runtime.h"
#include "game_thread_queue.h"
#include <Windows.h>
#include <algorithm>
#include <atomic>
#include <mutex>
#include <system_error>
#include <utility>
#include <vector>

namespace f4forge::threading
{
namespace
{
struct Task
{
    std::function<void()> action;
    TaskLifetime lifetime;
    std::uint64_t generation;
};

struct WindowQueue
{
    std::mutex gate;
    std::vector<Task> pending;
    HHOOK hook = nullptr;
    HWND window = nullptr;
    DWORD thread = 0;
    std::atomic<std::uint64_t> generation = 0;
    bool accepting = false;
};

WindowQueue queue;

UINT WakeMessage()
{
    static const auto message = RegisterWindowMessageW(L"F4Forge.GameThreadTask");
    return message;
}

HHOOK DetachHook()
{
    queue.thread = 0;
    queue.window = nullptr;
    return std::exchange(queue.hook, nullptr);
}

void RemoveHook(HHOOK hook) noexcept
{
    if (hook != nullptr && !UnhookWindowsHookEx(hook))
    {
        game_events::Host().Report("Could not remove the game-thread message hook.");
    }
}

void RunTask(const Task& task) noexcept
{
    if (task.lifetime == TaskLifetime::Framework)
    {
        game_events::Host().Invoke([&] {
            if (queue.generation.load() == task.generation)
            {
                task.action();
            }
        });
        return;
    }
    try
    {
        task.action();
    }
    catch (const std::exception& exception)
    {
        game_events::Host().Report(exception.what());
    }
    catch (...)
    {
        game_events::Host().Report("Unknown game-thread cleanup failure.");
    }
}

LRESULT CALLBACK OnMessage(int code, WPARAM removal, LPARAM data) noexcept
{
    std::vector<Task> tasks;
    HHOOK detached = nullptr;
    try
    {
        if (code == HC_ACTION && removal == PM_REMOVE)
        {
            auto& message = *reinterpret_cast<MSG*>(data);
            if (message.message == WakeMessage())
            {
                std::lock_guard lock(queue.gate);
                if (message.hwnd == queue.window && GetCurrentThreadId() == queue.thread)
                {
                    message.message = WM_NULL;
                    tasks.swap(queue.pending);
                    if (!queue.accepting)
                    {
                        detached = DetachHook();
                    }
                }
            }
        }
    }
    catch (...)
    {
        game_events::Host().Report("Could not take queued game-thread tasks.");
    }
    const auto result = CallNextHookEx(nullptr, code, removal, data);
    RemoveHook(detached);
    for (const auto& task : tasks)
    {
        // Dispatch outside the queue lock: callbacks can submit another task.
        RunTask(task);
    }
    return result;
}
}

void StartGameThreadQueue()
{
    std::lock_guard lock(queue.gate);
    ++queue.generation;
    queue.accepting = true;
}

void StopGameThreadQueue() noexcept
{
    HHOOK hook = nullptr;
    std::vector<Task> canceled;
    {
        std::lock_guard lock(queue.gate);
        queue.accepting = false;
        ++queue.generation;
        const auto hasCleanup = std::ranges::any_of(queue.pending, [](const Task& task) {
            return task.lifetime == TaskLifetime::Process;
        });
        // Renderer cleanup can still use the window after the event runtime stops.
        if (!hasCleanup)
        {
            hook = DetachHook();
            canceled.swap(queue.pending);
        }
    }
    RemoveHook(hook);
}

void PostGameThreadTask(void* target, std::uint32_t threadId, std::function<void()> task, TaskLifetime lifetime)
{
    const auto window = static_cast<HWND>(target);
    DWORD ownerProcess = 0;
    if (window == nullptr || threadId == 0 || GetWindowThreadProcessId(window, &ownerProcess) != threadId ||
        ownerProcess != GetCurrentProcessId())
    {
        throw std::runtime_error("The Fallout 4 window does not belong to the game thread.");
    }
    const auto wake = WakeMessage();
    if (wake == 0)
    {
        throw std::runtime_error("Could not register the game-thread wake message.");
    }

    std::lock_guard lock(queue.gate);
    if (!queue.accepting || (queue.hook != nullptr && queue.thread != threadId))
    {
        throw std::runtime_error("The game-thread queue is closed or its thread has changed.");
    }
    if (queue.hook == nullptr)
    {
        // Use a hook on this process's verified game thread, not a desktop-wide hook.
        queue.hook = SetWindowsHookExW(WH_GETMESSAGE, OnMessage, nullptr, threadId);
        if (queue.hook == nullptr)
        {
            throw std::system_error(static_cast<int>(GetLastError()), std::system_category(),
                                    "Could not install the game-thread message hook");
        }
        queue.thread = threadId;
    }
    queue.window = window;
    queue.pending.push_back({std::move(task), lifetime, queue.generation.load()});
    if (!PostMessageW(window, wake, 0, 0))
    {
        const auto error = GetLastError();
        task = std::move(queue.pending.back().action);
        queue.pending.pop_back();
        throw std::system_error(static_cast<int>(error), std::system_category(),
                                "Could not wake the game thread");
    }
}
}
