# Isolated graphics comparison host (prepared, not launched)

`prepare_graphics_host.py` copied only the installed
`FPSoftware/fpnavigator-portable/Bin/flashpointnavigator` directory into
`work/graphics-host/browser`. All 87 files were checked against their sources.
It did not copy `User`, `Backups`, browser history, saved passwords, or existing
profiles. There is no `defaults/profile` in this installed browser, despite the
optional copy line in FPNavigator.ini. The task profile therefore contains only
a newly generated user.js reproducing proxy port 22500, disabled disk cache,
and the portable launcher's cache/download directories and UI defaults.
No graphics preference is changed. All other shipped browser defaults remain
available from the copied browser files on first launch.

The generated `quest_r2d2_graphics_host.config` remains in work/graphics-host.
It has not been installed under D:\Flashpoint and nothing was launched.
No graphics wrapper DLL is present.

## Why direct browser launch needs explicit plugin variables

The original SecurePlayer template sets `FP_UNITY_PATH`, then calls the portable
FPNavigator launcher. FPNavigator.ini constructs `MOZ_PLUGIN_PATH` from that
variable plus the other installed plugins. Directly launching the copied
browser skips the portable launcher's variable construction, so the prepared
template explicitly sets both `FP_UNITY_PATH` and `MOZ_PLUGIN_PATH` to the
original 2.x loader directory. It also supplies the original BrowserPlugins root.
Only the selected Unity family is added to the plugin search path.

The copied browser's existing mozilla.cfg supplies the same loopback proxy on
22500 and disables registry plugin discovery. The preparation does not edit
these browser defaults or system preferences.

The template launches the copied flashpointnavigator.exe using absolute paths,
`-no-remote`, and `-profile <task profile>`. `MOZ_NO_REMOTE=1` is also process-local.
It preserves the original SecurePlayer temporary 32-bit Unity registry changes
(Directory and Stable release channel) and original 2.x runtime path.
It omits the original global `singleInstance flashpointnavigator.exe` rule so
the task copy does not select or reuse the ordinary Flashpoint browser.

## Controlled use, if a wrapper is selected

1. Verify generated XML and input hashes. Install only the new task template;
   leave unitywebplayer2.config unchanged. Use original SecurePlayer from its
   original FPSoftware working directory, selecting the task template by name.
2. Keep the real Flashpoint Game Server and mounted game pack. Verify the same
   exact URL/body hash/Unity markers in the copied host. A fresh-profile host
   run with no wrapper distinguishes the host/profile change from the renderer.
3. If testing an app-local D3D9 wrapper, place its x86 d3d9.dll and configuration
   only alongside the copied plugin-container.exe in work/graphics-host/browser.
   Record provenance, license, checksum and wrapper settings. Do not copy it
   into Windows, the shared FPNavigator, or the shared Unity runtime.
4. Confirm loaded module path and runtime evidence: the wrapper must actually
   load from the copied host, and the intended graphics backend must appear in
   wrapper/native logs. Merely putting a DLL on disk does not prove selection.
5. After the experiment, close only task-host processes. Removing the newly
   installed task template is sufficient to stop selecting this host; preserve
   its profile/logs and manifest until conclusions are saved. No shared profile
   deletion or global registry/driver change is part of this plan.

An existing runtime-supported OpenGL selection could avoid this wrapper host;
that selection is being researched separately. Neither route is claimed to
work until the mission-card transition and game criteria are exercised.

## Exact launch command (prepared only)

After the separate generated template is installed as
`D:\Flashpoint\FPSoftware\FlashpointSecurePlayerConfigs\quest_r2d2_graphics_host.config`,
and while the game pack is mounted in the real Flashpoint Game Server:

```powershell
Push-Location -LiteralPath 'D:\Flashpoint\FPSoftware'
try {
    & '.\FlashpointSecurePlayer.exe' quest_r2d2_graphics_host 'http://files.maskofdestiny.com/LEGO/gms/download/StarWars/QuestForR2-D2.zip/QuestForR2-D2/Launcher.html'
} finally {
    Pop-Location
}
```

The host preparation itself never executes this command. The first run of this
host differs from B01 in its separate browser path and fresh profile. Mark that
explicitly. A subsequent wrapper A/B uses the same host, profile, URL, bundle,
Unity runtime and launch template; the app-local D3D9 wrapper is its sole new
graphics factor. Do not change browser graphics preferences between those runs.
