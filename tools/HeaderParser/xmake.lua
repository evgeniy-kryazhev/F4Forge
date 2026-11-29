option("llvm_dir")
    set_showmenu(true)
    set_description("LLVM x64 SDK containing clang-c/Index.h and libclang")
option_end()

target("F4Forge.HeaderParser")
    set_kind("binary")
    set_default(false)
    add_files("main.cpp", "binding_types.cpp", "record_construction.cpp", "event_catalog.cpp", "data_catalog.cpp", "plugin_headers.cpp")
    on_load(function(target)
        local root = get_config("llvm_dir") or os.getenv("LLVM_ROOT")
        if not root then
            root = path.join(os.projectdir(), "build/toolchains/llvm")
            if not os.isdir(root) then
                root = path.join(os.getenv("ProgramFiles"), "LLVM")
            end
        end
        root = path.absolute(root)
        assert(os.isfile(path.join(root, "include/clang-c/Index.h")), "Install LLVM x64 or set xmake f --llvm_dir=<LLVM SDK>")
        target:add("sysincludedirs", path.join(root, "include"))
        target:add("linkdirs", path.join(root, "lib"))
        target:add("links", "libclang")
        target:data_set("llvm.root", root)
    end)

target("F4Forge.Bindings")
    set_kind("phony")
    set_default(false)
    set_policy("build.fence", true)
    add_deps("F4Forge.HeaderParser", "commonlibf4")
    on_build(function(target)
        import("core.project.depend")
        import("core.project.project")
        local parser = target:dep("F4Forge.HeaderParser")
        local llvm = parser:data("llvm.root")
        local common = path.join(os.projectdir(), "native/lib/commonlibf4")
        local headers = path.join(common, "include")
        local output = path.join(os.projectdir(), "build/generated/bindings")
        local library = target:dep("commonlibf4"):targetfile()
        local args = {path.join(headers, "RE/Fallout.h"), headers, output, library,
            "-x", "c++", "-std=c++23", "--target=x86_64-pc-windows-msvc", "-fms-extensions",
            "-D_ALLOW_COMPILER_AND_STL_VERSION_MISMATCH", "-DNOMINMAX", "-D_MT", "-Wno-everything",
            is_mode("debug") and "-D_DEBUG" or "-DNDEBUG",
            "-I" .. headers, "-I" .. path.join(common, "lib/commonlib-shared/include")}
        local shared = project.target("commonlib-shared")
        for _, key in ipairs({"sysincludedirs", "includedirs", "defines"}) do
            local groups = shared:get_from(key, "*")
            for _, group in ipairs(groups or {}) do
                for _, value in ipairs(table.wrap(group)) do
                    table.insert(args, (key == "defines" and "-D" or "-I") .. value)
                end
            end
        end
        local files = os.files(path.join(headers, "**.h"))
        local resources = os.dirs(path.join(llvm, "lib/clang/*"))
        assert(#resources > 0, "LLVM resource headers are required")
        table.insert(args, "-resource-dir=" .. resources[1])
        table.insert(args, "-I" .. path.join(os.projectdir(), "native/src/bridge"))
        for _, directory in ipairs(os.dirs(path.join(os.projectdir(), "native/lib/*"))) do
            if path.filename(directory) ~= "commonlibf4" then
                local root = path.join(directory, "include")
                if not os.isdir(root) then
                    root = directory
                end
                table.insert(args, "-I" .. root)
                table.join2(files, os.files(path.join(root, "**.h")))
            end
        end
        table.insert(files, path.join(os.projectdir(), "native/src/bridge/plugin_api.h"))
        table.join2(files, os.files(path.join(common, "lib/commonlib-shared/include/**.h")))
        table.insert(files, parser:targetfile())
        table.insert(files, library)
        table.insert(files, path.join(llvm, "bin/libclang.dll"))
        table.sort(files)
        local complete = os.isfile(path.join(output, "AutoRegistry.cpp")) and os.isfile(path.join(output, "AutoData.cpp")) and os.isfile(path.join(output, "Bindings.g.cs"))
            and os.isfile(path.join(output, "AutoEventSinks.h")) and os.isfile(path.join(output, "API.md")) and os.isfile(path.join(output, "CommonLibHeaders.h"))
            and os.isfile(path.join(output, "plugins/NativeAPI.h"))
        depend.on_changed(function()
            local env = parser:toolchain("msvc"):runenvs()
            os.vrunv(parser:targetfile(), args, {envs = env, addenvs = {PATH = path.join(llvm, "bin")}})
        end, {files = files, values = args, changed = not complete, dependfile = path.join(output, "generation.d")})
    end)
