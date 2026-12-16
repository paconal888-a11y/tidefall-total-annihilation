# Tidefall for Total Annihilation

**Public preview 5 · Single-player skirmish · Windows x64**　[한국어](README.ko.md)

[Get the Windows ZIP](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.1.0-preview.5/Tidefall-Preview-5-win64.zip)　·　[Maps and installation](https://paconal888-a11y.github.io/tidefall-total-annihilation/)　·　[Feedback](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new/choose)

[Watch Pelagos and Deus in combat · 16 seconds](https://paconal888-a11y.github.io/tidefall-total-annihilation/#watch)　·　[Join the playtest discussion](https://github.com/paconal888-a11y/tidefall-total-annihilation/discussions/1)

[Compare the flagships](https://paconal888-a11y.github.io/tidefall-total-annihilation/#fleet)　·　[Explore all six maps](https://paconal888-a11y.github.io/tidefall-total-annihilation/#maps)

[![Deus under its fleet shield · Watch the skirmish](docs/media/broadside.png)](https://paconal888-a11y.github.io/tidefall-total-annihilation/#watch)

On Caldera Reach, the two main islands face each other across a chain of narrow channels. Secure the crossing with aircraft or build your fleet in the open water to the south.

Tidefall is a free, unofficial skirmish mod for owners of **Total Annihilation**. It runs on a modified build of [TA Reborn 1.1.4](https://github.com/Jared-woodruff/TA-Reborn/releases/tag/v1.1.4). Both sides get a flagship and a dedicated dock. Six new 40 × 40 maps give your land forces, air wings and fleets room to fight. The preview also changes CPU opponents, production status, shields, combat effects, model caching and Korean text.

## Install

1. Install Total Annihilation from [Steam](https://store.steampowered.com/app/298030/Total_Annihilation/) or [GOG](https://www.gog.com/en/game/total_annihilation_commander_pack). Use the Commander Pack with its expansion data. We tested the Steam copy on one PC.
2. Extract the [official TA Reborn 1.1.4 Windows x64 ZIP](https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.4/TA-Reborn-1.1.4-windows-x64.zip) and [Tidefall for Windows](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.1.0-preview.5/Tidefall-Preview-5-win64.zip) to **different folders**. Keep both. The launcher expects the x64 ZIP of that specific Reborn release.
3. Open **launch\Tidefall.exe** in the Tidefall folder. Pick English or Korean and leave the Tidefall mode selected. For TA, choose the folder with **totala1.hpi** and **totala2.hpi**. For Reborn, select the folder with **ta-reborn.exe** and **assets**.
4. Choose **Verify files**, then **Play**. Start a fresh match on **Caldera Reach** with one computer opponent. Allow several minutes for the initial model load. Left click selects, right click gives an order.

Requires Windows x64, .NET Framework 4.8 and a GPU able to run TA Reborn. The builds are unsigned. Check [SHA256SUMS.txt](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.1.0-preview.5/SHA256SUMS.txt) against your ZIP with PowerShell's Get-FileHash. No administrator rights are needed. Do not merge this folder into TA or TA Reborn.

## From construction ship to flagship

Send a **Construction Ship** or **Adv. Construction Aircraft** to deep water. Find **Flagship Dock** in its build menu, leave the exits clear, then select the finished dock to build a ship. The two flagships are late-game experiments. Their costs are tuned for this preview.

| Side | Ship | Hull | Shield | Metal | Energy |
|---|---|---:|---:|---:|---:|
| ARM | Pelagos | 241,000 | 121,000 | 44,500 | 795,000 |
| CORE | Deus | 320,000 | 96,000 | 48,000 | 820,000 |

**Pelagos** is the faster ship with layered air cover. **Deus** carries an ion array, wide shield and nearby repair support. Each dock costs 6,800 metal and 57,200 energy.

| Caldera Reach · 4 starts | Frostwake Strait · 6 | Vesper Sound · 8 |
|---|---|---|
| ![Caldera Reach](docs/media/caldera.png) | ![Frostwake Strait](docs/media/frostwake.png) | ![Vesper Sound](docs/media/vesper.png) |

Also included are Ashen Caldera (8 starts), Driftglass Sound (8) and Viridian Cross (10). The screenshot above is an in-engine test with accelerated construction. Standard matches use normal build times.

**Open Annihilation players** can [pick a standalone map](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/maps-oa-1.0) and [compare starts with other players](https://github.com/orgs/open-annihilation/discussions/103). The map files contain terrain only. The Tidefall Windows preview includes all six maps and both flagships.

## Scope, saves and feedback

* This first public playtest is a standalone mod configuration for TA owners. It does not require or bundle Escalation. The private build's walkers, resource banks and full roster are outside this release. Multiplayer, GOG, older saves and other mod combinations have not been verified.
* Separate profiles live in **%LOCALAPPDATA%\Tidefall\Preview5**. The expansion uses **sectors**, the no-add-on configuration uses **base**. Exiting the game and removing only the extracted Tidefall folder leaves those profiles intact. Back them up before changing versions.
* Please [report a bug or send playtest feedback](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new/choose). Include your map, faction, difficulty, GPU model and steps. Redact personal paths and names. Do not upload game files.
* [Release notes](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/v0.1.0-preview.5) · [Complete engine source and locked dependencies](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.1.0-preview.5/Tidefall-engine-source.zip) · [Launcher source](launch/Tidefall.cs) · [Notices](NOTICE.md). The automatic GitHub source archive contains the project page and launcher. Use the separate engine source ZIP for the engine.
