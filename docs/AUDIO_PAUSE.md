# Pausing combat music and adjusting ambience

Windows ver. 0.17 · Unity 6000.3.30f1 · 27 December 2026

## Reproduction

The [report in Russian](../output/pdf/Quest-R2D2-Additional-Findings-RU.pdf) describes three observations from ver. 0.15. This release addresses the first two. The time score, including the possibility of a negative value, is unchanged.

We reran the [original audio cases](../evidence/2026-12-27/windows-017/baseline.json) on ver. 0.16. The test moved Anakin into detection range of a droid in mission 1. The droid AI initiated combat. Without a pause the theme played at 0.70. Pausing 0.3 seconds into the one-second fade, waiting 0.4 seconds and resuming left the exploration track running at zero volume. The game reported the combat theme as active. A separate test set Master to zero through the pause menu. The ship ambience continued at 0.20 until the driver explicitly restarted the loop.

## What changed

[SoundManager](../unity-project/Assets/Recovered/Scripts/CSharp/SoundManager.cs) used to set each fade to its final level on pause and clear the queue, discarding the action that would start the next clip. It now tracks the queued music separately from the active clip. Pausing preserves the elapsed fade time, and resume continues the audio sources at their saved positions. A newer request can replace a waiting track.

The current music and ambience volumes now combine the clip's authored gain, channel setting, Master and fade level. The gain changes as soon as the slider moves. A muted transition can finish silently. Restoring the volume leaves playback at its current position. The [original test repeated on ver. 0.17](../evidence/2026-12-27/windows-017/audio-recheck.json) also checks the shorter 0.4-second pause and Master at zero before replaying the loop.

The [pause menu](../unity-project/Assets/Recovered/Scripts/CSharp/GuiPauseManager.cs) distinguishes resuming from leaving a room. We [caught an exception](../evidence/2026-12-27/windows-017/abandoned-objective-before.json) in the first candidate when restarting during an objective fade. A callback still referenced the unloaded room and set the new track's volume to zero. Both confirmed exit paths now discard old room transitions before unpausing. Restarting a fresh profile also shows the tutorial again. Its **Continue** handler starts exploration music.

## Checks in isolated Windows players

| Action | Observed result in ver. 0.17 |
|---|---|
| Pause 0.3 seconds into the transition, wait over 1 second, resume | [The remaining fade played](../evidence/2026-12-27/windows-017/audio-pause.json), then the combat clip advanced at 0.70. Both the music source and listener reported output. |
| Pause during the combat theme | The playback position stayed fixed during the pause and advanced from there on resume. |
| Mute while the transition is paused, then restore after it finishes | [The combat clip started at zero](../evidence/2026-12-27/windows-017/audio-pause-muted.json) and became audible on restore. |
| Change Master from 0% to 50% to 100% | [Ship](../evidence/2026-12-27/windows-017/audio-d3d11.json) levels were 0, 0.10 and 0.20. [Planet](../evidence/2026-12-27/windows-017/audio-d3d11-muted.json) levels were 0, 0.20 and 0.40. Both loops retained their sample positions across the menu. |
| Leave while the combat cue is waiting | [Restart](../evidence/2026-12-27/windows-017/audio-restart.json) restored exploration and ship ambience. [Return to lobby](../evidence/2026-12-27/windows-017/audio-lobby.json) played the lobby loop alone. |
| Leave during the objective sound transition | [Restart](../evidence/2026-12-27/windows-017/audio-objective-restart.json) and [return to lobby](../evidence/2026-12-27/windows-017/audio-objective-lobby.json) completed with no stale transition or exception. |
| Withdraw and meet the droid again after the first track ends | [Both encounters](../evidence/2026-12-27/windows-017/two-encounters.json) produced output on the music channel and listener. |

The first room supplies the ship loop. The driver selects the planet loop through the game's own playback method in that same room, then tests the real Options sliders. The pause tests inspect the active clip, source levels, sample positions and Unity's audio output. They do not record or change the computer's sound settings. Tests use a separate product and a diagnostic assembly in copies of the Windows build. A second pair uses Direct3D 11 on the files extracted by Setup. The shipped assembly excludes the drivers. Flashpoint is unchanged.

## Running the checks

Use a Windows Mono build and its matching imported editor project. Start in the repository root and use fresh scratch paths.

```powershell
$common = @('--project', '../player-import-data', '--editor', '../unity-editor/unpacked/Editor/Unity.exe',
            '--player', 'work/installed/QuestForR2D2/QuestForR2D2.exe')
$tests = 'tools/recovery/player-probe'
python "$tests/test_additional.py" @common --scratch work/original-audio --audio-only
python "$tests/test_audio_pause.py" @common --scratch work/normal
python "$tests/test_audio_pause.py" @common --scratch work/muted --mute-fade
python "$tests/test_audio_pause.py" @common --scratch work/normal-d3d --render
python "$tests/test_audio_pause.py" @common --scratch work/muted-d3d --render --mute-fade
foreach ($target in 'restart', 'lobby') {
    python "$tests/test_audio_pause.py" @common --scratch "work/combat-$target" --exit-to $target
    python "$tests/test_audio_pause.py" @common --scratch "work/objective-$target" --objective --exit-to $target
}
python "$tests/test_combat_audio.py" @common --scratch work/encounters
```

For the original failure, run only the first command against ver. 0.16 and its matching import, using a different scratch path. The [release checks](STATUS.md) also cover the opening sequence, combat controls, breakables, victory and loading a previous campaign.
