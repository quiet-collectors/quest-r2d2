# Status — 2026-12-28

## Windows ver. 0.22

[Release ver. 0.22](https://github.com/quiet-collectors/quest-r2d2/releases/tag/ver.0.22) addresses all 14 findings from the ver. 0.21 Windows audit. See [the changes, design decisions and automated checks](WINDOWS_022.md). The web reward links were missing in the archived launcher. The Windows completion icon now shows an offline record. Flashpoint is unchanged. [Installer hashes](../evidence/2026-12-28/windows-022/downloads.json)

## Windows ver. 0.21

[Release ver. 0.21](https://github.com/quiet-collectors/quest-r2d2/releases/tag/ver.0.21) addresses the remaining rank issue from the [follow-up audit](#follow-up-audit-of-the-released-windows-game). Winning mission 1 gives APPRENTICE. Existing wins count without a replay. The [rank checks](APPRENTICE.md) compare the original and both Windows releases, exercise a win and cold reload, and check an earlier campaign before and after transfer. [Download verification](../evidence/2026-12-27/windows-021/downloads.json) covers the new Windows setup and unchanged Flashpoint setup.

## Windows ver. 0.20

[Release ver. 0.20](https://github.com/quiet-collectors/quest-r2d2/releases/tag/ver.0.20) moves Windows campaign storage to `Saves` next to the executable. On first use without a portable campaign it copies valid files from LocalLow and preserves the originals. [Transfer checks](WINDOWS_020.md) cover old saves, a conflicting destination profile, independent installations, corruption and a new victory after a restart. The [Russian transfer guide](../output/pdf/Quest-R2D2-Portable-Saves-RU.pdf) covers both upgrade paths. [Downloaded installer tests](../evidence/2026-12-27/windows-020/downloaded-setup.json) include repeat installation with existing saves. The Flashpoint installer is unchanged.

## Windows ver. 0.19

[Release ver. 0.19](https://github.com/quiet-collectors/quest-r2d2/releases/tag/ver.0.19) addresses items 1–6 and 8 in the [follow-up audit](#follow-up-audit-of-the-released-windows-game). See [results and reproduction commands](WINDOWS_019.md). Two simultaneous launches can no longer load the same campaign in this version. Strong droids keep their configured health, ally losses give no enemy credit, and a pause discards pending combo input. P resumes play after code entry closes. REHEAL reports its limit. The map counts missions won by the selected hero. The rank in item 7 and the separate ×3 label are untouched.

The [Russian save guide](../output/pdf/Quest-R2D2-Saves-RU.pdf) explains the local files, test limits and transfer procedure. The Windows profile path and XML schema have not changed. [Install checks](../evidence/2026-12-27/windows-019/downloaded-setup.json) cover both a repeat install and a different existing copy. [GitHub asset hashes](../evidence/2026-12-27/windows-019/downloads.json) cover Windows and the unchanged Flashpoint setup.

## Windows ver. 0.18

[Release ver. 0.18](https://github.com/quiet-collectors/quest-r2d2/releases/tag/ver.0.18) keeps the time bonus at zero after 20 minutes. This Windows-only change preserves existing best scores. The [comparison](TIME_BONUS.md) covers 3,611 elapsed times and two automated wins with simulated elapsed time. The previous build saved 847 points. Both the new build and an installed copy saved and reloaded 855.

A [normal win](../evidence/2026-12-27/windows-018/mission1-save-reload.json) retained 1,944 points. A [previous campaign copy](../evidence/2026-12-27/windows-018/profile-update.json) opened mission 3. Additional checks covered [both intro paths](../evidence/2026-12-27/windows-018/intro.json), [four heroes](../evidence/2026-12-27/windows-018/facing.json), [debris cleanup](../evidence/2026-12-27/windows-018/breakables.json) and [combat music and ambience](../evidence/2026-12-27/windows-018/audio.json).

[Both GitHub downloads](../evidence/2026-12-27/windows-018/downloads.json) matched their local hashes. [Downloaded Windows Setup](../evidence/2026-12-27/windows-018/downloaded-setup.json) verified 218 installed files and preserved a different copy. The Flashpoint game and installer are unchanged.

### Follow-up audit of the released Windows game

The [new Russian report](../output/pdf/Quest-R2D2-Windows-018-Audit-RU.pdf) records eight observations in isolated copies of ver. 0.18. The [test setup](../evidence/2026-12-27/windows-018-audit/scope.json) used automated interactions. The [room survey](../evidence/2026-12-27/windows-018-audit/routes.json) loaded 43 entries per faction across 22 scenes. This does not cover a full manual campaign. No gameplay changes were made.

- [Overlapping sessions](../evidence/2026-12-27/windows-018-audit/sessions.json) replaced 8,844 points and gold with 1,944 and bronze. Closing the first copy before launching the second preserved the best result in a separate control pair. The same tests recorded an unreachable APPRENTICE rank.
- [Damage](../evidence/2026-12-27/windows-018-audit/damage.json) exceeded the requested 20 on 33 of 191 hostile NPCs. All 33 started above 100 HP. [An allied casualty in mission 3](../evidence/2026-12-27/windows-018-audit/mission3.json) changed completion from 0% to 3% with all 17 hostiles alive. Both matched runs scored 1,937.
- [Pause and code entry](../evidence/2026-12-27/windows-018-audit/pause.json) reproduced a buffered dash during an interrupted attack, a blocked P key after code entry and a fourth REHEAL confirmation with no healing. [Map and menu checks](../evidence/2026-12-27/windows-018-audit/interface.json) captured a static seven-day round display in the local campaign.

## Windows ver. 0.17

[Release ver. 0.17](https://github.com/quiet-collectors/quest-r2d2/releases/tag/ver.0.17) preserves pending music across pause. The Master slider now updates both ambient loops without restarting them. The [audio checks](AUDIO_PAUSE.md) cover mute during the transition, pause in the middle of a track and leaving the room during both combat and objective fades. The [scoring script](../evidence/2026-12-27/windows-017/source-build-parity.json) is byte-identical to ver. 0.16.

The standalone tests covered [both intro paths](../evidence/2026-12-27/windows-017/intro.json), [four heroes](../evidence/2026-12-27/windows-017/facing.json), [dash damage](../evidence/2026-12-27/windows-017/dash.json) and [1,408 breakages](../evidence/2026-12-27/windows-017/breakables.json). [Mission 1](../evidence/2026-12-27/windows-017/mission1-save-reload.json) returned to the map and reloaded 1,944 points. A [private profile](../evidence/2026-12-27/windows-017/profile-update.json) retained both wins and started mission 3. These automated tests do not cover an entire manual campaign.

[Both GitHub downloads](../evidence/2026-12-27/windows-017/downloads.json) matched their local hashes. [Downloaded Windows Setup](../evidence/2026-12-27/windows-017/downloaded-setup.json) verified all 218 files in an isolated folder. Flashpoint Setup is unchanged.

## Windows ver. 0.16

[Release ver. 0.16](https://github.com/quiet-collectors/quest-r2d2/releases/tag/ver.0.16) fixes the backwards run after a dash interrupts the spinning finisher. The residual angle fell from 162.424° to zero. The dash still hit a droid and depleted its energy. Bricks now fade on the detached effect even when its owner disappears. Each of three post-change sweeps found zero persistent effects among 1,408, down from 14. [Side-by-side frames, scope and reproduction](COMBAT_AND_DEBRIS.md)

In private player copies, [mission 1](../evidence/2026-12-27/windows/mission1-save-reload.json) returned to the map and reloaded 1,944 points, an [existing campaign](../evidence/2026-12-27/windows/profile-update.json) entered mission 3, and [both intro paths](../evidence/2026-12-27/windows/intro.json) reached the lobby. [Both downloads](../evidence/2026-12-27/windows/downloads.json) matched. The [downloaded Windows installer](../evidence/2026-12-27/windows/downloaded-setup.json) verified all 218 files. Flashpoint is unchanged.

The [Russian report](../output/pdf/Quest-R2D2-Additional-Findings-RU.pdf) records a pending combat cue lost across pause, a running ambient loop at zero master volume and negative time points after the displayed timer reaches zero. The intended scoring rule is unclear. The audio observations were subsequently fixed in ver. 0.17. Windows ver. 0.18 subsequently changed the time bonus at the player’s request. Full manual campaign coverage and comparison of the two gameplay issues in Flashpoint remain open.

## Windows ver. 0.15

[Release ver. 0.15](https://github.com/quiet-collectors/quest-r2d2/releases/tag/ver.0.15) fixes the early appearance of Anakin and Asajj. The texture's default-size calculation used to undo the zero starting scale. [Frame comparisons](OPENING_SEQUENCE.md) show the original 0.75-second entrance, a clean opening and a working skip in both 960 × 600 and 1920 × 1080 windows. The generator reproduced all 932 generated files. The [installed game](../evidence/2026-12-16/windows/window.json) reached Asajj's second mission via character select, the table, the ship and **Start**.

The [mission 1 test](../evidence/2026-12-16/windows/mission1-save-reload.json) drove the objective handlers, returned to the grid and recovered the same score after restart. A [private campaign copy](../evidence/2026-12-16/windows/profile-update.json) retained two earlier wins and entered mission 3. The live campaign remained byte-identical. Full campaign coverage is still pending.

[Windows Setup](../evidence/2026-12-16/windows/windows-setup.json) passed first installation, repeat verification of all 218 files and preservation of a different copy. The Flashpoint installer is unchanged. [Both asset downloads](../evidence/2026-12-16/windows/downloads.json) matched their local SHA-256 values.

## Windows and Flashpoint installers in ver. 0.14

The 12 December Windows installer identifies the game as **The Quest for R2-D2 (ver. 0.14)**. The title, first installation and repeat installation use the same label from the release manifest. Both runs verified all 218 game files against the existing Windows distribution. [ver. 0.14 Windows Setup checks](../evidence/2026-12-12/windows-setup.json)

[Release ver. 0.14](https://github.com/quiet-collectors/quest-r2d2/releases/tag/ver.0.14) pairs the Windows port (ver. 0.14, in development) with a separate Flashpoint Infinity 14.0.3 installer. Both downloaded assets matched their tested SHA-256 values. The Windows installation matched all 218 portable files. A second run verified them and a different existing copy was preserved. The Flashpoint installer passed install, repeat install and restore in isolated databases for a downloaded and an uncached game. It refused a custom command. These tests cover installation on the test PC. The gameplay runs below cover the original repair and ver. 0.14 separately. [11 December setup verification](../evidence/2026-12-11/installers/verification.json)

**Stage 1 accepted on 11 December 2026.** All three cold launches of the installed graphics repair passed ship selection → mission card → Start → playable level. C01 covered Asajj/mission 2, C02 and C03 covered Anakin/mission 1, and C03 followed live rollback and clean reinstallation. In the final offline run the player won mission 1, returned to the lobby and entered mission 2. The original Flashpoint game now serves as the Stage 2 reference.

## Modern Windows port

The user completed Anakin's first two missions offline in ver. 0.11, scoring 12,324 and 12,878. Both wins were visible after relaunch and the campaign XML stayed byte-identical across the two processes. The acceptance kit recorded 37 and 3 network samples respectively, each with zero active physical adapters and no Flashpoint listeners. [User playthrough](../evidence/2026-12-11/player12/user-playthrough.json)

**Windows ver. 0.14** restores the blue grid beneath the planet map, a single projected player shadow, the original flying bricks after a computer breaks, and music when an enemy enters combat. The unmodified release GUI reached Anakin's map, opened the briefing, started mission 1 and paused in the room. A private copy of the user's campaign loaded both prior wins and opened mission 3. An independent mission 1 test won, used Next to return to the grid, and reloaded 1,941 points in a fresh process. [Release GUI](../evidence/2026-12-11/player14/playable-window.json) · [Map and briefing](HOLOGRAPHIC_MAP.md) · [Shadow measurement](../evidence/2026-12-11/player14/shadow-measurement.json) · [Brick motion](../evidence/2026-12-11/player14/debris.json) · [Combat mix](../evidence/2026-12-11/player14/combat-music.json) · [Existing campaign](../evidence/2026-12-11/player14/profile-update.json) · [Save and reload](../evidence/2026-12-11/player14/mission1-save-reload.json)

A separate route test covered all 15 missions for each faction, all four characters and 86 room starts. All 30 processes completed with zero recorded managed exceptions. The driver selected missions and invoked the original next-room transition, then sampled 2.5 seconds of active-room play. Manual completion of every objective remains unverified. [Coverage and limits](../evidence/2026-12-11/player14/routes/summary.json)

**Earlier ver. 0.11 GUI check.** Anakin used the game's `WINNOW` command, won with 1,933 points, returned to the grid and started mission 2. After process exit the briefing still showed 1,933 and a bronze award. The earlier capture ran with a physical adapter up. The subsequent disconnected user playthrough is recorded above. [GUI record](../evidence/2026-12-11/stage2-player/player11-gui-two-process.json)

The final 33,773-file editable source archive built successfully with a fresh Unity 6000.3.30f1 import. The rebuilt executable and all 27 packed scenes matched ver. 0.11 byte-for-byte. All 4,130 source-tagged objects matched in the new build. An instrumented copy of the clean player reached the mission 1 objective, won with 1,944, returned to the grid through Next and read the same winning score after process exit. [Clean build comparison](../evidence/2026-12-11/clean-source-zip/verified.json) · [Two-process test of the clean build](../evidence/2026-12-11/stage2-player/clean-source-objective-save-reload.json) · [Editor build instructions](MODERN_WINDOWS.md#build-from-the-source-zip)

### Earlier Windows checkpoints

A separate isolated Windows player visited 86 configured side/room variants, covering all four characters and all 22 rooms. The diagnostic compared all 30 terminal mission objectives and their source mappings. The driver selected rooms directly. Manual completion of each campaign mission remains outside that test. [Mission matrix and test method](MISSION_MATRIX.md)

The modern Windows port has recovered its 27-scene build list, 84 decodable audio clips and gameplay code. Compiling the two runtime assemblies and the build script against the official Unity 6000.3.30f1 libraries succeeded. Local profile and callback tests persisted progress across processes. Results for stage 2 are recorded in [the Windows project notes](MODERN_WINDOWS.md).

The complete editable scene and resource set, the conversion tools and static checks were published to `main` in `4f62bb8`. A separate remote lookup confirmed the full commit. On the user's machine the licensed Unity Editor subsequently compiled and loaded the game, UnityScript-derived and editor assemblies. The asset audit resolved 1,012,737 local and cross-file references. The 196 originally unbound script components are listed in the [recovery manifest](../manifests/recovery/original-unbound-components.json).

The first licensed Win64 player build stopped when Unity loaded a retired native `GUILayer` from the preloader scene. The recovery step removed six such camera components and their six local references across five scenes. The next build passed the preloader, splash and lobby scene loading and reported a texture-read error in `screen_interference`. The updated static audit resolved 815,960 local references and 196,765 external references. The game and runtime verification logs belong to the subsequent player tests.

The licensed editor produced the first Windows x64 Mono player (`standalone-test-03`) and exited with code 0. On Intel Iris Xe using Direct3D 11, the running game displayed its original title logo and the opening scroll after a click. Its own log recorded `Load Splash` and `Get Grid Status`. This run also reported missing bitmap-font faces and exceptions in two animation scripts. The source now provides CPU-readable pixels for the interference tile and converts 76 legacy block-compressed textures, verifying all 96 mip levels. Mission play and campaign reload remain open at this checkpoint. [First player startup](../evidence/2026-12-11/stage2-editor/first-player-startup.json)

A subsequent standalone run reached the character-selection screen. A diagnostic ray aimed at Anakin returned no hit, so character selection and entry into the lobby still require verification. The source now renders the 17 original bitmap-font atlases with their 4,392 glyph metrics and 1,458 kerning pairs, sets the legacy animation flag on 100 clips and resolves selection shadows through their local renderers. These changes passed the source and compile checks. [Character-selection capture](../evidence/2026-12-11/stage2-player/build03-character-selection.png) · [Font recovery](BITMAP_FONTS.md)

A scene comparison with original serialized data identified 17,713 colliders disabled by the exporter. The converter restores 6,068 mesh, 11,626 box and 19 sphere collider records across 33 scenes and prefabs. A controlled seven-frame picker test verifies press, drag and release handling, including press and release in the same frame and a release on a miss. The source also tints bitmap text using the recovered Alpha8 pixels. The standalone acceptance kit records a pair of real player processes, logs and before/after profile snapshots. [Collider manifest](../manifests/recovery/legacy-colliders.json) · [Atlas verification](BITMAP_FONTS.md) · [Two-session test](../tools/acceptance-standalone/README.md)

Windows ver. 0.7 advanced from character selection through the lobby map and mission card to Start. Its packed scenes had reassigned all 4,130 originally named tags. The first room appeared as NPC and the room bootstrap expected RoomRoot. The tag converter now removes five empty slots before Unity repacks the project. Windows ver. 0.9 matches all 4,130 source assignments across 27 packed scenes, including RoomRoot on the first room. Gameplay acceptance of this Windows candidate is still in progress. [ver. 0.7 comparison](../evidence/2026-12-11/stage2-player/build07-packed-tags.json) · [ver. 0.9 comparison](../evidence/2026-12-11/stage2-player/build09-packed-tags.json)

The normal ver. 0.9 GUI route reached mission 1 with Anakin. The player displayed the tutorial prompt and responded to walking, jumping and pause. The captured lobby run also exposed a separate mesh-combination error involving legacy triangle strips. Campaign victory, return to the lobby and progress after a full restart still require confirmation on the standalone release. [Playable mission](../evidence/2026-12-11/stage2-player/build09-playable-mission1.png) · [Jump](../evidence/2026-12-11/stage2-player/build09-jump.png) · [Pause](../evidence/2026-12-11/stage2-player/build09-pause.png)

Windows ver. 0.10 changes the lobby mesh combiner to size its triangle array from the actual expanded indices. An isolated Unity 6000.3.30f1 player combined two instances of the original `floor_x2` mesh and returned all 50 expected vertices and 192 indices. The Windows ZIP includes the four acceptance-kit files and the 214 files from the clean Win64 build. [Reproduction and corrected result](../evidence/2026-12-11/stage2-player/lobby-mesh-combine.json) · [Windows candidate](../releases/windows/README.md)

Windows ver. 0.10 verified a real two-process score save for Asajj on mission 2. She collected four crystals on the HUD. The game's own `LOSENOW` ended the attempt with Mission Failed and score 60. After returning to the lobby, closing the process and relaunching, the mission card displayed “YOUR BEST SCORE 60”. The byte-identical XML records character ID 2, level ID 1, `won=0`, `scr=60` and `ic=2`. A separate instrumented Unity player persisted and reloaded an Anakin mission 1 win with score 1,944. Its synthetic inputs and limitations are recorded with that test. [Result](../evidence/2026-12-11/stage2-player/build10-asajj-result-60.png) · [Cold score read](../evidence/2026-12-11/stage2-player/build10-asajj-cold-read-60.png) · [Instrumented win](../evidence/2026-12-11/stage2-player/player09-objective-save-reload.json)

## Flashpoint baseline reproduction

On the user's Windows machine, the original game was launched through Flashpoint 14.0.3 Infinity. Anakin → continue → lobby table → map → mission 1 ship reproduced the gray screen before the briefing or Start button.

- Ship click: 2026-12-11 14:17:16.968 Europe/Moscow (11:17:16.968 UTC).
- Windows Application Error 1000: 14:17:17.907, plugin-container.exe, exception `0xc0000005`, `mono-1-vc.dll + 0xf2b3`.
- Gray screen observed and captured at 14:17:30.162.
- An earlier user run at 13:12:42 crashed at the same module offset. T02 subsequently identified the initiating graphics fault.
- The backend error appeared before character selection and was bypassed using the game's Continue without saving button. Its relationship to the crash remains unproven.

## Verified inputs and environment

All three supplied ZIPs match the supplied SHA-256 manifest and pass ZIP CRC checks. Actual proxy responses for Launcher.html, config.xml, trivia.xml, text.png and the original unity3d match the source hashes; response headers identify ZIP serving. The real loaded loader/player/mono paths are under `D:\Flashpoint\FPSoftware\BrowserPlugins\UnityWebPlayer\Unity3d2.x`, with expected hashes. No runtime substitution was made.

## Runtime observation: T01

Trace01 was installed through the verified override mechanism. Both HTTP responses match the receipt, and the Unity log confirms `quest-r2d2-trace01.unity3d` and `[R2D2:trace01]` execution. Loaded runtime hashes remain original. Anakin → mission 1 ship at 14:36:56.959 MSK crashed at 14:36:57.782 with the same Mono offset and AV as B01.

`selectLevel`, `goToSection(8)`, camera setup and the synchronous `showSection` scheduling returned. There is **no ENTER marker for either GuiLevelSelected.Show overload**. The crash is before the registered Show entry marker, not a demonstrated failure inside reset. The browser displayed “The Unity Player plugin has crashed.” See `evidence/2026-12-11/trace01-runtime`.

## Runtime observation: T02

The first-chance debugger found a native null read in **SysWOW64/dxilconv.dll+0x34855**, 0.296 seconds after the ship click (14:40:49.613 → 14:40:49.909 MSK). Its frame chain runs through D3D12Core → d3d9on12 → d3d9. This precedes the 0.5-second scheduled mission-card callback. The previous Mono crash is plausibly secondary exception reporting, not established faulty game logic. The backend remains unchanged. See `evidence/2026-12-11/t02-native/T02_NATIVE_FINDINGS.md`. Raw memory/dump stays local.

Three native stack frames identify the same 876-byte pixel shader as the converter input. Its texture multiplication and the associated vertex program match the original `Glass` shader. The exact material instance and reason for the converter's null read remain inferences. See `evidence/2026-12-11/t02-shader/README.md`.

## Runtime observation: T03

The isolated app-local dgVoodoo 2.87.6 x86 D3D9 → D3D11 FL11.0 host passed the previously crashing transition. Ship click14:53:03.295 MSK; mission1 card/Start visible14:53:11.135. Start14:53:23.380 loaded the level; Anakin reacted to jump and pause input. Loaded-module inspection confirms the pinned local wrapper, D3D11 and unchanged Unity hashes; d3d9on12/dxilconv/D3D12 were absent. The Unity log confirms the dgVoodoo renderer and all Show/Start/OnLevelStart markers. The getURLs backend error remains, so fixing it was not required for this successful transition.

This is **one positive diagnostic run**, not acceptance. It uses trace01 and a fresh isolated browser profile. A managed WigDisabler.checkTexture/OnEnable NullReference occurs during level initialization without preventing play; origin/impact remains unresolved. See `evidence/2026-12-11/t03-runtime`.

## Original bundle and persistent repair

T04 repeated the same Anakin/mission1 route with the **original game bundle** after trace01 rollback. Actual ZIP responses, original URL and runtime hashes were checked. Card15:00:40 MSK (click15:00:32.958), Start15:00:47.718, level/jump succeeded. Backend error and nonfatal WigDisabler NRE remain. This is a second positive route, but Flashpoint server was not restarted between T03/T04, so neither substitutes for the final three cold integrated tests.

The persistent host was installed at 15:08:24 MSK. The installer verified the game ZIP, Unity runtime and 87 browser source files, then created the game-specific host and SecurePlayer template `quest_r2d2_fixed`. The active data row 158789 now launches that template and the original Launcher URL. A local full database backup and exact-row receipt precede the update. See `evidence/2026-12-11/persistent-install` and `tools/graphics/PERSISTENT_INSTALL.md`.

## First cold launch C01

After all Flashpoint processes closed, the ordinary Flashpoint entry launched the persistent host. Asajj selected the mission 2 ship at 15:11:04 MSK, saw the briefing and pressed Start at 15:11:14. The level loaded and jump/pause inputs responded. Captures in `evidence/2026-12-11/cold-c01` show the map, briefing, level, jump and pause.

Plugin PID 7872 ran from `D:/Flashpoint/FPSoftware/QuestR2D2/Browser`. Its loaded wrapper and all three original Unity modules matched the pinned hashes. The renderer reported dgVoodoo on Intel Iris Xe and D3D11 was loaded. The proxy delivered all five expected payloads from the original ZIP. The missing Info endpoint still returned 404.

After C01 closed, the diagnostic template was archived at 15:12:51 MSK. The archived bytes matched the original T03 receipt. In a separate rolled-back test fixture, fresh extraction from the vendor ZIP and reinstallation reproduced all 90 immutable file hashes, the template hash and the expected active row. See `evidence/2026-12-11/persistent-install-validation/clean-reapplication.json`.

## C02 and C03

| Cold launch | Character and mission | Ship click (MSK) | Start (MSK) | Observed result |
| --- | --- | --- | --- | --- |
| C02 | Anakin, mission 1 | 15:15:19.910 | 15:15:29.870 | Briefing displayed, level loaded, jump and pause responded. |
| C03 | Anakin, mission 1 | 15:24:09.395 | 15:25:54.669 | Briefing displayed after fresh installation. Z jumped and P opened pause. Leaving the mission from pause returned to the map. |

Each `runtime-check.json` records the game's original ZIP, five ZIP-backed HTTP payloads, original loaded Unity modules, local wrapper hash and active D3D11 renderer. The plugin PIDs were 22388 in C02 and 3348 in C03. The `live` directories hold the Unity logs and module snapshots. Screenshots show the card, level and input response. The C03 `SceneMasterFG:ReturnToLobby()` call came from the pause menu. The final offline run below records the separate post-victory return. See `evidence/2026-12-11/cold-c02` and `evidence/2026-12-11/cold-c03`.

In that same C03 session, after **Abandon Mission → Yes**, Anakin selected mission 2 at 15:27:36.997 and pressed Start at 15:28:08.005. Its tutorial and level appeared, and pause responded. This verifies a second mission launch after abandonment in an online session. The later offline run completed the post-victory route. The game and Flashpoint were closed afterward.

## Live rollback and clean reapplication

Between C02 and C03 the actual installation was rolled back. The original active launch row was checked at 15:17:28 MSK. The first host/profile was preserved at `D:/Flashpoint/FPSoftware/QuestR2D2-backups/20261211T121713222426Z`. A fresh extraction of the pinned dgVoodoo ZIP and the original browser files produced the same 90 immutable file hashes and template SHA-256 `64bd7f7758f70202c408c0aac09c0c2afe83734b3f261ea0534e3d1e843417a5`. The reapplied installation was checked at 15:18:50 MSK. C03 then exercised it through the ordinary game entry. See `evidence/2026-12-11/persistent-reapply/reproducibility.json`.

**Current installation receipt:** `evidence/2026-12-11/persistent-reapply/installation.json`. Its adjacent `game-launch-row.json` owns the current row restoration. The older `persistent-install/installation.json` records the completed first rollback.

## Watermark preference

At 15:44:43 MSK, `dgVoodooWatermark` in `[DirectX]` of the game host's `Browser/dgVoodoo.conf` changed from `true` to `false`. Its new SHA-256 is `eb9e1d9e5c94404e77fc789a899ede0d02320bbc8ccc1b4c38c25d94505a7a30`. The C01–C03 records reflect the earlier configuration with the watermark enabled. The active installation receipt is `evidence/2026-12-11/persistent-reapply/installation.json`. The separate before/after record is `evidence/2026-12-11/watermark-off/configuration.json`.

In the next launch, the bottom-right corner was clear on character selection, in the lobby and map, on the mission 1 briefing and in playable Anakin mission 1 after Start and Continue. The persistent installation check passed. The Unity log named the dgVoodoo renderer on Intel Iris Xe, and plugin PID 5256 loaded the pinned game-local D3D9 wrapper and D3D11. See `evidence/2026-12-11/watermark-off/runtime.json`.

## Final offline acceptance

The complete kit session `20261211-180542-321744` ran from 18:05:42 to 18:14:22 MSK. The collector found zero active Flashpoint processes before launch, observed game host PID 15024, and stopped when the game closed. The player reports disconnecting from the internet, winning mission 1, entering mission 2 and closing the game with the red close button.

In the original Unity log, `room_8_sp` starts at line 145. `LoadMissionComplete()` at line 645 is followed by `GetLevelTotalScore (level won)` and score 12349. At line 736 the win-results screen calls `LoadLobby()`. `room_4_sp` loads at line 775 and `OnLevelStart` follows at line 813. The same session supplied all five original HTTP payloads from the ZIP through `127.0.0.1:22500`. The three loaded Unity DLLs match their bytes in the original runtime ZIP, and the app-local D3D9 wrapper matches the author's vendor archive. The Unity renderer string and module list confirm D3D11 through dgVoodoo.

All three network samples registered zero active physical adapters and two IPv4 default routes. Those snapshots corroborate the player's report of disconnection. External reachability was not independently probed. The six original capture files are preserved byte-for-byte, with hashes and log line references in [the acceptance assessment](../evidence/2026-12-11/offline-acceptance/assessment.json).

The accepted scope is ordinary Flashpoint play without saving on this Windows machine, through missions 1 and 2 and both starting sides across the cold tests. Other missions, characters beyond Anakin and Asajj, other modes and cross-session progress remain untested. The `getURLs` backend error persisted. A `WigDisabler` null reference during loading was nonfatal in this session.
