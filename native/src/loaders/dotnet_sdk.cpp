#include "components.h"

#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <Windows.h>
#define NETHOST_USE_AS_STATIC
#include <nethost.h>
#include <hostfxr.h>
#include <coreclr_delegates.h>
#include <fstream>
#include <memory>
#include <stdexcept>
#include <string>
#include <utility>
#include <vector>

namespace {

struct BootstrapArguments {
    f4forge::ChannelBinding channel;
    const wchar_t* directory;
};

using StartManaged = int (*)(const BootstrapArguments*) noexcept;
using StopManaged = int (*)() noexcept;
StopManaged stopManaged = nullptr;

struct LibraryDeleter {
    void operator()(HMODULE module) const noexcept
    {
        FreeLibrary(module);
    }
};
using Library = std::unique_ptr<std::remove_pointer_t<HMODULE>, LibraryDeleter>;

struct ManagedEntrypoints {
    StartManaged start;
    StopManaged stop;
};

class RuntimeConfiguration final {
public:
    RuntimeConfiguration()
    {
        wchar_t directory[MAX_PATH + 1]{};
        wchar_t filename[MAX_PATH + 1]{};
        const auto length = GetTempPathW(MAX_PATH + 1, directory);
        if (length == 0 || length > MAX_PATH || GetTempFileNameW(directory, L"F4F", 0, filename) == 0) {
            throw std::runtime_error("Cannot create the temporary .NET runtime configuration.");
        }
        path_ = filename;
    }

    void Write()
    {
        std::ofstream output(path_, std::ios::binary | std::ios::trunc);
        output << R"({"runtimeOptions":{"tfm":"net10.0","framework":{"name":"Microsoft.NETCore.App","version":"10.0.0"}}})";
        output.close();
        if (!output) {
            throw std::runtime_error("Cannot write the .NET runtime configuration.");
        }
        // hostfxr replaces the supplied extension with .json before reading it.
        auto configurationPath = path_;
        configurationPath.replace_extension(L".json");
        std::filesystem::rename(path_, configurationPath);
        path_ = std::move(configurationPath);
    }

    ~RuntimeConfiguration()
    {
        std::error_code error;
        std::filesystem::remove(path_, error);
    }

    const wchar_t* Path() const noexcept
    {
        return path_.c_str();
    }

private:
    std::filesystem::path path_;
};

template<class Function>
Function Export(HMODULE library, const char* name)
{
    const auto address = GetProcAddress(library, name);
    if (address == nullptr) {
        throw std::runtime_error(std::string("Missing hostfxr export: ") + name);
    }
    return reinterpret_cast<Function>(address);
}

void LoadEmbeddedAssembly(load_assembly_bytes_fn loadAssembly)
{
    HMODULE module = nullptr;
    if (!GetModuleHandleExW(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT,
            reinterpret_cast<LPCWSTR>(&LoadEmbeddedAssembly), &module)) {
        throw std::runtime_error("Cannot locate the module containing the embedded .NET SDK.");
    }
    const auto resource = FindResourceW(module, L"F4FORGE_NET_ASSEMBLY", reinterpret_cast<LPCWSTR>(RT_RCDATA));
    if (resource == nullptr) {
        throw std::runtime_error("The embedded F4Forge.Net assembly is missing.");
    }
    const auto size = SizeofResource(module, resource);
    const auto data = LoadResource(module, resource);
    if (size == 0 || data == nullptr) {
        throw std::runtime_error("Cannot read the embedded F4Forge.Net assembly.");
    }
    const auto* bytes = LockResource(data);
    if (bytes == nullptr) {
        throw std::runtime_error("Cannot access the embedded F4Forge.Net assembly bytes.");
    }
    const auto result = loadAssembly(bytes, size, nullptr, 0, nullptr, nullptr);
    if (result != 0) {
        throw std::runtime_error("Cannot load the embedded F4Forge.Net assembly: " + std::to_string(result));
    }
}

ManagedEntrypoints LoadManagedEntrypoints()
{
    std::vector<wchar_t> hostPath(32768);
    auto hostPathSize = hostPath.size();
    if (get_hostfxr_path(hostPath.data(), &hostPathSize, nullptr) != 0) {
        throw std::runtime_error("Install the .NET 10 x64 runtime to load F4Forge.Net.");
    }
    Library hostLibrary(LoadLibraryW(hostPath.data()));
    if (!hostLibrary) {
        throw std::runtime_error("Cannot load hostfxr.");
    }
    const auto initialize = Export<hostfxr_initialize_for_runtime_config_fn>(hostLibrary.get(), "hostfxr_initialize_for_runtime_config");
    const auto getDelegate = Export<hostfxr_get_runtime_delegate_fn>(hostLibrary.get(), "hostfxr_get_runtime_delegate");
    const auto close = Export<hostfxr_close_fn>(hostLibrary.get(), "hostfxr_close");
    RuntimeConfiguration configuration;
    configuration.Write();
    hostfxr_handle rawContext = nullptr;
    const auto initializeResult = initialize(configuration.Path(), nullptr, &rawContext);
    const std::unique_ptr<void, hostfxr_close_fn> context(rawContext, close);
    if (initializeResult < 0 || !context) {
        throw std::runtime_error("Cannot initialize the .NET 10 runtime.");
    }
    void* loadAddress = nullptr;
    void* lookupAddress = nullptr;
    if (getDelegate(context.get(), hdt_load_assembly_bytes, &loadAddress) < 0 || loadAddress == nullptr
        || getDelegate(context.get(), hdt_get_function_pointer, &lookupAddress) < 0 || lookupAddress == nullptr) {
        throw std::runtime_error("Cannot acquire the .NET assembly loading and bootstrap delegates.");
    }
    LoadEmbeddedAssembly(reinterpret_cast<load_assembly_bytes_fn>(loadAddress));
    const auto lookup = reinterpret_cast<get_function_pointer_fn>(lookupAddress);
    const auto typeName = L"F4Forge.Net.Hosting.Bootstrap, F4Forge.Net";
    void* startAddress = nullptr;
    void* stopAddress = nullptr;
    if (lookup(typeName, L"Start", UNMANAGEDCALLERSONLY_METHOD, nullptr, nullptr, &startAddress) != 0 || startAddress == nullptr
        || lookup(typeName, L"Stop", UNMANAGEDCALLERSONLY_METHOD, nullptr, nullptr, &stopAddress) != 0 || stopAddress == nullptr) {
        throw std::runtime_error("Cannot find F4Forge.Net bootstrap methods.");
    }
    return {reinterpret_cast<StartManaged>(startAddress), reinterpret_cast<StopManaged>(stopAddress)};
}

void Start(f4forge::Channel& channel, const std::filesystem::path& directory)
{
    // The default load context retains the SDK across stops of the plugin loader.
    static const auto managed = LoadManagedEntrypoints();
    stopManaged = managed.stop;
    const BootstrapArguments arguments{channel.Binding(), directory.c_str()};
    if (managed.start(&arguments) != 0) {
        throw std::runtime_error("F4Forge.Net startup failed; see F4Forge/Net.log.");
    }
}

void Stop()
{
    if (stopManaged != nullptr) {
        const auto stop = std::exchange(stopManaged, nullptr);
        if (stop() != 0) {
            throw std::runtime_error("F4Forge.Net shutdown failed.");
        }
    }
}

const f4forge::ComponentRegistration registration({"sdk.dotnet", &Start, &Stop, f4forge::ComponentPhase::Sdk});

}
