# ItemsLeft

ItemsLeft shows how many materials you're carrying and how many you need under each material icon in Valheim's build panel. If you're carrying 31 Stone and 3 Surtling Cores, the Charcoal Kiln shows `31/20` for Stone and `3/5` for Surtling Cores.

Equip the Hammer, Cultivator, Hoe, or any other tool that uses Valheim's build panel. The counts update as you select or hover over a build piece and as your inventory changes.

## Installation

Install BepInExPack Valheim in your profile, then import the ZIP through **Settings → Import local mod** in your mod manager. To install manually, copy `ItemsLeft.dll` to `BepInEx/plugins/ItemsLeft/`. Restart Valheim after installation.

## Building from source

Set `VALHEIM_DIR` to the game folder and `BEPINEX_DIR` to your profile's BepInEx folder.

- `make build` compiles the plugin.
- `make` compiles the plugin and copies the DLL to your profile.
- `make package` creates the Thunderstore ZIP in `dist/`.
