# Campaign file round trip

Run the harness from the repository root on Windows with Python 3 and the .NET Framework 4 compiler installed.

```powershell
python tools/recovery/profile-tests/run.py
```

The runner creates a new scratch profile under `work/campaign-roundtrip-*`. It checks the hashes of the original game ZIP, UnityWeb bundle and managed game assembly. The harness compiles the project's `CampaignProfileStore.cs` and calls the original assembly's `PlayerSession.Clear`, `GetXMLState` and `ParseXMLData`. The desktop CLR resolves a single test substitute for Unity's native `Debug.Log(object)` call. The game assembly runs with its original IL.

Six separate x86 processes seed a campaign, reload and advance it, verify both generations, recover after file damage, reload the repair and exercise the case where both primary and backup are invalid. The fixture covers committed character upgrades, remaining bricks, items, enemies, scores, level wins, all 60 character/level slots and the original rule for unlocking mission 3. It also checks the previous valid generation and preserved damaged bytes after recovery.

`verified.json` records the run and its source hashes. Gameplay and Unity lifecycle callbacks need separate tests in the modern player. To capture a new report, pass `--report` followed by a path.
