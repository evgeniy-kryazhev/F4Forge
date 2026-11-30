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
        local parts = project.target("F4Forge.CommonLibBindings"):values("f4forge.binding_parts")
        local args = {"run", "--project", projectfile, "-c", "Release", "--", libraries, output,
            "--parts", tostring(parts), "--include", headers, "--system", path.join(common, "lib/commonlib-shared/include"),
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
        table.join2(inputs, os.files(path.join(generator, "*.h")))
        table.join2(inputs, {archive, projectfile, path.join(generator, "xmake.lua")})
        table.sort(inputs)
        local complete = os.isfile(path.join(output, "Bindings.g.cs")) and
            os.isfile(path.join(output, "CommonLib.g.cs")) and
            os.isfile(path.join(output, "AutoEventSinks.h")) and
            os.isfile(path.join(output, "AutoRegistry.cpp")) and os.isfile(path.join(output, "API.md"))
        for part = 0, parts - 1 do
            complete = complete and os.isfile(path.join(output, "AutoRegistry" .. part .. ".cpp"))
        end
        depend.on_changed(function()
            os.vrunv("dotnet", args, {envs = target:dep("commonlibf4"):toolchain("msvc"):runenvs()})
        end, {files = inputs, values = args, changed = not complete, dependfile = path.join(output, "cppsharp.d")})
    end)
