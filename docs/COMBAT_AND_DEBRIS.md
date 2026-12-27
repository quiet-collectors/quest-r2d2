# Facing after a dash and debris after a hit

Windows ver. 0.16 · Unity 6000.3.30f1 · 27 December 2026

## The third strike

The first recording shows a jump into a fight and then a backwards run, especially on the slope at 7–10 seconds. The recording has no key overlay. In a separate run on ver. 0.15 we reproduced the backwards run on level ground, without a jump. We interrupted the third, spinning strike of saber chain C with **Right, Right, X**. The game recognizes that sequence as a dash.

| Same input, captured in a 960 × 600 window | ver. 0.15 | ver. 0.16 |
|---|---|---|
| Spinning strike | [Before dash](../evidence/2026-12-27/windows/control-spin.png) | [Before dash](../evidence/2026-12-27/windows/current-spin.png) |
| Dash | [During dash](../evidence/2026-12-27/windows/control-dash.png) | [During dash](../evidence/2026-12-27/windows/current-dash.png) |
| Running right | ![Facing backwards](../evidence/2026-12-27/windows/control-run.png) | ![Facing right](../evidence/2026-12-27/windows/current-run.png) |
| Rotation left on the skeleton | 162.424° | 0° |
| Vertical offset | 0.26536 scene units | 0 |
| Peak sampled rotation in a complete chain C | 166.354° | 166.354° |

The spin in `combo03_3a` moves and rotates the skeleton at `miniFig/SK`. The following dash and run animate its child `SK/root`, so an interrupted spin could leave the entire model turned and lifted. The movement controller still faced the right way. [Combo.cs](../unity-project/Assets/Recovered/Scripts/CSharp/Combo.cs) records the skeleton's initial local pose and restores it on leaving that clip. It leaves other clips, direction input, damage and dash timing alone.

- In [899 paired samples](../evidence/2026-12-27/windows/facing-comparison.json) the horizontal coordinates, state, clip names, controller alignment, saber damage values and dash collider activity all matched. Two idle clip times differed. Compare the [control trace](../evidence/2026-12-27/windows/control-frames.csv) with the [new trace](../evidence/2026-12-27/windows/current-frames.csv) or see the [before](../evidence/2026-12-27/windows/facing-control.json) and [after](../evidence/2026-12-27/windows/facing-window.json) results.
- [All four heroes](../evidence/2026-12-27/windows/facing-four-heroes.json) completed nine trials each. Each set covered full chains A, B and C, a dash in each direction during C and a right dash during A and B. The driver then reversed the run and changed direction again. [Anakin and Asajj repeated all 18 trials](../evidence/2026-12-27/windows/facing-installed.json) with Direct3D 11 in a copy from Setup.
- For a separate damage check the driver moved a live battle droid 1.5 units ahead at dash start. The game registered one dash contact and the droid's energy fell from 100 to 0 in the [old Combo control](../evidence/2026-12-27/windows/facing-hit-control.json), [new run](../evidence/2026-12-27/windows/facing-hit.json) and [repeat](../evidence/2026-12-27/windows/facing-hit-repeat.json). The control used the same installed build with just the old Combo source substituted before adding test inputs.

## Persistent bricks

The second recording shows nine stationary pieces on a sandy ledge. It begins after the object broke. In the test, rocks disabled their own object after about 0.15 seconds. Two linked antennas were disabled as part of a mission objective. In both cases the original object stopped running the update that was supposed to clear its detached fragments.

[BreakableObject.cs](../unity-project/Assets/Recovered/Scripts/CSharp/BreakableObject.cs) now gives the effect its own timer. Pieces animate as before, fade during the third second, then disappear. The clock follows game time, so pause works during the effect. The gem is separate.

