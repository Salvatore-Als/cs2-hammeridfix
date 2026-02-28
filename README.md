# HammerIdFix

CounterStrikeSharp plugin that fixes hammer IDs not applying on entities outside of tools.

## Credits

- **Poggu** — Original C++ implementation
- **VeryGames** — For the server

## Installation

Copy `HammerIdFix` to `game/csgo/addons/counterstrikesharp/plugins/`.

## Configuration

The plugin creates a config in `addons/counterstrikesharp/configs/plugins/HammerIdFix/`. You can adjust the vtable offsets if needed after a game update:

- `offset_linux` — Default: 117
- `offset_windows` — Default: 118
