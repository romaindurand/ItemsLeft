# ItemsLeft

ItemsLeft shows how many materials you're carrying and how many you need under each material icon in Valheim's build panel. If you're carrying 31 Stone and 3 Surtling Cores, the Charcoal Kiln shows `31/20` for Stone and `3/5` for Surtling Cores.

Equip the Hammer, Cultivator, Hoe, or any other tool that uses Valheim's build panel. The counts update as you select or hover over a build piece and as your inventory changes.

## Screenshots

**Planting a carrot.** The Cultivator shows 66 seeds carried and one required.

![Cultivator panel for Carrot showing a seed count of 66/1](https://raw.githubusercontent.com/romaindurand/ItemsLeft/main/docs/screenshots/cultivator-carrot.png)

**Building a campfire.** The Hammer shows enough wood and highlights the missing stone in red.

![Campfire requirements showing 0/5 Stone in red and 2/2 Wood](https://raw.githubusercontent.com/romaindurand/ItemsLeft/main/docs/screenshots/hammer-campfire.png)

## Installation

Install BepInExPack Valheim in your profile, then import the ZIP through **Settings → Import local mod** in your mod manager. To install manually, copy `ItemsLeft.dll` to `BepInEx/plugins/ItemsLeft/`. Restart Valheim after installation.

## Building from source

Set `VALHEIM_DIR` to the game folder and `BEPINEX_DIR` to your profile's BepInEx folder.

- `make build` compiles the plugin.
- `make` compiles the plugin and copies the DLL to your profile.
- `make package` creates the Thunderstore ZIP in `dist/`.
- Run `make publish` with `tcli` installed and your Thunderstore service account token set as `TCLI_AUTH_TOKEN`. The command builds, verifies, and uploads the ZIP using the destinations in `thunderstore.toml`. [Thunderstore CLI authentication](https://github.com/thunderstore-io/thunderstore-cli/wiki#authentication)
