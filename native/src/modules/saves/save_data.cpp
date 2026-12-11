#include "save_data_routes.h"
#include "components.h"
#include <F4SE/F4SE.h>
#include <REX/REX.h>
#include <atomic>

// Keeps plugin data in the F4SE co-save. The callbacks only read and write the native
// store: they never call the channel or managed code, so they stay safe while the
// framework is stopped, and they keep carrying the data so a save made then loses nothing.
namespace f4forge::saves {
namespace {

// "F4FG": F4Forge's unique ID in the F4SE co-save. Never change it, or existing data is lost.
constexpr std::uint32_t CoSaveId = 0x46344647;

SaveDataStore store;
std::atomic<bool> saveLoaded = false;
const F4SE::SerializationInterface* serialization = nullptr;
bool callbacksRegistered = false;

void OnSave(const F4SE::SerializationInterface* coSave) noexcept
{
    try {
        for (const auto& record : store.Records()) {
            const auto size = static_cast<std::uint32_t>(record.payload.size());
            if (!coSave->WriteRecord(record.type, record.version, record.payload.data(), size)) {
                REX::ERROR("Saved plugin data: a record could not be written to the co-save.");
            }
        }
    } catch (const std::exception& exception) {
        REX::ERROR("Saved plugin data: saving failed: {}", exception.what());
    }
}

void OnLoad(const F4SE::SerializationInterface* coSave) noexcept
{
    try {
        saveLoaded = true;
        std::uint32_t type = 0;
        std::uint32_t version = 0;
        std::uint32_t length = 0;
        while (coSave->GetNextRecordInfo(type, version, length)) {
            Bytes payload(length);
            if (coSave->ReadRecordData(payload.data(), length) != length) {
                REX::WARN("Saved plugin data: skipped a truncated record.");
                continue;
            }
            if (const auto error = store.Load(type, version, payload)) {
                REX::WARN("Saved plugin data: skipped a record: {}", *error);
            }
        }
    } catch (const std::exception& exception) {
        REX::ERROR("Saved plugin data: loading stopped: {}", exception.what());
    }
}

// F4SE reverts before loading a save and when a new game starts.
void OnRevert(const F4SE::SerializationInterface*) noexcept
{
    saveLoaded = false;
    store.Clear();
}

std::optional<std::uint32_t> Resolve(std::uint32_t formId)
{
    if (!saveLoaded || serialization == nullptr) {
        throw std::invalid_argument("No saved game is loaded.");
    }
    return serialization->ResolveFormID(formId);
}

void RegisterCallbacks()
{
    // F4SE has no way to remove these callbacks, so they are registered only once.
    if (callbacksRegistered) {
        return;
    }
    serialization = F4SE::GetSerializationInterface();
    if (serialization == nullptr) {
        throw std::runtime_error("The F4SE serialization interface is unavailable.");
    }
    serialization->SetUniqueID(CoSaveId);
    serialization->SetRevertCallback(OnRevert);
    serialization->SetSaveCallback(OnSave);
    serialization->SetLoadCallback(OnLoad);
    callbacksRegistered = true;
}

std::unique_ptr<SaveDataRoutes> routes;
const ComponentRegistration component({"saves.data",
    [](Channel& channel, const std::filesystem::path&) {
        RegisterCallbacks();
        routes = std::make_unique<SaveDataRoutes>(channel, store, Resolve);
    },
    [] {
        routes.reset();
    }});

}
}
