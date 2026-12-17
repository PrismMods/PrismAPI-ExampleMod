# Prism Example Mod

A complete A Dance of Fire and Ice mod built with [PrismAPI](https://github.com/PrismMods/PrismAPI). **Use this repo as a template for your own mod.**

Each file has one job:

| File | What it shows |
|---|---|
| [src/ExampleMod.cs](src/ExampleMod.cs) | the entry point: lifecycle (`OnEnable`, `OnUpdate`), wiring the parts together |
| [src/Config.cs](src/Config.cs) | settings as plain fields, with an auto-generated settings screen (`[Range]`, `[Header]`, `[Tooltip]`, `KeyCode`, `Color`) |
| [src/ComboTracker.cs](src/ComboTracker.cs) | game events (`Game.Hit`, `LevelStart`, `Death`, `Complete`) and `Scope.OnEnd` cleanup |
| [src/UI/ComboOverlay.cs](src/UI/ComboOverlay.cs) | on-screen text with `Bind`, plus pop, shake and color animations |
| [src/UI/StatsWindow.cs](src/UI/StatsWindow.cs) | a draggable window with live text, a toggle, a slider and buttons (opened with **F7**) |
| [src/Patches/PausePatches.cs](src/Patches/PausePatches.cs) | a custom patch by name: `[Postfix("scrController.TogglePauseGame")]` |

It also auto-updates from this repo's GitHub releases.

One DLL runs on both UnityModManager and MelonLoader.

## Build

```sh
git clone --recursive https://github.com/PrismMods/PrismAPI-ExampleMod.git
cd PrismAPI-ExampleMod
dotnet build -c Release
```

The build gives you:

- `dist/ExampleMod.zip`, ready to share
- an auto-install into `<game>/Mods/ExampleMod/` (turn it off with `-p:Install=false`)

Prism finds your game automatically by reading your Steam library list, so a game on another drive or an external volume works too. Auto-install puts the mod in the right folder for your loader. Both are set up and explained in [ExampleMod.csproj](ExampleMod.csproj). To force a path, uncomment `<GamePath>` there or set the `ADOFAI_PATH` environment variable.

Needs the [.NET SDK](https://dotnet.microsoft.com/download) (any recent version) and ADOFAI installed.

## Make it yours

1. In `ExampleMod.csproj`, change `ModId`, `ModName`, `Authors` and `ModRepo`.
2. Write your mod in `src/` (any number of `.cs` files). The [PrismAPI README](https://github.com/PrismMods/PrismAPI#2-cheat-sheet) has the full cheat sheet.
3. Get Prism updates: `git submodule update --remote PrismAPI`.

## Release (auto-update)

1. Bump `<Version>` in the csproj and build.
2. Create a GitHub release tagged with that version, e.g. `1.0.1`.
3. Attach `dist/ExampleMod.zip` to the release.

Players' copies pick up the release on their next launch.

## Install a built mod

- **UnityModManager:** unzip into `Mods/`.
- **MelonLoader:** put `ExampleMod.dll` into `Mods/`.
