#include "channel.h"
#include <F4SE/F4SE.h>
#include <RE/N/NiPoint3.h>
#include <RE/IDs_VTABLE.h>
#include <Windows.h>
#include <algorithm>
#include <array>
#include <filesystem>
#include <fstream>
#include <iostream>
#include <iterator>
#include <memory>
#include <stdexcept>
#include <string>
#include <string_view>

void CheckMenuProbe(F4SE::MessagingInterface::EventCallback* onMessage, f4forge::InvokeFunction invoke,
    F4SE::ITaskDelegate& reloadTask, const std::filesystem::path& settingsPath);

namespace {

void WriteTestAddressLibrary(const std::filesystem::path& path)
{
    // The F4SE V0 database stores a 64-bit count followed by sorted (ID, RVA) pairs.
    std::array mappings{
        REL::IDDB::MAPPING{RE::VTABLE::Actor[0].id(), 0x1000},
        REL::IDDB::MAPPING{RE::VTABLE::Actor[1].id(), 0x2000},
        REL::IDDB::MAPPING{RE::VTABLE::Actor.back().id(), 0x3000},
        REL::IDDB::MAPPING{RE::VTABLE::Setting[0].id(), 0x4000}
    };
    std::ranges::sort(mappings, {}, &REL::IDDB::MAPPING::id);
    const std::uint64_t count = mappings.size();
    std::ofstream output;
    output.exceptions(std::ios::badbit | std::ios::failbit);
    output.open(path, std::ios::binary);
    output.write(reinterpret_cast<const char*>(&count), sizeof(count));
    output.write(reinterpret_cast<const char*>(mappings.data()), sizeof(mappings));
    output.close();
}

}

