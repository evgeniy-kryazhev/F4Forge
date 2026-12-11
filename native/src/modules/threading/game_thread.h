#pragma once

#include <cstdint>
#include <functional>

namespace f4forge::threading
{
struct GameThreadIdentity
{
    std::uint32_t expected;
    std::uint32_t current;

    [[nodiscard]] bool IsCurrent() const noexcept { return expected != 0 && expected == current; }
};

[[nodiscard]] GameThreadIdentity IdentifyGameThread();
[[nodiscard]] bool IsGameThread();
void Queue(std::function<void()> task);
// For native cleanup that retains no framework or plugin callback state.
void QueueCleanup(std::function<void()> task);
}
