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
local binding_parts = 16
includes("sdk/F4Forge.Generator")
includes("sdk/F4Forge.Common")

local function add_plugin_headers()
    for _, library in ipairs(os.dirs("native/lib/*")) do
        if path.filename(library) ~= "commonlibf4" then
            local headers = path.join(library, "include")
            add_includedirs(os.isdir(headers) and headers or library, {public = true})
        end
    end
end

target("F4Forge.CommonLibBindings")
    set_values("f4forge.binding_parts", binding_parts)
    set_kind("static")
    set_default(false)
    add_deps("F4Forge.Bindings", "commonlibf4")
    add_packages("libffi", {public = true})
    add_defines("FFI_STATIC_BUILD")
    add_includedirs("native/src/bridge", "native/lib")
    add_plugin_headers()
    add_cxxflags("/bigobj")
    add_files("build/generated/bindings/AutoRegistry.cpp", {always_added = true})
    for part = 0, binding_parts - 1 do
        add_files("build/generated/bindings/AutoRegistry" .. part .. ".cpp", {always_added = true})
    end

local function configure_host()
    set_kind("shared")
    add_rules("f4forge.sdk.dotnet")
    add_deps("F4Forge.CommonLibBindings")
    add_files("native/src/**.cpp")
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
    add_deps("commonlibf4")
    add_includedirs("native/src/bridge", "native/lib")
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
