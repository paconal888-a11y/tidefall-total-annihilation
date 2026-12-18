# Tidefall · Total Annihilation in 3D

**Beta 1.3 · Windows x64 · English and Korean**　[한국어](README.ko.md)

Command ARM or CORE on the maps you remember. Zoom from a classic overhead view to the waterline and watch a destroyer cover your tanks as they cross the shore. Tidefall is a free, unofficial fork of [TA Reborn 1.1.4](https://github.com/Jared-woodruff/TA-Reborn/releases/tag/v1.1.4). Reborn provides the 3D engine and reads the units, maps and campaigns from **your installed copy of Total Annihilation and its expansions**.

[**Windows setup**](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Tidefall-Setup.exe) · [**Manual installation**](#manual-installation) · [Release notes](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/v0.2.0-beta.1.3) · [LAN co-op](#lan-co-op) · [Player discussion](https://github.com/paconal888-a11y/tidefall-total-annihilation/discussions/1)

Setup downloads both Tidefall and TA Reborn (about 407 MiB total). Leave 1.5 GiB free. Manual installation also requires both ZIPs. You do not need Escalation.

## Can you get all three to fire within five seconds?

Three Stumpies are heading for a CORE fusion plant on Blackwater Divide. Two Brawlers could get there first, well ahead of the destroyer. Do you want the earliest possible hit or a short burst of fire from land, sea and air?

[![Three tanks, two gunships and a destroyer target a CORE fusion plant in the Beta 1.3 drill](docs/media/joint-plan-en.png)](docs/media/joint-contact-en.png)

1. Open **Joint strike drill** in the launcher. Your six units are already selected. Point at the enemy reactor on the right.
2. Press **Shift + Alt + J** to preview departures. The tanks can start now. The destroyer waits 11 seconds and the gunships wait 12.
3. Press **Alt + J** to issue the orders. The game measures the gap between the first shots from each arm. Reopen the drill and right-click the reactor instead. Which order would you use if the target could move?

On this fixed setup we saw a gap of **1.17 seconds** with Joint Strike and **13.27–13.60 seconds** with a regular attack across four order timings. [See the result in game](docs/media/joint-contact-en.png). These are firing times. Turning, terrain and target movement still affect the engagement.

The same shortcuts work in **Tidefall single-player skirmishes**. Select at least two mobile combat units and point at a visible enemy. A strike replaces the participating units’ current orders. A fresh move or attack order overrides the wait. The maximum delay is 20 seconds.

## What Tidefall adds

- Eight large battlefields, two faction flagships and dedicated docks in Tidefall mode.
- A factory queue you can edit mid-build. Left-click a waiting unit to move one to the front or right-click to remove one. The unit under construction keeps its progress.
- Shield charge and recovery indicators, distinct flak bursts and underwater impacts, and a group repair command.

[**Tell us about your first strike**](https://github.com/paconal888-a11y/tidefall-total-annihilation/discussions/1) · [Installation](#install) · [Screenshots](https://paconal888-a11y.github.io/tidefall-total-annihilation/#shots)

## Earlier gameplay

[![Deus fires its ion cannon across the fleets at Caldera Reach](docs/media/breakwater.jpg)](https://youtu.be/cXgJt7OKyD4)

**Breakwater · Beta 1.1 trailer · 1 min 24 sec** · [Watch on YouTube](https://youtu.be/cXgJt7OKyD4) · [Watch with English or Korean subtitles](https://paconal888-a11y.github.io/tidefall-total-annihilation/#gameplay) · [In-game screenshots](https://paconal888-a11y.github.io/tidefall-total-annihilation/#shots)

- [00:22 · Ground](https://youtu.be/cXgJt7OKyD4?t=22) — 528 units on Painted Desert
- [00:36 · Air](https://youtu.be/cXgJt7OKyD4?t=36) — Gunships skim the trees on Greenhaven
- [00:49 · Sea](https://youtu.be/cXgJt7OKyD4?t=49) — 100 ships and 52 aircraft at Caldera Reach
- [01:08 · Impact](https://youtu.be/cXgJt7OKyD4?t=68) — The ion beam from Deus hits the shield on Pelagos

**Flashing lights.** We staged the opening forces and camera moves in Beta 1.1. The game handled targeting and damage. Some shots use faster construction or unlimited resources. We added colour grading, music and effects.

[Beta 1.1 AI match results](https://paconal888-a11y.github.io/tidefall-total-annihilation/#lab) · [Compare the Preview 5 interface with TA Reborn](https://paconal888-a11y.github.io/tidefall-total-annihilation/#compare)

**Playtest feedback** [First game](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new?template=first-game.yml) · [Two-PC co-op](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new?template=lan-test.yml) · [Report a bug](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new?template=playtest.md)

The first two forms each take two selections. You can report an installation failure, too. GitHub issues are public. Please omit names, IP addresses, file paths and logs.

## Your first match

Choose **Original TA** for the familiar roster and maps. Choose **Tidefall** for eight more maps, two flagships and their docks. Start at Caldera Reach for naval combat. For a land battle, search for **Blackwater Divide** to defend a winding causeway or **Copper Meridian** to fight between the lakes. Both support eight starting positions.

- Left-click to select and right-click to order. Zoom with the wheel, drag with the middle button to pan and drag with the right button to rotate. Press F5 to switch between free and classic views.
- Select a factory to see its queue, resource draw and time to completion. Hover over a resource bar to spot a shortfall.
- Select damaged units and idle mobile constructors together. Right-click the group status panel at the bottom to assign repairs to up to 16 units.
- Open **Conquest** to link battles across territories, or **Campaign** for missions available in your TA installation.

## Install

You need Windows x64, .NET Framework 4.8, a GPU that runs TA Reborn and your own copy of Total Annihilation with expansion data. We tested the [Steam Commander Pack](https://store.steampowered.com/app/298030/Total_Annihilation/) on one PC. The [GOG edition](https://www.gog.com/en/game/total_annihilation_commander_pack) is untested.

The optional [setup helper](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Tidefall-Setup.exe) downloads the two required ZIPs, verifies their SHA-256 hashes and extracts them into a new folder. Choose **Open folder**, run `Tidefall\launch\Tidefall.exe` and check the game folders. Select **Verify files**, then **Joint strike drill** or **Skirmish → Open Skirmish**. The binaries are unsigned. If Windows blocks setup, use the manual steps below.

[Setup checksums](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Setup-SHA256.txt) · [Setup source](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Tidefall-Setup-source.zip) · [Build instructions](setup/README.md)

### Manual installation

1. Extract [TA Reborn 1.1.4 for Windows x64](https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.4/TA-Reborn-1.1.4-windows-x64.zip) and [Tidefall Beta 1.3](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Tidefall-Beta-1.3-Windows-x64.zip) into separate folders. Keep both. Leave your original TA and previous Tidefall installations intact.
2. Open `Tidefall\launch\Tidefall.exe`. Choose the TA folder with `totala1.hpi` and `totala2.hpi` and the Reborn folder with `ta-reborn.exe` and `assets`.
3. Select **Verify files**, then **Tidefall → Skirmish → Open Skirmish**. Allow a few minutes for models to load the first time. The launcher offers lower graphics settings for a single session.

Use PowerShell’s `Get-FileHash` to compare the Tidefall ZIP with [SHA256SUMS.txt](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/SHA256SUMS.txt).

## LAN co-op

**Experimental.** In three automated matches with two local TCP peers on one PC, all 1,920 state checks matched. Separate PCs and internet play remain untested.

Choose **Co-op / Versus** on both PCs with matching Beta 1.3 packages, TA data and game settings. Use different player names. Host a LAN game and have the second player join. With two seated players and at least four starting positions, use the two-player co-op preset to add two computer opponents. Ready up after changes.

[LAN guide](LAN.md) · [한국어](LAN.ko.md) · [Optional log comparison tool](Tidefall-LAN.ps1)

<details>
<summary>Optional maps and flagships</summary>

[Map gallery](https://paconal888-a11y.github.io/tidefall-total-annihilation/#maps) · [Compare flagships](https://paconal888-a11y.github.io/tidefall-total-annihilation/#fleet) · [Fleet battle](https://youtu.be/cXgJt7OKyD4?t=49)

Send a **Construction Ship** or **Adv. Construction Aircraft** to deep water. Find **Flagship Dock** in its build menu, leave the exits clear, then select the finished dock to build a ship. Your faction’s flagship is on the first page of the dock’s production menu.

| Side | Ship | Hull | Shield | Metal | Energy |
|---|---|---:|---:|---:|---:|
| ARM | Pelagos | 241,000 | 121,000 | 44,500 | 795,000 |
| CORE | Deus | 320,000 | 96,000 | 48,000 | 820,000 |

**Pelagos** is the faster ship with layered air cover. **Deus** carries an ion array, wide shield and nearby repair support. Each dock costs 6,800 metal and 57,200 energy.

| Caldera Reach · 4 starts | Frostwake Strait · 6 | Vesper Sound · 8 |
|---|---|---|
| ![Caldera Reach](docs/media/caldera.png) | ![Frostwake Strait](docs/media/frostwake.png) | ![Vesper Sound](docs/media/vesper.png) |

Also included are Ashen Caldera (8 starts), Driftglass Sound (8) and Viridian Cross (10).

**Open Annihilation players** can [pick a standalone map](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/maps-oa-1.0) and [compare starts with other players](https://github.com/orgs/open-annihilation/discussions/103). The map files contain terrain only. All eight are included in Beta 1.3.

</details>

## Saves and feedback

Start a new match in Beta 1.3. Open old saves and replays in their original version. Profiles are separate under `%LOCALAPPDATA%\Tidefall\Beta13Public`, with `base` for Original TA, `sectors` for Tidefall and `drill` for practice. The download excludes the original game, upstream Reborn assets, Escalation and private add-ons.

[Report a problem](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new/choose) with your map, side, difficulty, game mode and steps. Remove names and personal paths. Please keep game archives and saves private.

[Engine source, build script and locked dependencies](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v0.2.0-beta.1.3/Tidefall-Beta-1.3-engine-source.zip) · [Launcher source](launch/Tidefall.cs) · [Notices](NOTICE.md). The engine source is a separate release asset. GitHub’s automatic source archives cover this repository only.

AI tools assisted with development, testing and writing. Total Annihilation belongs to its respective rights holders. Tidefall is independent of the original publisher and the TA Reborn team.
