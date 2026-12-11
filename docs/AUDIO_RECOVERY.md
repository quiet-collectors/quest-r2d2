# Recovered game sound and music

The uTinyRipper export contains 84 complete Ogg Vorbis I clips with `.fsb` filenames. There are 83 in `Assets/AudioClip` and one in `Assets/Resources/r2d2_beep2.fsb`. Together they contain 2,400,003 encoded bytes and 290.928 seconds of sound according to their final Ogg granule positions. Every stream has a distinct content hash.

`tools/recovery/audio/restore_audio.py` writes the original bytes with `.ogg` names at the corresponding paths in a separate project tree. It verifies page boundaries, sequence numbers, stream identity, the final sample position and every Ogg page checksum. The only required runtime for recovery is Python. [Ogg framing specification](https://www.xiph.org/ogg/doc/framing.html)

Run from the repository root. Supply the `Assets` directory of the actual export so the destination receives its GUIDs.

```powershell
python tools/recovery/audio/restore_audio.py <exported-Assets> <staged-Assets> --report <report.json>
```

Exclude `*.fsb` and `*.fsb.meta` when copying the other assets to the destination. The source metadata identifies native AudioClips with local ID `8300000`. Each `.ogg.meta` keeps the exported GUID and uses the AudioImporter. A scan of export4 found 107 references in scene YAML to these 84 unique GUIDs, all with `fileID: 8300000` and `type: 3`. The converter preserves the relative path of the resource clip for name-based loading. [Unity asset metadata](https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/import-assets/asset-metadata)

The export supplies no audio-specific settings in its NativeFormatImporter metadata. The recovered project uses the encoded sample rate and channel count, with PCM as the build compression format to avoid a second lossy encode. There are 77 mono and 7 stereo clips. Of the 84 clips, 75 use 44.1 kHz, 8 use 48 kHz, and one uses 22.05 kHz. [Unity Audio Clip Import Settings](https://docs.unity.com/en-us/engine/6000.3/manual/audio/reference/class-audio-clip)

For a complete decoding check, supply `--decode-with <ffmpeg.exe>`. On Windows, FFmpeg 9.0.2 decoded all 84 streams to non-silent PCM. The report records the full executable hash, encoded and decoded hashes, channel count, rate, final granule, decoded frame count and peak amplitude for every clip. The decoder yielded 35,265,062 PCM bytes. Some legacy streams have small differences between decoder output frames and their declared final granule. The exported packets and their original timing fields are preserved. [Per-clip verification](../tools/recovery/audio/verified.json)

`AnakinV3` contains 2.353 seconds of mono audio, `LobbyLoop` contains 16.991 seconds of stereo audio, and `r2d2_beep2` contains 0.325 seconds of mono audio.

## Combat music

The original SplashFullGame scene binds `SoundList.soundClips` to `MusicCombatV3LM` (GUID `c23411c0cd372755116b4415363a22dc`). The original 131,617-byte stereo Vorbis clip decodes to 694,456 frames at 44.1 kHz. SoundList selects it by name for `SND_MUSIC_COMBAT_V3LM`, as a 15.747-second one-shot at 70% volume. The standalone player imports all its frames and sends the theme through the 2D music source.

In ver. 0.11 the first music trigger required 30 seconds from process start. During a real mission-1 encounter at 12.70 seconds, the droid entered Combat and the exploration cue continued. A later encounter at 30.77 seconds played the combat track normally. The port now requests the theme when the active enemy list changes from empty to occupied and lets the existing sound manager fade from the previous cue once. If enemies briefly leave and reenter while the combat cue is playing, its current phrase continues. A new encounter after it finishes can start it again. The authored one-shot, exploration interval outside combat, source volume and audio bytes are preserved.

In an instrumented copy of the corrected player, the droid entered Combat, returned to Patrol after withdrawal, and entered Combat again. The battle theme advanced through thousands of sample frames and produced nonzero output on its own AudioSource and the final AudioListener in both fights. The probe moves the player between the spawn and the droid's sight radius. NPC decisions, registration, clip selection and playback run through the game code. The measurements cover Unity's mixer output. Physical speaker settings and human listening are outside this test. [Combat music evidence](../evidence/2026-12-11/player12/combat-music)

We repeated the two-encounter test in ver. 0.14. Each encounter started the original combat track, advanced its sample counter, and produced nonzero AudioSource and AudioListener peak levels. [Final Windows mix measurements](../evidence/2026-12-11/player14/combat-music.json)