| Direct3D 11 sweep | Effects | Variants | Moving pieces per effect | Persistent effects | Gems at rocks |
|---|---:|---:|---:|---:|---:|
| [ver. 0.15](../evidence/2026-12-27/windows/breakables-control.json) | 1,408 | 40 | 9 | 14 | 12/12 |
| [Only the debris change](../evidence/2026-12-27/windows/breakables-candidate.json) | 1,408 | 40 | 9 | 0 | 12/12 |
| [Both fixes, fresh build](../evidence/2026-12-27/windows/breakables-build.json) | 1,408 | 40 | 9 | 0 | 12/12 |
| [Copy from Setup](../evidence/2026-12-27/windows/breakables-installed.json) | 1,408 | 40 | 9 | 0 | 12/12 |

Each pass opened 43 rooms per side across 22 distinct scenes. We counted 1,380 direct targets, 26 objective parts and two linked objects. The 40 combinations of object name, mesh and effect have 39 distinct names. The control failures were 12 rocks in rooms 12, 13 and 17, plus two `obj_5_ant` effects in rooms 16 and 17. The driver used the game's damage handlers, sampled motion, checked the first brick's opacity at 2.5 seconds and looked for remaining effects at 3.77 seconds. Static trim and non-colliding decorative objects were outside the sweep.

In mission 5 the driver separately applied five 10-point hits to a rock, 0.4 seconds apart. It froze game time for 3.4 real seconds. The pieces held still, resumed and reached 50% opacity at 2.5 seconds of game time. By four seconds only the pickup remained. This check used a dedicated camera in the room.

| [Control at four seconds](../evidence/2026-12-27/windows/rock-control.json) | [ver. 0.16 at four seconds](../evidence/2026-12-27/windows/rock-current.json) |
|---|---|
| ![Bricks remain near the gem](../evidence/2026-12-27/windows/rock-control-after.png) | ![Gem without residual bricks](../evidence/2026-12-27/windows/rock-current-after.png) |

[Before damage](../evidence/2026-12-27/windows/rock-current-intact.png) · [In motion](../evidence/2026-12-27/windows/rock-current-moving.png) · [Fading](../evidence/2026-12-27/windows/rock-current-fading.png)

## Repeating the checks

Start with a matching Windows Mono build and its imported Unity project, including the editor's Bee compiler response files. The [test drivers](../tools/recovery/player-probe) copy the player, isolate its product and save location, and compile a diagnostic assembly. The combat tests supply scripted input and select the combo. The room sweep selects each room directly. These are automated reproductions. They do not establish the exact keys in the recording or cover a complete manual campaign. The release [contains no test drivers](../evidence/2026-12-27/windows/build.json). Flashpoint was unchanged and these two scenarios remain untested there.

Run from the repository root in PowerShell with fresh scratch directories.

```powershell
$common = @('--project', '../player-import-data', '--editor', '../unity-editor/unpacked/Editor/Unity.exe',
            '--player', 'work/installed/QuestForR2D2/QuestForR2D2.exe')
$tests = 'tools/recovery/player-probe'
$cases = 'fullA,fullB,fullC,rightC,leftC,upC,downC,rightA,rightB'
python "$tests/test_facing.py" @common --scratch work/spin --window
python "$tests/test_facing.py" @common --scratch work/chains --heroes 1 2 0 3 --cases $cases
python "$tests/test_facing.py" @common --scratch work/installed-chains --render --heroes 1 2 --cases $cases
python "$tests/test_facing.py" @common --scratch work/droid --render --contact --cases rightC
python "$tests/test_breakables.py" @common --scratch work/props
python "$tests/test_rock.py" @common --scratch work/pause-rock
python "$tests/test_campaign.py" @common --scratch work/campaign --verify-next
python "$tests/test_splash.py" @common --scratch work/intro
```

For controls, use ver. 0.15 with its matching import and add `--baseline` to the windowed facing, breakables and rock commands. For an isolated comparison within the newer import use `--baseline --override <old-project>` for facing or `--baseline --breakable <old-BreakableObject.cs>` for the rock. The [three separate findings in Russian](../output/pdf/Quest-R2D2-Additional-Findings-RU.pdf) came from `test_additional.py` on ver. 0.15. No changes were made to those systems.
