# Tidefall · Play Total Annihilation on a new 3D engine

**Public preview 5 · Single-player skirmish · Windows x64**　[한국어](README.ko.md)

Tidefall reads the units and maps from your own **Total Annihilation** installation and runs ARM and CORE skirmishes on our modified build of [TA Reborn 1.1.4](https://github.com/Jared-woodruff/TA-Reborn/releases/tag/v1.1.4). It’s a free, unofficial single-player preview for Windows x64.

[**Watch the 90-second trailer**](https://paconal888-a11y.github.io/tidefall-total-annihilation/#gameplay) · [Screens and controls](https://paconal888-a11y.github.io/tidefall-total-annihilation/#interface) · [Install](https://paconal888-a11y.github.io/tidefall-total-annihilation/#install) · [한국어 안내](https://paconal888-a11y.github.io/tidefall-total-annihilation/ko.html) · [Feedback](https://github.com/paconal888-a11y/tidefall-total-annihilation/discussions/1)

[![ARM moves out at sunset on Painted Desert](docs/media/march.png)](https://paconal888-a11y.github.io/tidefall-total-annihilation/#gameplay)

Staged in Preview 5 with pre-positioned forces. Some scenes use faster construction or unlimited resources. Includes flashing lights, a new score and sound effects added for this trailer.

Select a factory to see what’s building, how much metal and energy it draws and when it will finish. Select a mixed squad to see how many units need repair.

[Compare the same scenes with TA Reborn](https://paconal888-a11y.github.io/tidefall-total-annihilation/#compare) · [36 AI test games](https://paconal888-a11y.github.io/tidefall-total-annihilation/#lab)

Choose **Original TA** in the launcher for the original roster. Your first skirmish opens on Painted Desert. **Tidefall**, selected by default, adds six maps and two flagships with dedicated docks. Both modes use the same engine and keep separate saves.

## In the new engine

- The Steam Commander Pack on our test PC loaded 278 unit and building types and 128 skirmish maps with add-ons off. Counts depend on the installed data.
- Left-click to select, right-click to give orders. Zoom with the wheel or press F5 to switch between free and classic views.
- Check the queue, resource drain and estimated time for the next unit. Set opponent difficulty and play style independently.

## Install

Once you have TA, the optional [Windows setup helper](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.1.0-preview.5/Tidefall-Setup.exe) can fetch both packages, verify each ZIP and unpack them into a new folder. It is unsigned. If Windows blocks it, use the manual steps below.

[Setup source and build steps](https://github.com/paconal888-a11y/tidefall-total-annihilation/tree/main/setup) · SHA-256 `87648480700e4043e6676b7064fc67ca6a13a56495415e3f004e51a6555a3612`

### Manual installation

1. Install Total Annihilation from [Steam](https://store.steampowered.com/app/298030/Total_Annihilation/) or [GOG](https://www.gog.com/en/game/total_annihilation_commander_pack). Use the Commander Pack with its expansion data. We tested the Steam copy on one PC.
2. Extract the [official TA Reborn 1.1.4 Windows x64 ZIP](https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.4/TA-Reborn-1.1.4-windows-x64.zip) and [Tidefall for Windows](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.1.0-preview.5/Tidefall-Preview-5-win64.zip) to **different folders**. Keep both. The launcher expects the x64 ZIP of that specific Reborn release.
3. Open **launch\Tidefall.exe** in the Tidefall folder. Pick English or Korean and choose Original TA or Tidefall. For TA, choose the folder with **totala1.hpi** and **totala2.hpi**. For Reborn, select the folder with **ta-reborn.exe** and **assets**.
4. Choose **Verify files**, then **Play**. A new profile starts with one Normal computer opponent. Allow several minutes for the initial model load. Left click selects, right click gives an order.

Requires Windows x64, .NET Framework 4.8 and a GPU able to run TA Reborn. The builds are unsigned. Check [SHA256SUMS.txt](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.1.0-preview.5/SHA256SUMS.txt) against your ZIP with PowerShell's Get-FileHash. No administrator rights are needed. Do not merge this folder into TA or TA Reborn.

<details>
<summary>Optional maps and flagships</summary>

[Map gallery](https://paconal888-a11y.github.io/tidefall-total-annihilation/#maps) · [Compare flagships](https://paconal888-a11y.github.io/tidefall-total-annihilation/#fleet) · [Naval clip](https://paconal888-a11y.github.io/tidefall-total-annihilation/#watch)


Send a **Construction Ship** or **Adv. Construction Aircraft** to deep water. Find **Flagship Dock** in its build menu, leave the exits clear, then select the finished dock to build a ship. The two flagships are late-game experiments. Their costs are tuned for this preview.

| Side | Ship | Hull | Shield | Metal | Energy |
|---|---|---:|---:|---:|---:|
| ARM | Pelagos | 241,000 | 121,000 | 44,500 | 795,000 |
| CORE | Deus | 320,000 | 96,000 | 48,000 | 820,000 |

**Pelagos** is the faster ship with layered air cover. **Deus** carries an ion array, wide shield and nearby repair support. Each dock costs 6,800 metal and 57,200 energy.

| Caldera Reach · 4 starts | Frostwake Strait · 6 | Vesper Sound · 8 |
|---|---|---|
| ![Caldera Reach](docs/media/caldera.png) | ![Frostwake Strait](docs/media/frostwake.png) | ![Vesper Sound](docs/media/vesper.png) |

Also included are Ashen Caldera (8 starts), Driftglass Sound (8) and Viridian Cross (10).

**Open Annihilation players** can [pick a standalone map](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/maps-oa-1.0) and [compare starts with other players](https://github.com/orgs/open-annihilation/discussions/103). The map files contain terrain only. The Tidefall Windows preview includes all six maps and both flagships.

</details>

## Scope, saves and feedback

* This first public playtest is a standalone mod configuration for TA owners. It does not require or bundle Escalation. The private build's walkers, resource banks and full roster are outside this release. Multiplayer, GOG, older saves and other mod combinations have not been verified.
* Separate profiles live in **%LOCALAPPDATA%\Tidefall\Preview5**. The expansion uses **sectors**, the no-add-on configuration uses **base**. Exiting the game and removing only the extracted Tidefall folder leaves those profiles intact. Back them up before changing versions.
* Please [report a bug or send playtest feedback](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new/choose). Include your map, faction, difficulty, GPU model and steps. Redact personal paths and names. Do not upload game files.
* [Release notes](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/v0.1.0-preview.5) · [Complete engine source and locked dependencies](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.1.0-preview.5/Tidefall-engine-source.zip) · [Launcher source](launch/Tidefall.cs) · [Notices](NOTICE.md). The automatic GitHub source archive contains the project page and launcher. Use the separate engine source ZIP for the engine.
