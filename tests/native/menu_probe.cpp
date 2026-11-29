#include "channel.h"
#include <F4SE/F4SE.h>
#define DMUI_HOST_EXPORTS
#include <DearModdingUI/CUIAPI.h>
#include <cstring>
#include <filesystem>
#include <fstream>
#include <stdexcept>
#include <string>
#include <string_view>

namespace {
bool present{};
bool secondFrame{};
bool afterReload{};
int controls{};
struct RegisteredPage {
    std::string id;
    DMUI_PageDrawCallback draw{};
    void* cookie{};
};
RegisteredPage helloWorld;
RegisteredPage fixture;
int registrationAttempts{};
int fixtureControls{};

DMUI_Result Client(const DMUI_ClientDescriptor* description, DMUI_ClientHandle* handle) noexcept
{
    if (std::string_view(description->id) != "f4forge" || !description->onHostReady || !description->onHostUnavailable) {
        return DMUI_RESULT_INVALID_DESCRIPTOR;
    }
    *handle = 12;
    return DMUI_RESULT_OK;
}

DMUI_Result Page(DMUI_ClientHandle client, const DMUI_PageDescriptor* description, DMUI_PageHandle* handle) noexcept
{
    ++registrationAttempts;
    if (client != 12 || description->kind != DMUI_PAGE_KIND_SETTINGS || !description->draw ||
        !description->userData || !description->displayName || !description->id || !*description->id) {
        return DMUI_RESULT_INVALID_DESCRIPTOR;
    }
    const std::string_view name = description->displayName;
    RegisteredPage* page;
    if (name == "HelloWorld") {
        page = &helloWorld;
        *handle = 24;
    } else if (name == "MenuFixture") {
        page = &fixture;
        *handle = 25;
    } else {
        return DMUI_RESULT_INVALID_DESCRIPTOR;
    }
    if (page->draw) {
        return DMUI_RESULT_INVALID_DESCRIPTOR;
    }
    *page = {description->id, description->draw, description->userData};
    return DMUI_RESULT_OK;
}

DMUI_Result TextEdit(DMUI_ClientHandle client, const char* name, char* buffer, uint32_t capacity,
    DMUI_UIInputTextFlags, uint32_t* edited) noexcept
{
    constexpr char updated[] = "Edited greeting";
    const char* expected = secondFrame ? updated : "Hello world";
    if (afterReload) {
        expected = "Greeting after reload";
    }
    if (client != 12 || !std::string_view(name).starts_with("Greeting##") || capacity < sizeof(updated) ||
        std::string_view(buffer) != expected) {
        return DMUI_RESULT_INVALID_ARGUMENT;
    }
    *edited = !secondFrame;
    if (*edited) {
        std::memcpy(buffer, updated, sizeof(updated));
    }
    ++controls;
    return DMUI_RESULT_OK;
}

DMUI_Result Toggle(DMUI_ClientHandle, const char* name, uint32_t* selected, uint32_t* edited) noexcept
{
    if (std::string_view(name).starts_with("EnableMarker##")) {
        if (*selected != static_cast<uint32_t>(fixtureControls != 0)) {
            return DMUI_RESULT_INVALID_ARGUMENT;
        }
        *selected = 1;
        *edited = fixtureControls == 0;
        ++fixtureControls;
        return DMUI_RESULT_OK;
    }
    if (!std::string_view(name).starts_with("LogKeyPresses##") || *selected != static_cast<uint32_t>(!secondFrame)) {
        return DMUI_RESULT_INVALID_ARGUMENT;
    }
    *selected = 0;
    *edited = !secondFrame;
    ++controls;
    return DMUI_RESULT_OK;
}
}

// This executable acts as a loaded plugin. Its filename deliberately differs from the SDK and export prefix.
DMUI_EXPORT const DMUI_HostAPI* DMUI_CALL DMUI_GetAPI(uint32_t version) noexcept
{
    static constexpr DMUI_UIAPI widgets{.checkbox = Toggle, .inputText = TextEdit};
    static constexpr DMUI_HostAPI api{.abiMajor = DMUI_ABI_MAJOR, .ui = &widgets, .registerClient = Client, .registerPage = Page};
    return present && version == DMUI_ABI_VERSION ? &api : nullptr;
}

void CheckMenuProbe(F4SE::MessagingInterface::EventCallback* onMessage, f4forge::InvokeFunction invoke,
    F4SE::ITaskDelegate& reloadTask, const std::filesystem::path& settingsPath)
{
    F4SE::MessagingInterface::Message loaded{"F4SE", F4SE::MessagingInterface::kPostPostLoad, 0, nullptr};
    onMessage(&loaded);
    f4forge::F4SEValue result{};
    invoke("DMUI.Host.IsAvailable", nullptr, 0, &result);
    if (result.type != f4forge::ValueType::Bool || result.boolean || registrationAttempts != 0) {
        throw std::runtime_error("Expected the optional integration to be unavailable");
    }
    present = true;
    onMessage(&loaded);
    onMessage(&loaded);
    if (registrationAttempts != 2 || !helloWorld.draw || !fixture.draw ||
        helloWorld.id == fixture.id || helloWorld.cookie == fixture.cookie) {
        throw std::runtime_error("Expected one distinct settings page per plugin");
    }
    if (helloWorld.draw(helloWorld.cookie) != DMUI_RESULT_OK || controls != 2 || fixtureControls != 0) {
        throw std::runtime_error("The generated draw callback did not apply both edits");
    }
    if (fixture.draw(fixture.cookie) != DMUI_RESULT_OK || fixtureControls != 1 || controls != 2) {
        throw std::runtime_error("The second page did not edit its own plugin exclusively");
    }
    secondFrame = true;
    if (fixture.draw(fixture.cookie) != DMUI_RESULT_OK || fixtureControls != 2 ||
        helloWorld.draw(helloWorld.cookie) != DMUI_RESULT_OK || controls != 4) {
        throw std::runtime_error("The generated widget calls did not observe the saved values");
    }
    // An unrelated page shares the native callback signature but must not be handled by this view.
    if (helloWorld.draw(nullptr) != DMUI_RESULT_CALLBACK_FAILED || controls != 4 || fixtureControls != 2) {
        throw std::runtime_error("Callback failure result or page identity was lost in transit");
    }

    // Only a newly started HelloWorld will restore this value. Draw via the original native page.
    {
        std::ofstream settings(settingsPath);
        settings.exceptions(std::ios::badbit | std::ios::failbit);
        settings << R"({"Greeting":"Greeting after reload","LogKeyPresses":false})";
    }
    // Changing the fixture's checkbox queued HelloWorld's restart through its PluginContext.
    reloadTask.Run();
    afterReload = true;
    if (helloWorld.draw(helloWorld.cookie) != DMUI_RESULT_OK || controls != 6 || registrationAttempts != 2) {
        throw std::runtime_error("The original DMUI page did not switch to the replacement HelloWorld.");
    }
}
