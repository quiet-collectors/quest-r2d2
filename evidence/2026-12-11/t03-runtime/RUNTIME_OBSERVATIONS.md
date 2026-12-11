# T03 runtime observations: positive card/Start transition, not acceptance

T03 launched at 14:51:00.981 MSK using the isolated host and fresh task profile.
The root agent observed the mission-card transition after ship click
14:53:03.295, with the card visible at 14:53:11.135. This run used trace01 and
the app-local D3D9 wrapper. No debugger was attached.

The separate host path/fresh browser profile is a change relative to B01/T01.
The only new graphics factor is the D3D9 wrapper. No system driver, shared
browser profile, or shared Unity runtime was changed by the environment agent.
The fresh browser profile is not proof of fresh Unity PlayerPrefs; those were
not cleared. The root agent observed no guest/Info popup in this run; its cause
is not established.

Live module snapshots at 14:51:45 and 14:53:35 MSK show:

- plugin-container.exe loaded from the task host.
- d3d9.dll loaded from the task browser directory, SHA-256
  `060cb161eb7a0c608a520185f0b334db325ad71d69016bc26060c9d5b9651f7d`.
- D3D11.DLL, DXGI.DLL and Intel D3D11 driver modules loaded.
- No d3d9on12.dll, D3D12Core.dll or dxilconv.dll in the scoped module snapshots.
- The original 2.x loader, player and Mono loaded from D:\Flashpoint, with all
  three input-manifest hashes unchanged.

The Unity log reports `2.6.1f3_31223`, the trace01 URL, and renderer
`Intel(R) Iris(R) Xe Graphics (dgVoodoo DX API Layer)`.
It still reports `[BackEnd][getURLs] Error: True`. Despite that error, trace
markers show `GuiLevelSelected::Show ENTER` and `EXIT`, StartButtonHandle,
level preloader, room loading, and OnLevelStart. The later log includes the
tutorial close callback and unpaused mission timer. Thus removing the Info
failure was not required for this observed successful transition.

The initial capture was taken while the root had already clicked Start;
its accurate filename is `unity-after-start-145335.log`. `unity-latest.log`
is a later snapshot including OnLevelStart and the tutorial close callback.
The module snapshot named `modules-after-card.json` was taken at 14:53:35;
this timing may also include Start/preloader activity.

These observations support the graphics-path candidate. They do not establish
three cold starts, mission completion, return to lobby, both sides/missions,
offline behavior, or reproducible final installation. Those remain separate
acceptance checks managed by the root agent.
