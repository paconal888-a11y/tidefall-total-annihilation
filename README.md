# Tidefall for Total Annihilation

**2.8H12 Public Preview · Windows x64 · English and Korean**　[한국어](README.ko.md)

Your Brawlers can be over the enemy base while the tanks are still halfway there. In **Tidefall**, you can give tanks, gunships and a destroyer one target and time their opening shots.

[**Windows setup**](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v2.8.0-h12/Tidefall-Setup.exe) · [**Download for Windows**](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v2.8.0-h12/Tidefall-2.8H12-Windows-x64.zip) · [Install](#install) · [Release notes](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/v2.8.0-h12) · [Player discussion](https://github.com/paconal888-a11y/tidefall-total-annihilation/discussions/1)

[![On My Mark, Tidefall’s combined arms trailer](docs/media/trailer27.jpg)](https://paconal888-a11y.github.io/tidefall-total-annihilation/#gameplay)

[**Watch · On My Mark · 01:08**](https://paconal888-a11y.github.io/tidefall-total-annihilation/#gameplay) · [English and Korean subtitles](https://paconal888-a11y.github.io/tidefall-total-annihilation/#gameplay) · [MP4](https://paconal888-a11y.github.io/tidefall-total-annihilation/media/trailer27.mp4)

**Filmed in the H16 development build. Class titles and perks are not in the H12 download. The AI builds its base at 00:18. Scenes use arranged forces, full vision and unlimited resources. The ace faces damaged bombers.** Staged battles · Original music and radio dialogue added · Flashing lights.

A fighter ace can get 10% faster service at a repair pad. An engineer earns credit for getting damaged units back in the fight. Those class perks are being tested in H16.

Tidefall is an unofficial fork of [TA Reborn 1.1.4](https://github.com/Jared-woodruff/TA-Reborn/commit/6d6dbd7090e0b942404a3d80d385c602f05ea538). The 3D engine, free camera and ability to read your TA installation are the Reborn team’s work. Tidefall changes how you direct an attack, manage production and fight the AI. The optional roster adds 16 maps, two flagships and area shields.

## What to try in H12

- Time a push through **Kiln Pass**, fight for a landing in **Broken Halo**, or keep the factories running on **Anvil Zero**, a metal-rich 60 × 60 map. White Knives, Chromium Narrows, Night Tides, Saffron Delta and Switchyard round out the eight new maps.
- Follow enemy transports along the coast. The AI can switch beaches if it spots new defenses. It can also adjust production to replace a landing force’s losses.
- Use an advanced construction aircraft, Kbot or vehicle to put an ARM Aurora or CORE Umbra over your base. A dome absorbs 120,000 damage. Budget 3,000 energy per second, rising to 6,000 while it rebuilds. Torpedoes and strategic missiles pass through.
- Give Deus a clear line of fire. Its ion cannon charges for 7.5 seconds and holds one target for up to 5.5 seconds. Commander experience now helps construction and repairs. Start a fresh skirmish and keep your older build for old saves.


[![Tidefall 2.8H12 Breach drill. The attack lines of six units converge on a tower before reaching the fusion plant.](https://paconal888-a11y.github.io/tidefall-total-annihilation/media/breach-h12-en.png)](https://paconal888-a11y.github.io/tidefall-total-annihilation/#orders)

*Blackwater Divide · In-game screenshot from the 2.8H12 Breach drill. The red lines lead through the tower to the fusion plant.*

## Your first match

Open **Breach drill** in the launcher. Point at the enemy fusion plant on the right and hold **Shift + Alt + B** to see which defense your units will take out first. Release the keys and press **Alt + B** to attack. Restart the drill and try **Alt + G** on the same target. Watch which units make it back to their starting positions.

In a **single-player Tidefall skirmish**, left-click to select and right-click to give orders. Select at least two mobile combat units and point at a visible enemy for the first three tactics. Hold **Shift** with any shortcut to preview the plan.

| Order | What your units do |
| --- | --- |
| **Alt + J** · Joint strike | Slower units set out first. Faster units wait up to 20 seconds. Try the Joint strike drill to compare the first shots from land, sea and air. |
| **Alt + B** · Breach | Attack a nearby defense before the main target. With aircraft selected, anti-air defenses take priority. |
| **Alt + G** · Strike and return | Each unit moves back to its own starting point after the attack. A new order cancels the return. Obstacles and losses can interrupt it. |
| **Alt + E** · Escort | Select surface warships and aircraft, then point at a friendly surface combat ship. In open water, escorts spread ahead and to either side. Aircraft guard normally. |

Try **Copper Meridian** for a land offensive between the lakes or **Blackwater Divide** for a fight over the causeway. When a new threat appears, left-click a waiting unit in a factory queue to bring it to the front. Construction already in progress continues.

### A fight for the wreck

On **Caldera Reach**, take a construction ship or advanced constructor into deep water. Give the flagship yard room at both ends. ARM builds **Pelagos**, CORE builds **Deus**.

A penetrating hit can knock out the main weapon, propulsion, sensors or shield generator. A damaged drive still gives you 40% speed. Turn away, cover the retreat and repair the hull. If a component goes eight seconds without another hit, automatic repairs begin. It comes back online at 30% integrity.

A ship lost at sea can leave a wreck on the seabed. Send a constructor to reclaim it before the next salvo destroys it. A Deus wreck yields up to **9,600 metal** and Pelagos **8,900** before income modifiers or storage limits.

### Watch the opening shot again

In a recorded battle, press **−6s** to watch the last six seconds at quarter speed. Playback returns to the previous speed at the original point. Allow time for the battlefield to reload when rewinding.

## Install

**Did the 2.0 installer stop with a 404?** The upstream 1.1.4 ZIP is gone. Download the new helper below. It fetches the official 1.1.6 package and verifies both ZIPs. If you already have the official 1.1.4 folder, you can still select it in the H12 launcher after a manual install.

[ModDB · 2.8H12 · Windows + source](https://www.moddb.com/mods/tidefall/downloads/tidefall-28h12-windows-x64-and-engine-source)

You need Windows x64, .NET Framework 4.8, a GPU capable of running TA Reborn, and **Total Annihilation with its expansions**. Keep the original game, TA Reborn and Tidefall in separate folders. Tidefall does not require or bundle TA Escalation. These Windows binaries are unsigned.

Run [Windows setup](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v2.8.0-h12/Tidefall-Setup.exe) and select **Install**. Allow 2 GiB free space. The helper downloads Tidefall and TA Reborn, checks their SHA-256 hashes and extracts them into a new folder. To reuse existing ZIPs, place them beside the helper with their original names. Choose **Open folder**, run Tidefall.exe and continue from step 2 below.

[Setup hashes](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v2.8.0-h12/Setup-SHA256.txt) · [Setup source](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v2.8.0-h12/Tidefall-Setup-source.zip) · [Build instructions](setup/README.md)

### Manual installation

1. Extract the official [TA Reborn 1.1.6 Windows x64 ZIP](https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.6/TA-Reborn-1.1.6-windows-x64.zip) and [Tidefall 2.8H12](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v2.8.0-h12/Tidefall-2.8H12-Windows-x64.zip) into separate new folders. Keep both. [Check the release hashes](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v2.8.0-h12/SHA256SUMS.txt).
2. Open `Tidefall\launch\Tidefall.exe`. If needed, select the TA folder containing `totala1.hpi` and `totala2.hpi`, then the Reborn folder containing `ta-reborn.exe` and `assets`.
3. Select **Verify files**. Open a drill or choose **Tidefall → Skirmish → Open Skirmish**.

Start a new match. Use the original version for older saves and replays. The new profile lives under `%LOCALAPPDATA%\Tidefall\Public28H12`. Automatic resolution scaling adjusts the 3D battlefield during heavy action while keeping text and UI at window resolution.

On the first launch, shader compilation can take a few minutes. [Test coverage and known issues](H12-checks.md)

## LAN co-op

**Experimental. We have not verified a match across two physical PCs.** Use matching builds, game data and modes. The co-op preset pairs two players against two computer opponents. The four tactical shortcuts above are for single-player. [LAN guide](LAN.md) · [Report a two-PC session](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new?template=lan-test.yml)

## Earlier gameplay

Compare the Beta 1.3 Joint strike drill. [Approach plan](docs/media/joint-plan-en.png) · [First contact](docs/media/joint-contact-en.png)

[![A fleet engagement at Caldera Reach in Beta 1.1](docs/media/breakwater.jpg)](https://youtu.be/cXgJt7OKyD4)

[Breakwater · Beta 1.1 trailer](https://youtu.be/cXgJt7OKyD4) · [Screenshots from earlier builds](https://paconal888-a11y.github.io/tidefall-total-annihilation/#shots) · [Previous release guide](https://github.com/paconal888-a11y/tidefall-total-annihilation/blob/e3cb7ba83d655e4dd85c5e3a6d4d55d3fad81bf7/README.md) · [Earlier media credits](https://github.com/paconal888-a11y/tidefall-total-annihilation/blob/e3cb7ba83d655e4dd85c5e3a6d4d55d3fad81bf7/NOTICE.md)

**Flashing lights.** The trailer uses staged starting forces and camera moves, some accelerated construction or unlimited resources, and edited colour, music and effects.

## Saves and feedback

[First match](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new?template=first-game.yml) · [Report a bug](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues/new?template=playtest.md). Include the map, side, mode and steps. GitHub issues are public. Leave out names, addresses, private paths, logs and game archives.

[Modified engine source and build instructions](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v2.8.0-h12/Tidefall-2.8H12-engine-source.zip) · [Launcher source](launch/Tidefall.cs) · [GPL licence](LICENSE) · [Notices and credits](NOTICE.md). GitHub’s automatic source archive covers this repository only. Download the separate engine source ZIP to rebuild the game.

This is an unofficial fan project. Total Annihilation belongs to its rights holders. The original TA archives and upstream Reborn assets are supplied separately by their respective owners. AI tools assisted with development, testing and writing.

