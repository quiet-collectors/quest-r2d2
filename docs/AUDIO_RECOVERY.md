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

`AnakinV3` contains 2.353 seconds of mono audio, `LobbyLoop` contains 16.991 seconds of stereo audio, and `r2d2_beep2` contains 0.325 seconds of mono audio. Playback timing, loop transitions, volume and event routing still require an in-game listening check in the standalone build.
