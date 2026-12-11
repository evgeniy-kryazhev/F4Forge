#pragma once

#include <cstdint>
#include <functional>

namespace f4forge::threading
{
enum class TaskLifetime { Framework, Process };

void StartGameThreadQueue();
void StopGameThreadQueue() noexcept;
void PostGameThreadTask(void* window, std::uint32_t threadId, std::function<void()> task,
                        TaskLifetime lifetime = TaskLifetime::Framework);
}
