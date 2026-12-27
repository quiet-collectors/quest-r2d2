## Windows ver. 0.22

**Keep your best medal when you replay a mission.** You can beat your points record without losing gold. A better medal counts even if you score fewer points. Defeat can still set a points record, but it cannot change the medal. Earlier saves work as they are. If a previous version already replaced a medal, you can earn it again.

- **Combat.** Enemies killed by BERSERKER or a fall count toward the mission objective. Saber reflection follows the angle of the attack.
- **Healing.** Damage and REHEAL stick while charging. A droid leaving the station no longer interrupts healing, and the last tick only uses the remaining charge.
- **Pause and sound.** Reopening the code panel keeps the new input. Menu clicks no longer steal paused effects. Effects keep their relative volumes and the ship selection sound plays again.
- **Results.** Percentages match medal thresholds. Earning the sixth or thirteenth gold on a replay can trigger a promotion message.
- **After all 15 missions.** Click the blueprint on the character screen to view that hero's campaign record. This offline summary replaces the missing web link.

- **Moving from an older version that saved in Windows?** Close the old game and install into a new folder. Start the new game under the same Windows user. If Saves has no campaign, the game copies valid files from LocalLow and leaves the originals intact.
- **Already have a portable campaign?** Copy your Saves folder beside the new executable before first launch. Back up existing files first. A portable campaign takes precedence over local Windows progress. Separate copies do not sync.
- **Check the move.** Select your usual character and verify the completed missions before removing your old copy.

[Russian transfer guide (PDF)](https://github.com/quiet-collectors/quest-r2d2/blob/ver.0.22/output/pdf/Quest-R2D2-Portable-Saves-RU.pdf)

## Choose one installer

**[Windows x64 · 80.8 MiB](https://github.com/quiet-collectors/quest-r2d2/releases/download/ver.0.22/QuestForR2D2-Windows-Setup.exe)** — the easiest way to play and keep your progress. **The Windows port is still in development.**

1. Run Windows Setup. Keep the Desktop default or choose a writable parent folder and click **Install**.
2. Select **Open folder** and double-click **QuestForR2D2.exe**. Keep the whole folder together.
3. On your next visit, choose the same character to resume the local campaign.

**[Flashpoint · 22.5 MiB](https://github.com/quiet-collectors/quest-r2d2/releases/download/ver.0.22/QuestForR2D2-Flashpoint-Setup.exe)** — the original Unity Web Player game with the mission-selection graphics fix. This installer is unchanged from ver. 0.14. If it is already installed, you can keep using it.

1. Install [Flashpoint Infinity 14.0.3 for Windows](https://flashpointarchive.org/downloads) with Unity support. Open it once, find **The Quest for R2-D2** and close all Flashpoint windows.
2. Run Flashpoint Setup. Choose the folder containing `Data`, `FPSoftware` and `Launcher`, then click **Install**. The game pack is included.
3. Reopen Flashpoint, select **Play** on the game card and choose **Continue without saving** at the login prompt. To undo the change, close Flashpoint and use **Restore** in the same installer.

Both installers run on 64-bit Windows. In either edition, choose a character, select the lobby table, click an unlocked ship and press **Start** on the mission briefing.

[Full installation guide, migration instructions and tested versions](https://github.com/quiet-collectors/quest-r2d2/blob/ver.0.22/README.md) · [Windows checks](https://github.com/quiet-collectors/quest-r2d2/blob/ver.0.22/docs/WINDOWS_022.md)

<details>
<summary>Verify your download with SHA-256</summary>

```text
f11486493342c3a556f2633e2e6d6aa883620276a8fa7c6822e28caaf3cd7a84  QuestForR2D2-Windows-Setup.exe
72ab9f2d89f3d0f71b0beaef7739d2302fc7287b2413efed19ef37e7e6117af2  QuestForR2D2-Flashpoint-Setup.exe
```

</details>

The two **Setup.exe** files under **Assets** are ready to use. GitHub adds the **Source code** archives automatically for developers.
