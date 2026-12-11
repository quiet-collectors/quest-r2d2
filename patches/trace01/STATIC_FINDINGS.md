# Static findings behind trace01

Source: the supplied original GameZIP. Main UnityWeb SHA256 is `cb4157615a08588bb553348d3ab644fcd1df848fd10f965c2e650d99c1a50271`; extracted CSharp SHA256 is `65dd546e2f7b6c50818484b9e285c184a7223824dc5023949402a142c8ea196d`. The 61-member stream decoded to 100,331,748 bytes. These observations come from file/IL inspection, not gameplay.

The ship click sets `GuiLevelSelected.selectedMission`, then calls `GuiMainMenuManager.goToSection(8)`. Section 8 moves the camera to the serialized `LevelSelectedSource/Target`, hides the grid contents and schedules `GuiLevelSelected.Show` after 0.5 seconds. `Show()` sets its GUI object visible, calls `reset()` and `showContents()`, then schedules `OnShown`. `showContents()` separately schedules `showLevel()` after 0.5 seconds. The latter selects `GridLevels[selectedMission-1]`, makes it visible and invokes `goToSelected()`.

`reset()` accesses the selected character icon and `PlayerSession.characterPrg[selectedCharacter].levelProgress[selectedMission-1]`, then achievement state, map percentages, mission image and text. It has no bounds or null guards around the progress array access. This is a potential failure site, not evidence that these values are invalid in the crashing run.

`Grid.GetDarkSideScoreForLevel` and `GetLightSideScoreForLevel` explicitly return zero when `gridLevels` is null. A missing backend-loaded grid therefore has a supported local fallback at these call sites. `PlayerSession.Clear()` constructs four character records, each with fifteen level records, before gameplay. Neither fact proves that all runtime state remains valid.

`GuiObjectiveImage.setObjectiveImage` chooses an existing serialized texture; `setTexture` assigns it and reads its width/height. No network request occurs in that code. `GridLevel.goToSelected` contains the known null-tween warning and otherwise configures the ship animation.

No direct `WWW`/backend call was found in the inspected selection/briefing chain. Backend failure can still affect earlier state indirectly. The native `mono-1-vc.dll + 0xf2b3` crash reported by the runtime investigation is separate evidence; the responsible managed method cannot be named from this static inspection alone.

Read `additional-transition.il.txt`, `objective-and-grid.il.txt` and `briefing-data-dependencies.il.txt` for exact instructions. Cecil offsets start at the first IL instruction; the original supplied dncil excerpts include the method header in offsets, so their numeric offsets differ by the header size.

The trace records both sides of calls in `Show/reset/showContents/showLevel`, objective-image methods and the ship animation. A final BEFORE without the corresponding callee ENTER can indicate a failure during call dispatch/JIT or entry; a final inner BEFORE narrows a runtime operation. A missing AFTER alone is not proof of a particular exception. Native first/second-chance context may be needed to distinguish the initiating failure from a secondary crash inside Mono's exception handling.
