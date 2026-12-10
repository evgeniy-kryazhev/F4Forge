#include "abi.h"
#include <Windows.h>
#include <cstring>

namespace f4forge::dear_modding_ui::abi
{
namespace
{
// Windows x64 C ABI of Dear Modding UI 0.2.5. Read only the slots needed by the adapter.
// Reference: DearModdingUI-API at acabd633c9d3b9c774247c635b6fe2a22f9807ea.
constexpr std::uint32_t AbiMajor = 2;
constexpr std::uint32_t AbiVersion = AbiMajor | (2u << 16);
constexpr std::size_t PointerSize = 8;
static_assert(sizeof(void*) == PointerSize);
static_assert(sizeof(ClientDescriptor) == 80 && offsetof(ClientDescriptor, icon) == 56);
static_assert(sizeof(CategoryDescriptor) == 32 && offsetof(CategoryDescriptor, icon) == 24);
static_assert(sizeof(PageDescriptor) == 64 && offsetof(PageDescriptor, draw) == 40);
static_assert(sizeof(HostState) == 24 && sizeof(Size) == 8);

template <class T>
T Read(const void* table, std::size_t offset) noexcept
{
    T value{};
    std::memcpy(&value, static_cast<const std::byte*>(table) + offset, sizeof(value));
    return value;
}

template <class T>
T Slot(const void* table, std::size_t index) noexcept
{
    return Read<T>(table, index * PointerSize);
}
}

Connection Connect(Api& api) noexcept
{
    const auto module = GetModuleHandleW(L"DearModdingUI.dll");
    if (module == nullptr)
    {
        return Connection::Missing;
    }

    using RequestApi = const void* (__cdecl*)(std::uint32_t) noexcept;
    const auto symbol = GetProcAddress(module, "DMUI_GetAPI");
    const auto request = Read<RequestApi>(&symbol, 0);
    const auto* host = request == nullptr ? nullptr : request(AbiVersion);
    if (host == nullptr || Read<std::uint32_t>(host, 0) != AbiMajor)
    {
        return Connection::Incompatible;
    }
    const auto* ui = Slot<const void*>(host, 1);
    if (ui == nullptr)
    {
        return Connection::Incompatible;
    }

    Api table{
        .registerClient = Slot<decltype(Api::registerClient)>(host, 2),
        .registerCategory = Slot<decltype(Api::registerCategory)>(host, 49),
        .registerPage = Slot<decltype(Api::registerPage)>(host, 3),
        .queryState = Slot<decltype(Api::queryState)>(host, 4),
        .beginCombo = Slot<decltype(Api::beginCombo)>(ui, 1),
        .endCombo = Slot<decltype(Api::endCombo)>(ui, 2),
        .checkbox = Slot<decltype(Api::checkbox)>(ui, 11),
        .popId = Slot<decltype(Api::popId)>(ui, 29),
        .pushId = Slot<decltype(Api::pushId)>(ui, 33),
        .selectable = Slot<decltype(Api::selectable)>(ui, 40),
        .slider = Slot<decltype(Api::slider)>(ui, 48),
        .text = Slot<decltype(Api::text)>(ui, 56)
    };
    if (!table.registerClient || !table.registerCategory || !table.registerPage || !table.queryState ||
        !table.beginCombo || !table.endCombo || !table.checkbox || !table.popId ||
        !table.pushId || !table.selectable || !table.slider || !table.text)
    {
        return Connection::Incompatible;
    }
    api = table;
    return Connection::Connected;
}
}
