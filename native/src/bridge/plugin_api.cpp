#include "plugin_api.h"
#include <Windows.h>
#include <TlHelp32.h>

namespace f4forge::plugins {
// F4SE owns the modules. Resolve a uniquely named export without loading another DLL.
Export LoadedExport(const char* name) noexcept
{
    const auto modules = CreateToolhelp32Snapshot(TH32CS_SNAPMODULE, GetCurrentProcessId());
    if (modules == INVALID_HANDLE_VALUE) {
        return nullptr;
    }
    FARPROC result{};
    MODULEENTRY32W entry{};
    entry.dwSize = sizeof(entry);
    if (Module32FirstW(modules, &entry)) {
        do {
            if (const auto proc = GetProcAddress(entry.hModule, name)) {
                if (result && result != proc) {
                    result = nullptr;
                    break;
                }
                result = proc;
            }
        } while (Module32NextW(modules, &entry));
    }
    CloseHandle(modules);
    return std::bit_cast<Export>(result);
}


}
