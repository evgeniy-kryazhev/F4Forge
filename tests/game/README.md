# In-game tests

Unit tests in `tests/dotnet/` and `native/src/tests/` replace the engine with test
transports. The tests here run inside Fallout 4 and call the real game through the public
SDK, the same way a plugin author's code does.

| Path | Purpose |
| --- | --- |
| `F4Forge.Testing/` | Reusable runner: `[GameTest]` discovery, `GameTestContext`, timeouts, cleanup, result files and coverage. It does not depend on the framework's own tests. |
| `F4Forge.GameTests/` | The framework's test plugin, with one folder per SDK subsystem. |
| `../dotnet/F4Forge.Testing.Tests/` | Unit tests of the runner with a fake game host. |
| `../../scripts/game-tests.ps1` | Builds, deploys, launches the game, recovers from crashes and writes the report. |

## Running

Requirements: Steam running, F4SE, Address Library and the .NET 10 x64 Runtime in the game.
Install Buffout 4 so crashes leave a log. Use a dedicated test profile: tests change the
world, write a save named `F4ForgeGameTests` and quit the game when they finish.

```powershell
./scripts/game-tests.ps1 -GameDirectory 'D:\Games\Fallout 4'
./scripts/game-tests.ps1 -GameDirectory 'D:\Games\Fallout 4' -Filter 'Actors.*','Inventory.*' -SkipNativeBuild
```

`-StartCommand` chooses how the run enters the world from the main menu: the default
`coc QASmoke` needs no save; `load <save name>` starts from a prepared save.

### Mod Organizer 2

When the game's mods, including Address Library, are installed through Mod Organizer 2, launch
the run through MO2. Launching `f4se_loader.exe` directly bypasses MO2's virtual file system,
so F4SE finds no Address Library and the plugins fail to load.

```powershell
./scripts/game-tests.ps1 -ModOrganizerDirectory 'C:\Games\FalloutAEReborn' -Profile 'Default'
```

- The build goes into the mod `F4Forge-GameTests` (`-ModName`) instead of the game's `Data`
  folder: `F4SE\Plugins\F4Forge.dll`, and `F4ForgeNet\F4Forge.GameTests\` with `run.json`.
- The mod must be enabled in the profile and placed above the installed `F4Forge-*` mod so its
  `F4Forge.dll` wins. Otherwise the script stops with exit code 2 and says what to change.
  `-EnableMod` adds `+F4Forge-GameTests` to the top of `modlist.txt` and keeps a backup in
  `modlist.txt.bak-f4forge-gametests`; MO2 must be closed for that.
- The game starts with `ModOrganizer.exe -p <profile> "moshortcut://:<executable>"`, where
  `-Executable` is the title of the MO2 executable that runs F4SE (`F4SE` by default). The empty
  name before `:` selects a portable MO2 instance.
- `-GameDirectory` defaults to the game path from `ModOrganizer.ini`. `F4FORGE_MO2_DIR` can
  replace `-ModOrganizerDirectory`.
- Close MO2 before the run. An open MO2 receives the launch request itself, so it keeps its
  selected profile and does not see `F4FORGE_HOT_RELOAD` for `-KeepGameOpen`.
- Results are written to the absolute `build/game-tests/<RunId>/` path from `run.json`, outside
  MO2's virtual file system.

The report is in `build/game-tests/<RunId>/`:

- `summary.md` and `summary.json`: outcomes, failures with details, coverage.
- `results.jsonl`: one line per test, including the channel routes it called.
- `coverage.json`: routes, SDK operations and events without a passing test.
- `crash-logs/`: Buffout 4 logs of crashes during the run.

The script exits with 0 when nothing failed, 1 when a test failed, timed out or crashed,
and 2 when the run could not finish.

### Fast iteration with hot reload

```powershell
./scripts/game-tests.ps1 -GameDirectory 'D:\Games\Fallout 4' -KeepGameOpen
# Edit tests or SDK code, then rerun in the open game:
./scripts/game-tests.ps1 -GameDirectory 'D:\Games\Fallout 4' -Attach -SkipNativeBuild
```

`-KeepGameOpen` launches with `F4FORGE_HOT_RELOAD=1` and leaves the game running. `-Attach`
writes a new `run.json` and redeploys the test plugin; the hot reload restarts it and it runs
the selected tests without restarting the game. Native changes still need a restart.

## How a run works

1. The test plugin starts with the game. Without `run.json` next to its DLL it stays idle.
2. It waits for game data, runs `startCommand` and waits until the player is in a cell.
3. It runs every selected test that has no result in `results.jsonl` yet. Before each test it
   writes `progress.json`; after it, it appends a result line.
4. It writes `coverage.json` and `done.json`, then quits with `qqq`.

If the game crashes or a test hangs, the script records that test as `crashed` or `timeout`,
copies the crash log and starts the game again. The next session continues with the
remaining tests.

## Writing tests

```csharp
[GameTestSuite("Actors")]
public sealed class ActorValueTests
{
    [GameTest]
    [Covers(typeof(SetActorBaseValue)), Covers(typeof(GetActorValue))]
    public void SetActorBaseValueChangesTheBase(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var health = test.Assert.NotNull(test.Objects.Query(new FormById<ActorValue>(0x2D4)));
        var original = test.Messages.Query(new GetActorValue(player, health, ActorValueKind.Base));
        test.OnCleanup(() => test.Messages.Execute(new SetActorBaseValue(player, health, original)));

        test.Assert.True(test.Messages.Execute(new SetActorBaseValue(player, health, original + 25)));
        test.Assert.Near(original + 25, test.Messages.Query(new GetActorValue(player, health, ActorValueKind.Base)));
    }
}
```

- A test is a public instance method with `[GameTest]` that takes `GameTestContext` and
  returns `void` or `Task`. Its name is `<suite>.<method>`; the suite defaults to the class name.
- A synchronous test runs on the game thread. An asynchronous test runs on the thread pool and
  reaches the game thread with `await test.Game(() => ...)`.
- `test.ExpectEvent<TEvent>(match)` starts waiting for a notification. Call it before the action
  that publishes the event, then `await` it.
- `test.OnCleanup` undoes changes on the game thread after the test, whatever its outcome.
- `test.Skip("reason")` marks a test that cannot run here, for example without an optional mod.
- `[GameTest(TimeoutSeconds = 30)]` overrides the default timeout of 5 seconds.

## Coverage

- **Routes:** every channel method registered before the tests start must be called
  successfully by a passing test. The runner reads the calls from the plugin's diagnostics
  history, so declarations are not needed.
- **Operations:** every public `IQuery`/`ICommand` in `F4Forge.Net` needs a passing test with
  `[Covers(typeof(...))]` that also called the operation's route.
- **Events:** every public `IGameEvent` needs a passing test with `[Covers(typeof(...))]`.
- **Native functions:** `[CoversNative("RE::Type::Method")]` is compared with the entries checked
  in `docs/api.md`.

New routes, operations and events appear in the report as missing until a test covers them.
