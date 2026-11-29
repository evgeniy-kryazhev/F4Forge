#include "dotnet_sdk.h"
#include "bridge/events.h"
#include "bridge/method_registry.h"
#include <F4SE/F4SE.h>
#include <REX/REX.h>
#include <Windows.h>
#ifdef ERROR
#undef ERROR
#endif
#include <stdexcept>
#include <vector>
#include <chrono>

namespace {

void PollPluginReloads()
{
    using Clock = std::chrono::steady_clock;
    static Clock::time_point nextPoll{};
    const auto now = Clock::now();
    if (now < nextPoll) {
        return;
    }
    nextPoll = now + std::chrono::milliseconds(250);
    const f4forge::F4SEValue tick{f4forge::ValueType::Int32, {.integer = 1}};
    f4forge::PublishEvent("F4Forge.PollPluginReloads", nullptr, tick);
}

void OnF4SEMessage(F4SE::MessagingInterface::Message* message)
{
    if (!message) {
        return;
    }
    try {
        if (message->type == F4SE::MessagingInterface::kPostPostLoad) {
            const f4forge::F4SEValue ready{f4forge::ValueType::Int32, {.integer = 1}};
            f4forge::PublishEvent("F4SE.PostPostLoad", nullptr, ready);
        } else if (message->type == F4SE::MessagingInterface::kInputLoaded) {
            f4forge::RegisterCommonLibInputHandler();
        } else if (message->type == F4SE::MessagingInterface::kGameDataReady && message->data) {
            // Retry if MenuControls was unavailable at input initialization.
            f4forge::RegisterCommonLibInputHandler();
            f4forge::RegisterCommonLibEventSinks();
        }
    } catch (const std::exception& exception) {
        REX::ERROR("F4Forge event registration: {}", exception.what());
    } catch (...) {
        REX::ERROR("F4Forge: unknown event registration failure");
    }
}

std::filesystem::path PluginDirectory()
{
    HMODULE module = nullptr;
    if (!GetModuleHandleExW(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT,
            reinterpret_cast<LPCWSTR>(&PluginDirectory), &module)) {
        throw std::runtime_error("Cannot locate F4Forge.dll.");
    }

    std::vector<wchar_t> filename(32768);
    const auto length = GetModuleFileNameW(module, filename.data(), static_cast<DWORD>(filename.size()));
    if (length == 0 || length >= filename.size()) {
        throw std::runtime_error("Cannot resolve the F4Forge.dll directory.");
    }
    return std::filesystem::path(filename.data(), filename.data() + length).parent_path();
}

}

F4SE_PLUGIN_LOAD(const F4SE::LoadInterface* loadInterface)
{
    try {
        F4SE::Init(loadInterface);
        f4forge::GetMethodRegistry();
        const auto* messaging = F4SE::GetMessagingInterface();
        if (messaging && !messaging->RegisterListener(OnF4SEMessage)) {
            throw std::runtime_error("Cannot listen for F4SE game data readiness.");
        }
        f4forge::LoadManagedPlugins(PluginDirectory());
        const auto* tasks = F4SE::GetTaskInterface();
        if (tasks && tasks->Version() >= F4SE::TaskInterface::kVersion) {
            tasks->AddTaskPermanent(PollPluginReloads);
        } else {
            REX::WARN("F4Forge plugin reload requires the F4SE permanent task interface.");
        }
        return true;
    } catch (const std::exception& exception) {
        REX::ERROR("F4Forge: {}", exception.what());
    } catch (...) {
        REX::ERROR("F4Forge: unknown startup failure");
    }
    return false;
}
