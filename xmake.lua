set_xmakever("3.1.0")
set_runtimes("MT")
includes("native/lib/commonlibf4")
set_project("F4Forge")
set_version("0.4.2")
set_languages("c++23")
set_arch("x64")
add_rules("mode.debug", "mode.releasedbg", "mode.release")
add_cxxflags("/W4", "/WX", "/permissive-", "/EHsc", "/utf-8")

add_requires("libffi 3.4.8")
includes("sdk/F4Forge.Common")

local function add_plugin_headers()
    for _, library in ipairs(os.dirs("native/lib/*")) do
        if path.filename(library) ~= "commonlibf4" then
            local headers = path.join(library, "include")
            add_includedirs(os.isdir(headers) and headers or library, {public = true})
        end
    end
end

target("F4Forge.Bindings")
    set_kind("phony")
    set_default(false)
    set_policy("build.fence", true)
    add_deps("commonlibf4")
    on_build(function(target)
        import("core.project.depend")
        import("core.project.project")
        local libraries = path.join(os.projectdir(), "native/lib")
        local common = path.join(libraries, "commonlibf4")
        local headers = path.join(common, "include")
        local output = path.join(os.projectdir(), "build/generated/bindings")
        local archive = path.absolute(target:dep("commonlibf4"):targetfile())
        local generator = path.join(os.projectdir(), "sdk/F4Forge.Generator")
        local projectfile = path.join(generator, "F4Forge.Generator.csproj")
        local args = {"run", "--project", projectfile, "-c", "Release", "--", libraries, output,
            "--include", headers, "--system", path.join(common, "lib/commonlib-shared/include"),
            "--archive", archive, "--define", "NOMINMAX", "--define", "_MT",
            "--define", is_mode("debug") and "_DEBUG" or "NDEBUG"}
        local shared = project.target("commonlib-shared")
        for _, key in ipairs({"sysincludedirs", "includedirs", "defines"}) do
            for _, group in ipairs(shared:get_from(key, "*") or {}) do
                for _, value in ipairs(table.wrap(group)) do
                    if key == "defines" then
                        table.join2(args, {"--define", value})
                    else
                        table.join2(args, {"--system", path.absolute(value)})
                    end
                end
            end
        end

        table.join2(args, {"--header", "commonlibf4/include/RE/Fallout.h",
            "--header", "commonlibf4/include/F4SE/F4SE.h",
            "--header", "commonlibf4/include/Scaleform/Scaleform.h"})
        local inputs = os.files(path.join(headers, "**.h"))
        table.join2(inputs, os.files(path.join(common, "lib/commonlib-shared/include/**.h")))
        for _, library in ipairs(os.dirs(path.join(libraries, "*"))) do
            if path.filename(library) ~= "commonlibf4" then
                local root = path.join(library, "include")
                if not os.isdir(root) then
                    root = library
                end
                table.join2(args, {"--include", root})
                -- The bridge consumes the published C ABI. DearModdingUI also ships
                -- host-only ImGui headers and inclusion fragments under include/.
                local abi_header = path.join(root, "DearModdingUI/CUIAPI.h")
                if os.isfile(abi_header) then
                    table.join2(args, {"--header", path.relative(abi_header, libraries)})
                end
                for _, extension in ipairs({"h", "hh", "hpp", "hxx"}) do
                    local public = os.files(path.join(root, "**." .. extension))
                    table.sort(public)
                    for _, header in ipairs(public) do
                        if not os.isfile(abi_header) then
                            table.join2(args, {"--header", path.relative(header, libraries)})
                        end
                        table.insert(inputs, header)
                    end
                end
            end
        end
        table.join2(inputs, os.files(path.join(generator, "*.cs")))
        for _, folder in ipairs({"Parsing", "Bindings"}) do
            table.join2(inputs, os.files(path.join(generator, folder, "**.cs")))
        end
        table.join2(inputs, os.files(path.join(generator, "Parsing/**.h")))
        table.join2(inputs, {archive, projectfile, path.join(os.projectdir(), "xmake.lua")})
        table.sort(inputs)
        local complete = os.isfile(path.join(output, "Bindings.g.cs")) and
            os.isfile(path.join(output, "CommonLib.g.cs")) and
            os.isfile(path.join(output, "AutoEventSinks.h")) and
            os.isfile(path.join(output, "AutoRegistry.cpp")) and os.isfile(path.join(output, "API.md"))
        depend.on_changed(function()
            os.vrunv("dotnet", args, {envs = target:dep("commonlibf4"):toolchain("msvc"):runenvs()})
        end, {files = inputs, values = args, changed = not complete, dependfile = path.join(output, "cppsharp.d")})
    end)

local function configure_host()
    set_kind("shared")
    add_rules("f4forge.sdk.dotnet")
    add_deps("F4Forge.Bindings", "commonlibf4")
    add_packages("libffi", {public = true})
    add_defines("FFI_STATIC_BUILD")
    add_includedirs("native/src/bridge", "native/lib")
    add_plugin_headers()
    add_cxxflags("/bigobj")
    add_files("native/src/**.cpp")
    add_files("build/generated/bindings/AutoRegistry.cpp", {always_added = true})
    set_pcxxheader("native/lib/commonlibf4/include/F4SE/Impl/PCH.h")
end

target("F4Forge")
    configure_host()
    set_targetdir("build/native")
    add_rules("commonlibf4.plugin", {
        name = "F4Forge",
        author = "F4Forge contributors",
        description = "Managed plugin loader"
    })
    on_config(function(target)
        -- Include the F4SE version export even before CommonLib generates its source on a clean build.
        target:add("files", path.join(target:autogendir(), "commonlibf4-plugin.cpp"), {always_added = true})
        -- CommonLib normally installs the PDB alongside the plugin.
        target:set("installfiles", target:targetfile(), {prefixdir = "F4SE/Plugins"})
    end)
    after_build(function(target)
        os.mkdir("build/dist")
        os.cp(target:targetfile(), "build/dist/F4Forge.dll")
    end)

target("F4Forge.TestHost")
    configure_host()
    set_default(false)
    set_basename("F4Forge")
    set_targetdir("build/tests/host")
    remove_files("native/src/bridge/bindings.cpp")
    add_includedirs("build/generated/bindings")
    add_files("tests/native/bridge_bindings.cpp")

target("F4Forge.Hosting.Tests")
    set_kind("binary")
    set_targetdir("build/tests")
    set_rundir(".")
    add_deps("F4Forge", {inherit = false})
    add_deps("F4Forge.TestHost", {inherit = false})
    add_deps("commonlibf4")
    add_deps("F4Forge.Fixture")
    add_includedirs("native/src/bridge", "native/lib")
    add_plugin_headers()
    add_files("tests/native/hosting_tests.cpp", "tests/native/menu_probe.cpp", "tests/native/hosting_tests.rc")
    set_pcxxheader("native/lib/commonlibf4/include/F4SE/Impl/PCH.h")
    on_run(function(target)
        os.execv(target:targetfile(), {"--package"})
        os.execv(target:targetfile(), {"--menu"})
        os.execv(target:targetfile())
    end)
