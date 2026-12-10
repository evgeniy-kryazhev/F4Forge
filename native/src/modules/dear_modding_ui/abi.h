#pragma once

#include <cstddef>
#include <cstdint>

namespace f4forge::dear_modding_ui::abi
{
using Result = std::uint32_t;
using ClientHandle = std::uint64_t;
using PageHandle = std::uint64_t;

inline constexpr Result Success = 0;
inline constexpr Result RegistrationClosed = 8;
inline constexpr Result CallbackFailed = 18;
inline constexpr std::uint32_t HostUnavailable = 4;
inline constexpr std::uint32_t SettingsPage = 1;
inline constexpr std::uint32_t Int32 = 105;
inline constexpr std::uint32_t Single = 109;
inline constexpr std::uint32_t ClampSliderInput = 48;

struct HostReadyInfo;
using ReadyCallback = void (__cdecl*)(const HostReadyInfo*, void*);
using UnavailableCallback = void (__cdecl*)(std::uint32_t, void*);
using DrawCallback = Result (__cdecl*)(void*);

struct ClientDescriptor
{
    const char* id;
    const char* label;
    std::uint32_t version;
    ReadyCallback ready;
    UnavailableCallback unavailable;
    void* userData;
    std::uint32_t capabilities;
    const char* icon;
    std::uint32_t origin;
    const char* bridgeLabel;
};

struct CategoryDescriptor
{
    const char* id;
    const char* label;
    std::int32_t order;
    std::uint32_t reserved;
    const char* icon;
};

struct PageDescriptor
{
    const char* id;
    const char* label;
    const char* category;
    const char* summary;
    std::int32_t order;
    std::uint32_t kind;
    DrawCallback draw;
    void* userData;
    const char* icon;
};

struct HostState
{
    std::uint32_t state;
    std::uint32_t unavailableReason;
    std::uint32_t registrationOpen;
    std::uint32_t clientCount;
    std::uint32_t pageCount;
    std::uint32_t demandedOverlayCount;
};

struct Size
{
    float width;
    float height;
};

struct Api
{
    Result (__cdecl* registerClient)(const ClientDescriptor*, ClientHandle*) noexcept;
    Result (__cdecl* registerCategory)(ClientHandle, const CategoryDescriptor*) noexcept;
    Result (__cdecl* registerPage)(ClientHandle, const PageDescriptor*, PageHandle*) noexcept;
    Result (__cdecl* queryState)(HostState*) noexcept;
    Result (__cdecl* beginCombo)(ClientHandle, const char*, const char*, std::uint32_t, std::uint32_t*) noexcept;
    Result (__cdecl* endCombo)(ClientHandle) noexcept;
    Result (__cdecl* checkbox)(ClientHandle, const char*, std::uint32_t*, std::uint32_t*) noexcept;
    Result (__cdecl* popId)(ClientHandle) noexcept;
    Result (__cdecl* pushId)(ClientHandle, const char*) noexcept;
    Result (__cdecl* selectable)(ClientHandle, const char*, std::uint32_t, std::uint32_t, Size, std::uint32_t*) noexcept;
    Result (__cdecl* slider)(ClientHandle, const char*, std::uint32_t, void*, std::uint32_t, const void*,
                            std::uint32_t, const void*, std::uint32_t, const char*, std::uint32_t, std::uint32_t*) noexcept;
    Result (__cdecl* text)(ClientHandle, const char*, std::size_t) noexcept;
};

enum class Connection
{
    Pending,
    Missing,
    Incompatible,
    Connected
};

Connection Connect(Api& api) noexcept;
}
