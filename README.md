# Tidefall 3.1.0 for Total Annihilation

**Windows x64 · English and Korean**　[한국어](README.ko.md) · [Project page](https://paconal888-a11y.github.io/tidefall-total-annihilation/) · [ModDB](https://www.moddb.com/mods/tidefall)

[**Download Tidefall 3.1 for Windows**](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v3.1.0/Tidefall-3.1-Windows-x64.zip) · [Install](#install) · [Release notes](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/v3.1.0) · [SHA-256](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v3.1.0/SHA256SUMS.txt)

Tidefall brings your copy of **Total Annihilation** into a 3D skirmish with a free camera. Keep the original units and maps or add Tidefall’s maps, flagships and area shields. The [TA Reborn team](https://github.com/Jared-woodruff/TA-Reborn) built the 3D engine and the tools that read your game data. Tidefall is an independent fork with its own combat rules, orders and skirmish AI.

## Fighting a landing in 3.1

The first transport has reached the beach. Before you send every tank to meet it, look offshore for escorts and check the air approaches.

- **Fire support.** AI landing forces under fire can call on nearby ships and available aircraft.
- **Beyond the beach.** Hover transports look for a landing where their passengers can move inland. After a local fight, surviving troops can resume their advance on a scouted factory or power plant.
- **Reinforcements.** The AI checks factory exits and routes to open water before placing buildings. The engine also reuses more of the work needed to route large groups.

The public map and unit roster is unchanged from 3.0. The download excludes private mods and saved games.

## Battle controls

A heavy tank can still have plenty of hull left when its gun falls silent. Check what took the hit before you send it back in.

- **Face the threat.** On eligible heavy units, the direction of a hit affects how much damage gets through. Watch for disabled weapons, sensors and drives. Pull a damaged unit out of the line for repairs.
- **Time the shot.** ARM favors firing on the move. CORE favors firing from a standstill. Select a unit and press **F1** to check whether its bonus is active.
- **Look below the surface.** On maps with water, press **Ctrl + Shift + U** to switch to the seabed view and again to return. Normal detection rules still apply.

[![Breach drill in the 3.0 public release with the Korean interface](docs/media/breach-30-ko.png)](#your-first-attack)

*Earlier screenshot · Breach drill · Tidefall 3.0 with TA Reborn 1.1.6 assets and the Korean interface.*

## Install

You need Windows x64, .NET Framework 4.8, graphics hardware that runs TA Reborn, and your own copy of **Total Annihilation with both expansions**. Keep three separate folders. You can leave any existing Escalation installation untouched.

1. Install TA with The Core Contingency and Battle Tactics. If prompted later, select the folder with `totala1.hpi` and `totala2.hpi`.
2. Extract [official TA Reborn 1.1.6 for Windows](https://github.com/Jared-woodruff/TA-Reborn/releases/download/v1.1.6/TA-Reborn-1.1.6-windows-x64.zip) into its own folder. Keep the folder with `ta-reborn.exe` and `assets`. An existing official 1.1.4 installation also works.
3. Extract [Tidefall-3.1-Windows-x64.zip](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v3.1.0/Tidefall-3.1-Windows-x64.zip) into a new writable folder. Run `Tidefall\launch\Tidefall.exe`. Select the two folders above if prompted.
4. Choose **Verify files**, pick a mode and open **Skirmish**. The first run can take several minutes while the graphics driver prepares shaders.

This community build is unsigned. It runs without administrator access. The older **Tidefall-Setup.exe** installs a previous release only. Use the ZIP above for 3.1.

| Launcher mode | Units and maps | Combat rules |
| --- | --- | --- |
| **TA units** | Original TA roster and maps | Tidefall 3.1 |
| **Tidefall** | Adds 16 maps, two flagships, two docks and two area shields | Tidefall 3.1 |
| **Original TA** | Original TA roster and maps | No Tidefall mods enabled, running on the same engine |

Start a new match. Each mode has its own profile under `%LOCALAPPDATA%\Tidefall\Public31`. Keep earlier versions to open their own saves and replays. [3.0 release archive](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/tag/v3.0.0)

## Your first attack

Open **Breach drill**. Select the mobile combat units and point at the enemy fusion plant on the right. Hold **Shift + Alt + B** to preview which defense stands in your way. Press **Alt + B** to clear the tower first. Restart and try **Alt + G** on the same plant to compare the return trip.

In a single-player **Tidefall** skirmish, left-click to select and right-click to give orders. Hold **Shift** with any shortcut below to preview the plan.

| Order | What to try |
| --- | --- |
| **Alt + J** · Joint strike | Send tanks, gunships and a destroyer at one target. The slower units set off first. Try the Joint strike drill. |
| **Alt + B** · Breach | Clear a nearby defense before attacking the target. Aircraft prioritize anti-air threats. |
| **Alt + G** · Strike and return | Send the survivors back to their starting positions after the attack. A new order cancels the return. |
| **Alt + E** · Escort | Select ships and aircraft, then point at a friendly surface warship. |

### Choose a battlefield

Take the land route through **Kiln Pass**, contest the lagoon by sea and air on **Broken Halo**, or try **Anvil Zero** for a metal-rich 60 × 60 battle. Watch where the AI lands its transports when you fortify the beach. In a factory queue, left-click a waiting unit to move it to the front without interrupting the current build.

In Tidefall mode, an advanced construction aircraft, Kbot or vehicle can build an area shield on land or a flagship dock in deep water. Construction ships can also build docks. ARM fields **Pelagos** and **Aurora**. CORE fields **Deus** and **Umbra**. A full dome absorbs 120,000 damage. Allow 3,000 energy per second for upkeep and 6,000 during reconstruction. Underwater weapons and strategic missiles pass through it.

## Testing and feedback

We tested the 3.1 simulation and pathfinding offline without launching the game. The visuals, sound and live frame rate remain unverified. **LAN is experimental.** We have not tested a match across two physical PCs. Use matching builds, data, maps and settings. For co-op, choose a map with at least four starts.

[Report an issue](https://github.com/paconal888-a11y/tidefall-total-annihilation/issues) · [Player discussion](https://github.com/paconal888-a11y/tidefall-total-annihilation/discussions/1). Include the map, side, mode, language and steps to reproduce. Keep personal paths, logs and game files out of public posts.

## Earlier footage

[![On My Mark, filmed in an earlier development build](docs/media/trailer27.jpg)](https://youtu.be/4ypNZr_lU6g)

[On My Mark · 1:08](https://youtu.be/4ypNZr_lU6g) was filmed in the H16 development build. The scenes use arranged forces, full vision and unlimited resources. The ace faces damaged bombers. Music and radio dialogue were added. **Flashing lights.** [Breakwater · Beta 1.1](https://youtu.be/cXgJt7OKyD4) · [Archived 2.8H12 guide](https://github.com/paconal888-a11y/tidefall-total-annihilation/blob/6e9d84c7c1aa2e3b8947105105adbaa55f628360/README.md)

## Source and credits

[Engine source and build guide](https://github.com/paconal888-a11y/tidefall-total-annihilation/releases/download/v3.1.0/Tidefall-3.1-engine-source.zip) · [Licence](LICENSE) · [Notices](NOTICE.md)

The separate engine ZIP contains the corresponding source and locked dependencies. The Windows ZIP includes the launcher source under `Tidefall\launch`. GitHub’s automatic source archives contain this repository only.

This is an unofficial fan project. TA archives, official Reborn assets and Escalation are distributed separately by their respective owners. AI tools assisted with development, testing and writing.
