set_xmakever("3.1.0")
set_runtimes("MT")
includes("native/lib/commonlibf4")
set_project("F4Forge")
set_version("0.3.3")
set_languages("c++23")
set_arch("x64")
add_rules("mode.debug", "mode.releasedbg")
add_requires("nlohmann_json 3.12.0")
add_requires("minhook v1.3.4", {configs = {shared = false}})

rule("f4forge.native")
    on_load(function(target)
        target:add("includedirs", "native/src/core")
        target:add("packages", "nlohmann_json")
        target:add("cxxflags", "/W4", "/WX", "/permissive-", "/EHsc", "/utf-8")
    end)
rule_end()

option("dotnet_host_dir")
    set_showmenu(true)
    set_description("Optional path to the .NET 10 win-x64 native host pack")
option_end()

local dotnet_resource = "build/generated/dotnet/f4forge_net.rc"
local native_bindings_dir = "build/generated/native"
local native_binding_shards = 8 -- Keep in sync with BindingProgram.ShardCount.

rule("f4forge.sdk.dotnet")
    on_load(function(target)
        target:add("deps", "F4Forge.Net")
        target:add("files", path.join(os.projectdir(), dotnet_resource), {always_added = true})
        import("core.base.semver")
        local hostdir = get_config("dotnet_host_dir")
        if not hostdir then
            local dotnetroot = os.getenv("DOTNET_ROOT") or path.join(os.getenv("ProgramFiles"), "dotnet")
            local versions = os.dirs(path.join(dotnetroot, "packs/Microsoft.NETCore.App.Host.win-x64/10.*"))
            table.sort(versions, function(left, right)
                return semver.compare(path.filename(left), path.filename(right)) > 0
            end)
            assert(#versions > 0, "Install the .NET 10 x64 SDK or set --dotnet_host_dir")
            hostdir = path.join(versions[1], "runtimes/win-x64/native")
        end
        assert(os.isfile(path.join(hostdir, "nethost.h")), "Invalid .NET host directory")
        target:add("includedirs", hostdir)
        target:add("linkdirs", hostdir)
        target:add("links", "libnethost")
        target:add("syslinks", "advapi32")
    end)
rule_end()

target("F4Forge.Net")
    set_kind("phony")
    set_policy("build.fence", true)
    on_build(function()
        os.vrunv("dotnet", {"build", "sdk/dotnet/src/F4Forge.Net/F4Forge.Net.csproj", "-c", "Release"})
        os.mkdir("build/bin")
        os.cp("sdk/dotnet/src/F4Forge.Net/bin/Release/net10.0/F4Forge.Net.dll", "build/bin/")

        -- The resource compiler does not track the binary named in an RCDATA entry.
        local assembly = "build/bin/F4Forge.Net.dll"
        local script = string.format("// SHA-256: %s\nF4FORGE_NET_ASSEMBLY RCDATA \"%s\"\n",
            hash.sha256(assembly), assembly)
        if not os.isfile(dotnet_resource) or io.readfile(dotnet_resource) ~= script then
            os.mkdir(path.directory(dotnet_resource))
            io.writefile(dotnet_resource, script)
        end
    end)

target("F4Forge.NativeBindings")
    set_kind("phony")
    set_default(false)
    set_policy("build.fence", true)
    add_deps("F4Forge.Net")
    on_build(function()
        os.vrunv("dotnet", {"run", "--project", "sdk/dotnet/src/F4Forge.BindingGenerator/F4Forge.BindingGenerator.csproj",
            "-c", "Release", "--", os.projectdir(), "--emit"})
    end)

target("F4Forge.Net.Fixture")
    set_kind("phony")
    add_deps("F4Forge.Net")
    on_build(function()
        os.vrunv("dotnet", {"build", "tests/dotnet/Fixture/Fixture.csproj", "-c", "Release"})
    end)

target("F4Forge")
    set_kind("shared")
    set_targetdir("build/bin")
    add_rules("f4forge.native", "f4forge.sdk.dotnet")
    add_deps("F4Forge.NativeBindings")
    add_includedirs("native/src/modules")
    -- Explicit paths work even before the generator has run on a clean checkout.
    for index = 0, native_binding_shards - 1 do
        add_files(path.join(native_bindings_dir, string.format("bindings_%02d.cpp", index)), {always_added = true})
    end
    add_packages("minhook")
    add_rules("commonlibf4.plugin", {
        name = "F4Forge",
        author = "F4Forge contributors",
        description = "Modular SDK host"
    })
    add_files("native/src/*.cpp", "native/src/core/**.cpp", "native/src/loaders/**.cpp")
    add_files("native/src/modules/**.rc")
    for _, source in ipairs(os.files("native/src/modules/**.cpp")) do
        add_files(source)
    end
    set_pcxxheader("native/lib/commonlibf4/include/F4SE/Impl/PCH.h")

target("F4Forge.Channel.Tests")
    set_kind("binary")
    set_targetdir("build/tests")
    add_rules("f4forge.native")
    add_files("native/src/core/**.cpp", "native/src/tests/channel_tests.cpp")

target("F4Forge.Regression.Tests")
    set_kind("binary")
    set_targetdir("build/tests")
    add_rules("f4forge.native")
    add_files("native/src/core/**.cpp", "native/src/modules/game_events/runtime.cpp", "native/src/tests/regression_tests.cpp")

target("F4Forge.TestTransport")
    set_kind("shared")
    set_targetdir("build/tests")
    add_rules("f4forge.native")
    add_files("native/src/core/**.cpp", "native/src/tests/test_transport.cpp")
    add_files("native/src/modules/interception/registry.cpp")

target("F4Forge.Events.Tests")
    set_kind("binary")
    set_targetdir("build/tests")
    add_rules("f4forge.native")
    add_files("native/src/core/**.cpp", "native/src/tests/event_tests.cpp")

target("F4Forge.Components.Tests")
    set_kind("binary")
    set_targetdir("build/tests")
    add_rules("f4forge.native")
    add_files("native/src/core/**.cpp", "native/src/tests/component_tests.cpp")

target("F4Forge.Hosting.Tests")
    set_kind("binary")
    set_targetdir("build/tests")
    set_rundir(".")
    add_rules("f4forge.native", "f4forge.sdk.dotnet")
    add_deps("F4Forge.Net", "F4Forge.Net.Fixture")
    add_files("native/src/core/**.cpp", "native/src/loaders/**.cpp", "native/src/tests/hosting_tests.cpp")
