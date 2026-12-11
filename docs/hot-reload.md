# Hot reload for managed plugins

Managed plugin hot reload is off by default. In Dear Modding UI, open
**F4Forge → Development → Hot Reload** and enable **Managed plugin hot reload**.
Restart Fallout 4 for the change to take effect.

Without Dear Modding UI, set `PluginHotReload = true` under `[Development]`
in `Data/F4SE/Plugins/F4Forge/Framework.cfg` before launching the game.
This setting is independent of automatic reload for plugin CFG files.

For a one-session override, force hot reload on before launching Fallout 4 through F4SE:

```powershell
$env:F4FORGE_HOT_RELOAD = "1"
.\f4se_loader.exe
```

Launch the game from the same environment (or set the variable for your mod manager).
`F4FORGE_HOT_RELOAD=1` takes precedence over the saved setting.

## Development workflow

1. Deploy each plugin and its private dependencies in a dedicated directory under
   `Data/F4ForgeNet/`, using a stable entry DLL filename.
2. Build or publish the updated assemblies into that directory. Include any
   runtime-specific dependencies and resolver metadata.
3. The watcher detects content changes, waits for a quiet deployment, verifies
   a shadow copy and validates the replacement entry type before stopping the
   current plugin.
4. The loader cancels and drains its scoped operations, detaches registrations,
   calls `DisposeAsync`, requests collectible assembly unload, verifies that
   the old load context is collected, and starts the new plugin instance.

The process does not apply method patches to an existing instance. State in the
old plugin is lost; persist any state you want to restore in plugin-owned files.
Existing game changes and already-dispatched Papyrus operations are not rolled
back. Reloaded plugins start on the reload worker thread; use
`GameThread.RunAsync` for operations that require the game thread.

## Shadow copies

In development mode each candidate generation receives a private directory under
`%TEMP%/F4Forge/Shadow/`. The loader copies DLLs, PDBs, dependency manifests and
runtime configuration metadata from the deployment directory and its descendants.
It retains the relative layout and verifies the hashes of the source and copied
files. The entry assembly and deployed private dependencies are resolved from that copy, not
mapped from the original DLLs. The SDK and framework assemblies remain shared. Source
files are opened briefly with read, write and delete sharing for fingerprinting and copying;
no persistent file handle is kept. Publishing via atomic rename is recommended for builds
that require exclusive access to their output files. Adjacent native dependencies can also be loaded
from the shadow directory. The loader owns the native handles it resolves from
there and releases them after plugin cleanup and managed unload. For handles
your plugin manages directly, use the path-based `NativeLibrary.Load` overload
with a private copy if the original DLL must remain replaceable. System libraries
may still resolve through the normal runtime search path.

`PluginContext.Directory` and the diagnostic plugin ID still refer to the original
deployment path. Assets, settings and saves are not copied. Use a dedicated
directory for each plugin; changing a deployment file affects plugin DLLs in
that directory and ancestor deployment directories. Identical file contents do
not trigger a reload. The watcher rescans every five seconds when idle to recover missed
filesystem events and requires a stable snapshot across a 750 ms quiet period.

After a successful unload the old shadow directory is removed. If cleanup or
collection cannot be verified, the old generation's shadow files are retained.
Abnormal game termination can also leave temporary shadow directories; remove
them manually when no F4Forge process is using them.

## Safety and limitations

- An invalid or non-plugin replacement leaves the current plugin running.
- A plugin that does not finish stopping within five seconds is not replaced.
  Deploy again after cleanup finishes. If cleanup throws or its assembly remains
  rooted, the loader refuses to start the next generation at that path.
- A valid replacement that throws during startup is rolled back by the normal
  lifecycle. The previous binary is not automatically restarted; fix and deploy
  again.
- Assembly unloading is cooperative. Threads, static references in external
  assemblies, custom serializers and unmanaged callbacks created outside the
  SDK can prevent unloading. The development mode avoids the shared JSON metadata
  cache and attempts bounded garbage collections off the game thread; these
  collections can still cause global GC pauses.
- Native libraries with independent process-wide state or manually installed
  hooks are not guaranteed to support reloading. The native F4Forge DLL, F4SE and
  the embedded SDK itself are not reloaded.
- Game lifecycle events are not replayed for newly loaded plugins. Check game
  readiness explicitly and resolve fresh game objects as needed.
- External renderer limitations still apply, including PrismaUI callback slots.
  See [UI extensions](ui-extensions.md).

Hot reload is intended for trusted development plugins only. See
[async lifecycle](async-lifecycle.md) for shutdown and cancellation contracts and
[Microsoft's unloadability guide](https://learn.microsoft.com/en-us/dotnet/standard/assembly/unloadability)
for diagnosing retained load contexts.