int main(int argc, char* argv[])
{
    try {
        const bool menu = argc == 2 && std::string_view(argv[1]) == "--menu";
        const bool packagedHost = menu || (argc == 2 && std::string_view(argv[1]) == "--package");
        if (argc > 1 && !packagedHost) {
            throw std::invalid_argument("Usage: F4Forge.Hosting.Tests [--package|--menu]");
        }
        const auto installation = menu ? L"Menu" : (packagedHost ? L"SingleFile-Ω" : L"Invoke-Ω");
        const auto data = std::filesystem::absolute(std::filesystem::path(L"build/hosting-test") / installation / L"Data");
        const auto plugins = data / L"F4SE/Plugins";
        const auto managedPlugins = data / L"F4Forge";
        const auto fixture = managedPlugins / L"Nested/Fixture";
        std::filesystem::create_directories(plugins);
        std::filesystem::create_directories(fixture);
        const auto testVersion = REL::GetFileVersion(REX::FModule::GetExecutingModule().GetFileName());
        if (!testVersion) {
            throw std::runtime_error("Missing ProductVersion resource for the Address Library test.");
        }
        const auto testDatabase = plugins / ("version-" + testVersion->string("-") + ".bin");
        if (!packagedHost) {
            WriteTestAddressLibrary(testDatabase);
        }

        constexpr auto overwrite = std::filesystem::copy_options::overwrite_existing;
        const auto plugin = plugins / L"F4Forge.dll";
        const auto source = packagedHost ? L"build/dist/F4Forge.dll" : L"build/tests/host/F4Forge.dll";
        std::filesystem::copy_file(source, plugin, overwrite);
        for (const auto& entry : std::filesystem::directory_iterator(plugins)) {
            if (entry.is_directory() && entry.path() == plugins / L"F4Forge") {
                continue; // The managed host keeps its log here across runs.
            }
            if (entry.path() != plugin && (packagedHost || entry.path() != testDatabase)) {
                throw std::runtime_error("Unexpected file in the F4SE test installation.");
            }
        }
        const std::filesystem::path binaries = L"tests/dotnet/Fixture/bin/Release/net10.0";
        const auto settingsPath = managedPlugins / "HelloWorld.settings/Examples.HelloWorld.HelloWorldSettings.json";
        if (menu) {
            std::filesystem::copy_file("tests/dotnet/ReloadFixture/bin/Release/net10.0/HelloWorld.dll", managedPlugins / "HelloWorld.dll", overwrite);
            std::filesystem::copy_file("tests/dotnet/MenuFixture/bin/Release/net10.0/MenuFixture.dll", managedPlugins / "MenuFixture.dll", overwrite);
            std::filesystem::remove(managedPlugins / "MenuFixture.settings/F4Forge.Tests.MenuFixture.MenuSettings.json");
            std::filesystem::remove(settingsPath);
        } else {
            for (const auto* name : {L"Fixture.dll", L"FixtureDependency.dll"}) {
                std::filesystem::copy_file(binaries / name, fixture / name, overwrite);
            }
        }

        const auto marker = fixture / L"initialized.txt";
        std::filesystem::remove(marker);
        const auto bridgeResult = managedPlugins / L"bridge-result.txt";
        const auto logPath = plugins / L"F4Forge/Net.log";
        const auto previousLogSize = std::filesystem::exists(logPath) ? std::filesystem::file_size(logPath) : 0;
        if (!packagedHost) {
            std::filesystem::copy_file(L"tests/dotnet/BridgeProbe/bin/Release/net10.0/BridgeProbe.dll",
                managedPlugins / L"BridgeProbe.dll", overwrite);
            std::filesystem::remove(bridgeResult);
        }
        const std::unique_ptr<std::remove_pointer_t<HMODULE>, decltype(&FreeLibrary)> library(
            LoadLibraryW(plugin.c_str()), &FreeLibrary);
        if (!library) {
            throw std::runtime_error("Cannot load the packaged F4Forge.dll.");
        }
        if (packagedHost && !GetProcAddress(library.get(), "F4SEPlugin_Version")) {
            throw std::runtime_error("Missing F4SEPlugin_Version export in the packaged host.");
        }
        using LoadPlugin = bool (*)(const F4SE::LoadInterface*);
        const auto load = reinterpret_cast<LoadPlugin>(GetProcAddress(library.get(), "F4SEPlugin_Load"));
        if (load == nullptr) {
            throw std::runtime_error("Missing F4SEPlugin_Load export.");
        }
        static F4SE::MessagingInterface::EventCallback* onMessage = nullptr;
        static F4SE::ITaskDelegate* reloadTask = nullptr;
        static F4SE::Impl::F4SETaskInterface tasks{};
        tasks.interfaceVersion = F4SE::TaskInterface::kVersion;
        tasks.AddTaskPermanent = [](void* task) {
            reloadTask = static_cast<F4SE::ITaskDelegate*>(task);
        };
        static F4SE::Impl::F4SEMessagingInterface messaging{};
        messaging.interfaceVersion = F4SE::MessagingInterface::kVersion;
        messaging.RegisterListener = [](std::uint32_t, const char* sender, void* callback) {
            if (std::string_view(sender) != "F4SE" || !callback) {
                return false;
            }
            onMessage = reinterpret_cast<F4SE::MessagingInterface::EventCallback*>(callback);
            return true;
        };
        F4SE::Impl::F4SEInterface host{};
        host.QueryInterface = [](std::uint32_t id) -> void* {
            if (id == F4SE::LoadInterface::kTask) {
                return &tasks;
            }
            return id == F4SE::LoadInterface::kMessaging ? &messaging : nullptr;
        };
        host.GetPluginHandle = []() -> std::uint32_t { return 1; };
        host.GetReleaseIndex = []() -> std::uint32_t { return 0; };
        host.GetSaveFolderName = []() { return ""; };
        if (!load(reinterpret_cast<const F4SE::LoadInterface*>(&host))) {
            throw std::runtime_error("F4SE plugin initialization failed.");
        }
        if (!onMessage) {
            throw std::runtime_error("The host did not subscribe to F4SE messages.");
        }
        if (menu) {
            const auto invoke = reinterpret_cast<f4forge::InvokeFunction>(GetProcAddress(library.get(), "InvokeFFI"));
            if (!invoke) {
                throw std::runtime_error("Packaged host has no InvokeFFI entry point");
            }
            if (!reloadTask) {
                throw std::runtime_error("The host did not schedule its plugin reload task.");
            }
            CheckMenuProbe(onMessage, invoke, *reloadTask, settingsPath);
            std::ifstream saved(settingsPath);
            const std::string values{std::istreambuf_iterator<char>(saved), {}};
            std::ifstream log(logPath, std::ios::binary);
            log.seekg(static_cast<std::streamoff>(previousLogSize));
            const std::string entries{std::istreambuf_iterator<char>(log), {}};
            if (!values.contains("Greeting after reload") || !values.contains("false") ||
                !entries.contains("Reloaded ") ||
                !entries.contains("[HelloWorld] Greeting = Edited greeting") || !entries.contains("[HelloWorld] LogKeyPresses = False")) {
                throw std::runtime_error("Menu edits did not persist and notify HelloWorld");
            }
            std::cout << "Generated plugin routes and synchronous callback edited HelloWorld settings\n";
            return 0;
        }
        F4SE::MessagingInterface::Message beforeDataReady{"F4SE", F4SE::MessagingInterface::kGameDataReady, 1, nullptr};
        onMessage(&beforeDataReady);
        std::ifstream initialized(marker);
        std::string line;
        if (!std::getline(initialized, line)) {
            throw std::runtime_error("The fixture did not initialize.");
        }
        const std::u8string reportedDirectory(line.begin(), line.end());
        if (std::filesystem::path(reportedDirectory) != fixture) {
            throw std::runtime_error("The fixture did not initialize with its plugin directory.");
        }
        if (std::getline(initialized, line)) {
            throw std::runtime_error("The fixture initialized more than once.");
        }

        std::ifstream log(logPath, std::ios::binary);
        log.seekg(static_cast<std::streamoff>(previousLogSize));
        const std::string newEntries{std::istreambuf_iterator<char>(log), {}};
        const auto startup = newEntries.find("[INFO] [F4Forge] Starting F4Forge core.");
        const auto expectedCount = packagedHost ? 1 : 2;
        const auto summary = newEntries.find("[INFO] [F4Forge] Core startup complete. Loaded plugins: " +
            std::to_string(expectedCount) + ".");
        if (startup == std::string::npos || summary == std::string::npos || startup >= summary) {
            throw std::runtime_error("Missing core startup message or incorrect plugin count in Net.log.");
        }

        if (packagedHost) {
            const auto invoke = reinterpret_cast<f4forge::InvokeFunction>(GetProcAddress(library.get(), "InvokeFFI"));
            if (invoke == nullptr) {
                throw std::runtime_error("Missing InvokeFFI export.");
            }
            f4forge::F4SEValue result{};
            invoke("Test_Add", nullptr, 0, &result);
            if (result.type != f4forge::ValueType::Error || result.error != f4forge::InvokeError::UnknownOperation) {
                throw std::runtime_error("The packaged DLL must not register Test_Add.");
            }
            constexpr RE::NiPoint3 point{3.0f, 4.0f, 0.0f};
            f4forge::F4SEValue self{f4forge::ValueType::Pointer, {.pointer = &point}};
            invoke("RE::NiPoint3::SqrLength() const", &self, 1, &result);
            if (result.type != f4forge::ValueType::Float || result.number != 25.0f) {
                throw std::runtime_error("Packaged host could not call the generated NiPoint3 binding.");
            }
            self.pointer = nullptr;
            invoke("RE::NiPoint3::SqrLength() const", &self, 1, &result);
            if (result.type != f4forge::ValueType::Error || result.error != f4forge::InvokeError::InvalidArguments) {
                throw std::runtime_error("Generated instance binding accepted a null receiver.");
            }
            std::cout << "Packaged host has no Test_Add binding\n";
        } else {
            if (newEntries.find("[INFO] [BridgeProbe] Привет из F4Forge") == std::string::npos) {
                throw std::runtime_error("Missing plugin event message in the managed host log.");
            }
            std::ifstream result(bridgeResult);
            if (!std::getline(result, line) || line != "5") {
                throw std::runtime_error("The C# bridge probe did not receive 5 from Test_Add(2, 3).");
            }
            std::cout << "Bridge.Invoke<int>(Test_Add, 2, 3) returned " << line << '\n';
            std::cout << "C# plugin passed the generated CommonLibF4 binding checks\n";
            std::cout << "C# plugin received the generated TESObjectLoadedEvent and unsubscribed\n";
        }
        std::cout << "Managed plugin initialization passed\n";
        return 0;
    } catch (const std::exception& exception) {
        std::cerr << exception.what() << '\n';
        return 1;
    }
}
