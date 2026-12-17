# Tidefall · Total Annihilation on a new 3D engine

**Beta 1.1 · Windows x64 · English and Korean**　[한국어](README.ko.md)

Play ARM or CORE with the units and maps from your own **Total Annihilation** installation. Tidefall is a free, unofficial project based on a modified build of [TA Reborn 1.1.4](https://github.com/Jared-woodruff/TA-Reborn/releases/tag/v1.1.4).

[**Windows setup**](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.1/Tidefall-Setup.exe) · [**Manual download**](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.1/Tidefall-Beta-1.1-Windows-x64.zip) · [Release notes](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/v0.2.0-beta.1.1) · [LAN co-op](#lan-co-op) · [Player discussion](https://github.com/paconal888-a11y/tidefall-total-annihilation/discussions/1)

[![Deus fires its ion cannon across the fleets at Caldera Reach](docs/media/breakwater.jpg)](https://youtu.be/cXgJt7OKyD4)

**Breakwater · Beta 1.1 trailer · 1 min 24 sec** · [Watch on YouTube](https://youtu.be/cXgJt7OKyD4) · [Watch with English or Korean subtitles](https://paconal888-a11y.github.io/tidefall-total-annihilation/#gameplay)

Follow the Commander from the first build order to a 528-unit battle on Painted Desert. Fly over the ridge on Greenhaven, then join 100 ships and 52 aircraft at Caldera Reach as the CORE flagship Deus fires its Perihelion ion cannon at the phase shield of ARM’s Pelagos.

Flashing lights. Filmed in Beta 1.1 with staged forces and a free camera. Some scenes use faster construction or unlimited resources. We graded the footage and added music and sound effects.

**Preview 5 archive** · [Interface comparison](https://paconal888-a11y.github.io/tidefall-total-annihilation/#compare) · [36 AI test games](https://paconal888-a11y.github.io/tidefall-total-annihilation/#lab)

**Help test the beta.** [First game](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new?template=first-game.yml) · [Two-PC co-op](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new?template=lan-test.yml) · [Report a bug](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new?template=playtest.md)

Each playtest form takes two selections. Setup failures are useful too. These reports are public, so please leave out names, addresses and logs.

## Your first match

Choose **Original TA** to play with your installed roster and maps. **Tidefall** adds eight maps, two flagships and their docks. The first Tidefall skirmish opens on Caldera Reach. For the two new eight-player maps, search for **Blackwater Divide** to fight across a winding land bridge or **Copper Meridian** for a broad front between lakes.

- Left-click to select and right-click to order. Zoom with the wheel. F5 switches between free and classic views.
- Select a factory to see its queue, resource draw and time to completion. Hover over a resource bar to spot a shortfall.
- Select damaged units and idle mobile constructors together. Right-click the group status panel at the bottom to assign repairs to up to 16 units.
- Open **Conquest** to link battles across territories, or **Campaign** for missions available in your TA installation.

## Install

You need Windows x64, .NET Framework 4.8, a GPU that runs TA Reborn and your own copy of Total Annihilation with expansion data. We tested the [Steam Commander Pack](https://store.steampowered.com/app/298030/Total_Annihilation/) on one PC. The [GOG edition](https://www.gog.com/en/game/total_annihilation_commander_pack) is untested.

The optional [setup helper](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.1/Tidefall-Setup.exe) downloads the two required ZIPs, verifies their SHA-256 hashes and extracts them into a new folder. Open `Tidefall\launch\Tidefall.exe` to play. The binaries are unsigned. If Windows blocks setup, use the manual steps below.

[Setup checksums](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.1/Setup-SHA256.txt) · [Setup source](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.1/Tidefall-Setup-source.zip) · [Build instructions](setup/README.md)

### Manual installation

1. Extract [TA Reborn 1.1.4 for Windows x64](https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.4/TA-Reborn-1.1.4-windows-x64.zip) and [Tidefall Beta 1.1](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.1/Tidefall-Beta-1.1-Windows-x64.zip) into separate folders. Keep both. Leave your original TA and previous Tidefall installations intact.
2. Open `Tidefall\launch\Tidefall.exe`. Choose the TA folder with `totala1.hpi` and `totala2.hpi` and the Reborn folder with `ta-reborn.exe` and `assets`.
3. Select **Verify files**, then **Tidefall → Skirmish → Open Skirmish**. Allow a few minutes for models to load the first time. The launcher offers lower graphics settings for a single session.

Use PowerShell’s `Get-FileHash` to compare the Tidefall ZIP with [SHA256SUMS.txt](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.1/SHA256SUMS.txt).

## LAN co-op

Choose **Co-op / Versus** on both PCs with matching Beta 1.1 packages, TA data and game settings. Use different player names. Host a LAN game and have the second player join. With two seated players and at least four starting positions, use the two-player co-op preset to add two computer opponents. Ready up after changes.

We checked synchronization between two game processes on one PC. Separate PCs and internet play remain untested. [LAN guide](LAN.md) · [한국어](LAN.ko.md) · [Optional log comparison tool](Tidefall-LAN.ps1)

<details>
<summary>Optional maps and flagships</summary>

[Map gallery](https://paconal888-a11y.github.io/tidefall-total-annihilation/#maps) · [Compare flagships](https://paconal888-a11y.github.io/tidefall-total-annihilation/#fleet) · [Preview 5 naval clip](https://paconal888-a11y.github.io/tidefall-total-annihilation/#watch)

Send a **Construction Ship** or **Adv. Construction Aircraft** to deep water. Find **Flagship Dock** in its build menu, leave the exits clear, then select the finished dock to build a ship. Both flagships are available on the first page of their dock’s production menu.

| Side | Ship | Hull | Shield | Metal | Energy |
|---|---|---:|---:|---:|---:|
| ARM | Pelagos | 241,000 | 121,000 | 44,500 | 795,000 |
| CORE | Deus | 320,000 | 96,000 | 48,000 | 820,000 |

**Pelagos** is the faster ship with layered air cover. **Deus** carries an ion array, wide shield and nearby repair support. Each dock costs 6,800 metal and 57,200 energy.

| Caldera Reach · 4 starts | Frostwake Strait · 6 | Vesper Sound · 8 |
|---|---|---|
| ![Caldera Reach](docs/media/caldera.png) | ![Frostwake Strait](docs/media/frostwake.png) | ![Vesper Sound](docs/media/vesper.png) |

Also included are Ashen Caldera (8 starts), Driftglass Sound (8) and Viridian Cross (10).

**Open Annihilation players** can [pick a standalone map](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/maps-oa-1.0) and [compare starts with other players](https://github.com/orgs/open-annihilation/discussions/103). The map files contain terrain only. All eight are included in Beta 1.1.

</details>

## Saves and feedback

Start a new match in Beta 1.1. Open old saves and replays in their original version. Profiles are separate under `%LOCALAPPDATA%\Tidefall\Beta11`, with `base` for Original TA and `sectors` for Tidefall. The download excludes the original game, upstream Reborn assets, Escalation and private add-ons.

[Report a problem](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new/choose) with your map, side, difficulty, game mode and steps. Remove names and personal paths. Please keep game archives and saves private.

[Engine source, build script and locked dependencies](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.1/Tidefall-Beta-1.1-engine-source.zip) · [Launcher source](launch/Tidefall.cs) · [Notices](NOTICE.md). The engine source is a separate release asset. GitHub’s automatic source archives cover this repository only.
