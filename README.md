# LEGO Star Wars: The Quest for R2-D2

Play Three Melons’ original 2010 game through Flashpoint, or pick up the campaign across sessions in a standalone Windows port. Both editions use the English **1.7.3c** game content.

**[Download the installers](https://github.com/quiet-collectors/quest-r2d2/releases/latest)** · [Windows setup](#windows-setup) · [Flashpoint setup](#flashpoint-setup) · [Tested versions](#tested-versions)

| | Windows x64 | Flashpoint Infinity |
|---|---|---|
| Choose this for | Local saves and a quick start | The original Unity Web Player experience |
| Download | [Windows Setup · 80.8 MiB](https://github.com/quiet-collectors/quest-r2d2/releases/download/ver.0.17/QuestForR2D2-Windows-Setup.exe) | [Flashpoint Setup · 22.5 MiB](https://github.com/quiet-collectors/quest-r2d2/releases/download/ver.0.17/QuestForR2D2-Flashpoint-Setup.exe) |
| Launch | Open `QuestForR2D2.exe` | Select **Play** on the game's Flashpoint card |
| Progress | Wins, best scores and upgrades saved locally per character | Guest play through **Continue without saving** |
| Status | **The Windows port (ver. 0.17) is still in development** | Original game with a graphics fix for mission selection |

Both installers run on 64-bit Windows. Under **Assets**, choose one of the two files ending in **Setup.exe**. GitHub’s **Source code** archives are for developers.

**New in [Windows ver. 0.17](https://github.com/quiet-collectors/quest-r2d2/releases/tag/ver.0.17)** — pausing at the start of a fight now preserves the transition to battle music. The Master slider also controls the ship and planet ambience already playing in the room. Local saves and scoring are unchanged. Flashpoint users can keep their current installation.

## Windows setup

1. Download and run [QuestForR2D2-Windows-Setup.exe](https://github.com/quiet-collectors/quest-r2d2/releases/download/ver.0.17/QuestForR2D2-Windows-Setup.exe).
2. Keep the Desktop default or click **Browse** to choose a parent folder with about 225 MB free. Select **Install**.
3. Click **Open folder**, then double-click **QuestForR2D2.exe**. For later sessions, open the same executable inside the new `QuestForR2D2` folder. Keep `UnityPlayer.dll`, `MonoBleedingEdge` and `QuestForR2D2_Data` beside it.

The installer includes the game and its Unity runtime. You can play offline without Flashpoint, Unity Editor or a LEGO account. For manual extraction, use the [portable Windows ZIP](releases/windows/QuestForR2D2-Windows-x64.zip) and select **Extract All**.

### Keep your progress

Finish a mission and select **Next** on the results screen. After you restart, choose the same character to see completed missions and scores. The two editions have separate progress.

To back up the Windows campaign, close the game and paste this folder into File Explorer’s address bar.

```text
%USERPROFILE%\AppData\LocalLow\Quest R2D2 Restoration\The Quest for R2-D2
```

Copy `campaign.xml` and, if present, `campaign.xml.bak`. To update, install the new version into a different parent folder and start it under the same Windows account. Once you have checked your progress, you can remove the old game folder. [Save format and recovery](docs/LOCAL_CAMPAIGN.md)

## Flashpoint setup

This edition runs the original Unity Web Player inside Flashpoint’s own browser. The installer includes the original game data and a graphics fix for the gray screen that could appear when selecting a ship.

1. Install **Flashpoint Infinity 14.0.3 for Windows** in a writable folder such as `C:\Flashpoint`. Include **Unity** support. The initial Flashpoint installation requires an internet connection. [Official Flashpoint downloads](https://flashpointarchive.org/downloads)
2. Open Flashpoint once. In **Games**, search for **The Quest for R2-D2** and confirm the LEGO Star Wars entry appears. The setup includes the game pack, so you can leave the card unopened. Close all games, Flashpoint and Flashpoint Manager.
3. Run [QuestForR2D2-Flashpoint-Setup.exe](https://github.com/quiet-collectors/quest-r2d2/releases/download/ver.0.17/QuestForR2D2-Flashpoint-Setup.exe). Click **Browse** and choose the top-level Flashpoint folder. It contains `Data`, `FPSoftware`, `Launcher` and `version.txt`.
4. Select **Install**. Wait for **Installed and verified**, then close Setup. Reopen Flashpoint, find the same game and click **Play**.
5. At the login prompt, choose **Continue without saving**. This guest session works offline once the local files are in place. Use the Windows port if you want to resume after closing the game. [See the prompt](evidence/2026-12-11/baseline-b01/01-guest-error.png)

**To undo the fix**, close Flashpoint, reopen the same installer, select the same folder and click **Restore**. Setup restores the card’s original launch settings, archives its dedicated browser profile and keeps any previously downloaded game pack in place. Keep `FPSoftware\QuestR2D2-install` with Flashpoint for this purpose.

## Start your first mission

<img align="right" width="270" src="evidence/2026-12-11/stage2-board/player14-map.png" alt="The mission table with two available ships in color near the center">

1. Choose **Anakin** or **Asajj** and continue to the lobby.
2. Click the holographic table. Choose a ship in color without a padlock.
3. Read the mission briefing, then click **Start** in the bottom-right corner.
4. Choose **Continue** if the tutorial appears. Press **Z** to jump or **P** to pause.

[View the mission briefing](evidence/2026-12-11/cold-c03/card.png)

<br clear="right">

## If setup stops

| What you see | What to do |
|---|---|
| Windows Setup finds a different copy | Choose another parent folder. Setup checks an existing installation before reusing it. |
| A Unity DLL or the data folder is missing | Run Windows Setup in a fresh folder and open the executable from there. |
| Flashpoint reports missing or different components | Check `version.txt`. Run `Manager\FlashpointManager.exe` and install or repair Unity support, including Flashpoint Navigator and SecurePlayer. Close Manager and retry. [Flashpoint Manager help](https://flashpointarchive.org/datahub/Extended_FAQ) |
| Flashpoint Setup detects a custom launch command or an existing host | Keep the current files. Check the original installation method and its receipt before changing the card. [Earlier command-line installations](tools/graphics/PERSISTENT_INSTALL.md) |

## Tested versions

We tested Flashpoint on 11 December 2026 and the latest Windows build on 27 December 2026. Other hardware and Flashpoint distributions may behave differently.

| Component | Tested configuration |
|---|---|
| Test PC | Windows 11 x64 26H2, builds 26300.10251 (Flashpoint) and 26300.10253 (Windows port) · Intel Iris Xe, driver 31.0.101.4502 |
| Windows game | ver. 0.17 · Unity 6000.3.30f1 (`2fdaaa454674`) · x86-64 Mono · Direct3D 11 |
| Flashpoint | Infinity 14.0.3 “Kingfisher” · Launcher 14.0.3 · standard `Data\Games` folder and local proxy `127.0.0.1:22500` |
| Flashpoint host | SecurePlayer 2.2.5.0 · Flashpoint Navigator x86 52.9.2022.07.25 |
| Web Player | Unity Web Player 2.6.1f3, build 31223 · 32-bit loader and player DLLs 2.6.1.31223 |
| Graphics fix | [dgVoodoo2 2.87.6](https://github.com/dege-diosg/dgVoodoo2/releases/tag/2.87.6) · game-local x86 D3D9 → D3D11 feature level 11.0 |
| Setup tools | .NET Framework 4.8.1 · Flashpoint Setup uses Windows PowerShell 5.1 and includes Python 3.13.7 x64 |
| Microsoft runtime components on the test PC | Visual C++ Redistributable 14.50.35719.00 (x86 and x64) · [Flashpoint prerequisites](https://flashpointarchive.org/downloads) |

**Flashpoint** passed three cold launches, including one after restoring and reinstalling the fix. In a disconnected session, the player completed mission 1, returned to the lobby and entered mission 2. [Offline playthrough](evidence/2026-12-11/offline-acceptance/assessment.json)

**Windows ver. 0.17** passed [pause and volume checks](docs/AUDIO_PAUSE.md) in isolated game copies. We checked the battle theme before and after a pause, both ambient loops at three volume settings, restarting a mission and returning to the lobby. Both [watching and skipping the intro](evidence/2026-12-27/windows-017/intro.json) led to the lobby. An automated [mission 1 test](evidence/2026-12-27/windows-017/mission1-save-reload.json) read the same score after restart. A [copy of an earlier campaign](evidence/2026-12-27/windows-017/profile-update.json) retained two wins and opened mission 3. A full campaign playthrough is still pending.

## Project files

Three Melons developed the original game and LEGO published it. This repository contains the Flashpoint repair and an independently recovered Unity project. Developers cloning the repository need Git LFS for the original archives and portable build.

[Editable Unity project](unity-project) · [Build the Windows port](docs/MODERN_WINDOWS.md) · [Build the installers](tools/release/README.md) · [Test history](docs/STATUS.md)
