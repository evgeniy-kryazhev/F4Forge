#include "../game_events/runtime.h"
#include "../game_events/vtable_hook.h"
#include "game_thread.h"
#include "game_thread_queue.h"
#include <REL/Utility.h>
#include <REX/FModule.h>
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
    HWND window = nullptr;
    DWORD thread = 0;
    std::atomic<std::uint64_t> generation = 0;
    bool accepting = false;
};

WindowQueue queue;
using PeekMessageFunction = decltype(&PeekMessageA);
game_events::VtableHook<PeekMessageFunction> messagePump;
thread_local bool draining = false;

UINT WakeMessage()
{
    static const auto message = RegisterWindowMessageW(L"F4Forge.GameThreadTask");
    return message;
}

PeekMessageFunction* PeekMessageImport()
{
    static auto* const entry = static_cast<PeekMessageFunction*>(
        REX::FModule::GetExecutingModule().GetImportFunctionPointer("PeekMessageA", "USER32.dll"));
    if (entry == nullptr)
    {
        throw std::runtime_error("Could not locate Fallout 4's PeekMessageA import.");
    }
    return entry;
}

PeekMessageFunction ReadPeekMessage()
{
    return *PeekMessageImport();
}

void WritePeekMessage(PeekMessageFunction function)
{
    if (!REL::WriteSafeData(PeekMessageImport(), function))
    {
        throw std::runtime_error("Could not write Fallout 4's PeekMessageA import.");
    }
}

BOOL WINAPI PumpGameThread(LPMSG message, HWND window, UINT minimum, UINT maximum, UINT flags) noexcept;

void DetachPump() noexcept
{
    queue.thread = 0;
    queue.window = nullptr;
    try
    {
        messagePump.Detach(PumpGameThread, ReadPeekMessage, WritePeekMessage);
    }
    catch (...)
    {
        game_events::Host().Report("Could not restore the game-thread message pump import.");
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

void DrainPending(MSG* message)
{
    std::vector<Task> tasks;
    {
        const std::lock_guard lock(queue.gate);
        if (queue.thread != GetCurrentThreadId() || !IsGameThread())
        {
            return;
        }
        if (message != nullptr && message->hwnd == queue.window && message->message == WakeMessage())
        {
            message->message = WM_NULL;
        }
        if (draining || queue.pending.empty())
        {
            return;
        }
        // The game can pump messages without delivering our wake message to a Windows hook.
        // Drain at a verified message-pump boundary; the wake message only wakes the pump.
        tasks.swap(queue.pending);
        if (!queue.accepting)
        {
            DetachPump();
        }
    }
    draining = true;
    for (const auto& task : tasks)
    {
        RunTask(task);
    }
    draining = false;
}

BOOL WINAPI PumpGameThread(LPMSG message, HWND window, UINT minimum, UINT maximum, UINT flags) noexcept
{
    const auto result = messagePump.Original()(message, window, minimum, maximum, flags);
    if ((flags & PM_REMOVE) != 0)
    {
        const auto error = GetLastError();
        try
        {
            DrainPending(result != FALSE ? message : nullptr);
        }
        catch (...)
        {
            game_events::Host().Report("Could not dispatch queued game-thread tasks.");
        }
        SetLastError(error);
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
            canceled.swap(queue.pending);
            DetachPump();
        }
    }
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
    if (!queue.accepting || (queue.thread != 0 && queue.thread != threadId))
    {
        throw std::runtime_error("The game-thread queue is closed or its thread has changed.");
    }
    if (queue.thread == 0)
    {
        messagePump.Attach(PumpGameThread, ReadPeekMessage, WritePeekMessage);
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
