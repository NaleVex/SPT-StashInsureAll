# Stash Insure All

Client BepInEx mod for **SPT 4.1.6** that adds an Insure All button to the stash toolbar and skips gear that never needs insurance.

| | |
|--|--|
| **Author** | FunApple |
| **Plugin name** | `FunApple-StashInsureAll` |
| **GUID** | `com.funapple.stashinsureall` |
| **Version** | `1.0.3` |
| **Type** | Client only |
| **Dependencies** | SPT (`com.SPT.core` / BepInEx) |
| **License** | [MIT](LICENSE) |
| **Source** | https://github.com/NaleVex/SPT-StashInsureAll |

## Features

- **Stash Insure All** — toolbar icon next to sort / pin / lock / priority
- Click the button → trader list with total insurance costs
- Pick a trader → confirm payment of **N ₽** → insure equipped loadout
- **Insure All exclusions** (stash button and raid-prep Insure All):
  - Secure container and everything inside it
  - Special slots and everything inside them

Toolbar icon: [shield](https://game-icons.net/1x1/sbed/shield.html) by sbed ([CC BY 3.0](https://creativecommons.org/licenses/by/3.0/)) from [game-icons.net](https://game-icons.net/).

## Installation

1. Download the latest release `.zip` from [GitHub Releases](https://github.com/NaleVex/SPT-StashInsureAll/releases) or The Forge.
2. Extract it into your SPT root folder (the folder that contains `BepInEx` and `EscapeFromTarkov.exe`).
3. Confirm this path exists after extract:

   `BepInEx/plugins/StashInsureAll/StashInsureAll.dll`

4. Launch the game. Open F12 → **FunApple-StashInsureAll** to configure.

## Usage

### From stash

1. Open your inventory / stash.
2. Click the shield icon on the right toolbar.
3. Choose a trader (cost is shown next to each name).
4. Confirm the payment popup.

### Raid preparation

Use the normal Insure All control. Secure-container and special-slot items are skipped automatically when exclusions are enabled.

### F12 settings

| Setting | Default | Purpose |
|--------|---------|---------|
| Enabled | true | Master on/off |
| ExcludeSecureContainer | true | Skip secure container + contents |
| ExcludeSpecialSlots | true | Skip special slots + contents |

## Uninstall

Delete `BepInEx/plugins/StashInsureAll/` and optionally `BepInEx/config/com.funapple.stashinsureall.cfg`.

## Build (developers)

Requires a local SPT install next to this repo (or set `SptDir` when building). The `.csproj` defaults to two folders up from this project → SPT root.

```powershell
dotnet build -c Release
```

Release output is copied to:

`BepInEx/plugins/StashInsureAll/StashInsureAll.dll`

## Project layout

| Path | Role |
|------|------|
| `Plugin.cs` | BepInEx entry (`FunApple-StashInsureAll` / `1.0.3`) |
| `Config/ModConfig.cs` | F12 settings |
| `Services/` | Item collection + secure/special exclusions |
| `UI/` | Stash toolbar button, trader menu, icon loader |
| `Patches/` | Stash panel hook + `CanAddToQueue` exclusion |
| `Assets/insure-icon.png` | Embedded toolbar glyph |

## Changelog

### 1.0.3

- Replaced thin umbrella glyph with a solid shield icon for readability
- Matched toolbar cyan tint / square button size

### 1.0.2

- Exclude special-slot items from Insure All
- Stash button clones sort-button size and uses an icon instead of wide text

### 1.0.1

- Fixed raid-prep Insure All crash (removed unsafe toggle rebind)
- Secure-container exclusion kept via `CanAddToQueue`

### 1.0.0

- First release for SPT 4.1.6
- Stash Insure All trader picker + payment confirm
- Secure-container exclusion for Insure All
