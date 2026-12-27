"""Generate Unity 6 game scripts from the hash-checked recovered source snapshot."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import sys

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[2]
sys.path.insert(0, str(ROOT / "tools/recovery/offline"))
from portable_sources import adapt
from port_pause19 import port_pause19
from port_windows19 import port_windows19
from port_windows22 import port_windows22


def guid(family, class_name):
    identity = f"quest-r2d2:script:Assembly - {family}.dll:{class_name}"
    return hashlib.md5(identity.encode("utf-8")).hexdigest()


def normalize_source(name, source):
    # ILSpy emits a literal .ctor call when the old compiler wrote value-type
    # fields by address first. C# invokes the parameterless base constructor.
    source = source.replace("\t\tbase._002Ector();\n", "")
    if name == "Cell":
        source = source.replace("ref Vector3 reference = ref pos;\n\t\treference = new Vector3(x, y, z);",
                                "pos = new Vector3(x, y, z);")
    if name == "BreakableObject":
        begin = source.index("\t\t\tif (!(_fallingPieces != null))")
        end = source.index("\t\tbase.gameObject.SetActiveRecursively", begin)
        source = source[:begin] + "\t\t\treturn;\n\t\t}\n" + source[end:]
        insertion = source.index("\t\t_accumTime = 0f;", source.index("\tpublic void Destroy()"))
        source = source[:insertion] + "\t\t_fallingPieces.AddComponent<DebrisLifetime>();\n" + source[insertion:]
        insertion = source.index("\tprivate void Awake()")
        source = source[:insertion] + """
	// Rocks hide themselves after 0.15 s and objective antennas switch off immediately.
	// Their detached bricks must keep the original scaled-time fade even then.
	private sealed class DebrisLifetime : MonoBehaviour
	{
		private float expires;
		private Renderer[] pieces;

		private void Awake()
		{
			expires = Time.time + 3f;
			Object.Destroy(gameObject, 3f);
			pieces = GetComponentsInChildren<Renderer>();
		}

		private void Update()
		{
			float remaining = expires - Time.time;
			if (remaining >= 1f) return;
			foreach (Renderer piece in pieces)
			{
				if (!piece || !piece.name.StartsWith("Brick")) continue;
				Material material = piece.material;
				if (!material.HasProperty("_Color")) continue;
				Color color = material.color;
				color.a = Mathf.Clamp01(remaining);
				material.color = color;
			}
		}
	}

""".lstrip("\n") + source[insertion:]
    if name == "GuiObject":
        source = source.replace("public Vector2 pivot = pivot;", "public Vector2 pivot;")
    if name == "Combo":
        source = source.replace("\tprivate ComboStats _cs;", """	private Transform spinRoot;
	private Quaternion spinRestRotation;
	private Vector3 spinRestPosition;

	private ComboStats _cs;""")
        pos = source.index("\t\tGetSabers();", source.index("public override void Start()"))
        source = source[:pos] + """		spinRoot = _actionMatcher.avatarAnimation.transform.Find("SK");
		if (spinRoot)
		{
			spinRestRotation = spinRoot.localRotation;
			spinRestPosition = spinRoot.localPosition;
		}
""" + source[pos:]
        pos = source.index("\t\t_actionMatcher.matchCaps.Clear();", source.index("public override void Sleep()"))
        source = source[:pos] + """		// Only the spinning finisher keys SK itself. An interruption leaves
		// its last pose on the rig because dash and run animate SK/root.
		if (spinRoot && _actionMatcher.currentAnimName == "combo03_3a")
		{
			spinRoot.SetLocalPositionAndRotation(spinRestPosition, spinRestRotation);
		}
""" + source[pos:]
    if name == "GuiTexture":
        start = source.index("\tprotected virtual void Awake()")
        end = source.index("\tpublic override void GuiDraw()", start)
        source = source[:start] + """	private bool sizeInitialized;

	protected virtual void Awake()
	{
		EnsureInitialSize();
	}

	// Either component can wake first. A zero applied by the size animation
	// is an intentional scale, no longer a request for the texture dimensions.
	internal void EnsureInitialSize()
	{
		if (sizeInitialized || texture == null) return;
		sizeInitialized = true;
		if (width == 0) width = texture.width;
		if (height == 0) height = texture.height;
	}

""" + source[end:]
    if name == "AnimSizeFromTo":
        start = source.index("\t\toriginalWidth = obj.width;")
        source = source[:start] + "\t\tif (obj is GuiTexture image) image.EnsureInitialSize();\n" + source[start:]
    if name == "CharacterProgress":
        # WARRIOR is displayed as APPRENTICE. Only its duplicate mission 5
        # condition changes. All higher ranks keep their original priority.
        old = "if (WonLevel(5))\n\t\t{\n\t\t\treturn Strings.Get(StringConsts.WARRIOR);"
        if source.count(old) != 1:
            raise ValueError("Unexpected APPRENTICE rank condition")
        source = source.replace(old, old.replace("WonLevel(5)", "WonLevel(1)"))
    if name == "ScoreManager":
        original = "return (int)GetSecondsLeft() * 1;"
        if source.count(original) != 1:
            raise ValueError("Unexpected time bonus formula")
        source = source.replace(original, "return System.Math.Max(0, (int)GetSecondsLeft());")
    if name == "PlayerStateMaster":
        begin = source.index("\t\tfloat num = CombatHandler.instance.activeEnemies.Count;")
        end = source.index("\n\tpublic void Update()", begin)
        source = source[:begin] + """		bool fighting = CombatHandler.instance.activeEnemies.Count > 0;
		if (fighting && !engageCombat && !SoundManager.IsPlayingMusic(SndId.SND_MUSIC_COMBAT_V3LM))
		{
			SoundManager.PlayMusic(SndId.SND_MUSIC_COMBAT_V3LM, fadeOutCurrent: true);
			_lastEngageCombatSoundPlayed = Time.realtimeSinceStartup;
		}
		engageCombat = fighting;
	}
""" + source[end:]
        # Exploration is an idle cue. A fight keeps the authored one-shot
        # battle theme; brief changes in the active enemies do not restart it.
        source = source.replace("if (!(_triggerMusicAccumTime > _nextMusicInterval))",
                                "if (engageCombat || _triggerMusicAccumTime <= _nextMusicInterval)")
    if name == "SoundManager":
        before = "\tpublic static bool IsPlayingMusic()"
        source = source.replace(before, """	public static bool IsPlayingMusic(SndId sound)
	{
		return _music && _music.isPlaying && _currentMusicSndProp != null && _currentMusicSndProp.id == sound;
	}

""" + before)
        # A master slider change must reach an already playing background. Keep
        # normalized fade levels separate from authored gain and menu sliders.
        insert = source.index("\tpublic static float MasterVolume")
        source = source[:insert] + """	private static bool _paused;

	private static float _musicLevel = 1f;

	private static float _backgroundLevel = 1f;

	private static SoundProp _pendingMusic;

	private static void ApplyMusicVolume()
	{
		if (_music)
		{
			float gain = _currentMusicSndProp == null ? 1f : _currentMusicSndProp.volume / 100f;
			_music.volume = _musicLevel * MusicVolume * MasterVolume * gain;
		}
	}

	private static void ApplyBackgroundVolume()
	{
		if (_background)
		{
			float gain = _currentBackgroundSndProp == null ? 1f : _currentBackgroundSndProp.volume / 100f;
			_background.volume = _backgroundLevel * BackgroundVolume * MasterVolume * gain;
		}
	}

	// Preserve the fade position while muted, even when the master is zero.
	private static void SetFadeLevel(FadeAudioSource fade, float level)
	{
		if (fade.audioSrc == _music)
		{
			_musicLevel = level;
			ApplyMusicVolume();
		}
		else if (fade.audioSrc == _background)
		{
			_backgroundLevel = level;
			ApplyBackgroundVolume();
		}
		else
		{
			fade.audioSrc.volume = level;
		}
	}

""" + source[insert:]
        source = source.replace("ConfigParams.masterVolume = value;", """ConfigParams.masterVolume = value;
			ApplyMusicVolume();
			ApplyBackgroundVolume();""")
        for channel in ("music", "background"):
            source = re.sub(rf'_{channel}\.volume = value \* MasterVolume .*?;',
                            f"Apply{channel.title()}Volume();", source)
            source = source.replace(f"fadeAudioSource.initialVolume = _{channel}.volume;",
                                    f"fadeAudioSource.initialVolume = _{channel}Level;")
        begin = source.index("\t\tMasterVolume = 1f;")
        end = source.index("\t\t_fadingAllSounds = false;", begin)
        source = source[:begin] + """		_paused = false;
		_musicLevel = _backgroundLevel = 1f;
		MasterVolume = 1f;
		BackgroundVolume = 1f;
		MusicVolume = 1f;
		FxVolume = 1f;
""" + source[end:]
        begin = source.index("\t\tforeach (FadeAudioSource asFade", source.index("private void Update()"))
        end = source.index("\t\tif (_fadingAllSounds", begin)
        source = source[:begin] + """		if (_paused) return;
		foreach (FadeAudioSource asFade in _asFades)
		{
			asFade.accumTime = Time.realtimeSinceStartup - asFade.initialTime;
			float progress = asFade.fadeInSecs > 0f ? asFade.accumTime / asFade.fadeInSecs : 1f;
			SetFadeLevel(asFade, Mathf.Lerp(asFade.initialVolume, asFade.targetVolume, progress));
			if (progress >= 1f)
			{
				_asFades.Remove(asFade);
				asFade.fnCb?.Invoke();
				return;
			}
		}
""" + source[end:]
        begin = source.index("\t\tif (pauseThem)")
        end = source.index("\tpublic static void PlayBackground", begin)
        source = source[:begin] + """		if (_paused == pauseThem) return;
		_paused = pauseThem;
		if (pauseThem)
		{
			_background.Pause();
			_music.Pause();
			foreach (AudioSource fx in _fx) fx.Pause();
			return;
		}

		// Only time outside the pause menu counts toward a pending handoff.
		float now = Time.realtimeSinceStartup;
		foreach (FadeAudioSource fade in _asFades)
		{
			fade.initialTime = now - fade.accumTime;
		}
		_background.UnPause();
		_music.UnPause();
		foreach (AudioSource fx in _fx) fx.UnPause();
	}

""" + source[end:]
        source = source.replace("_background.volume = BackgroundVolume * MasterVolume * ((float)soundProp.volume / 100f);",
                                "_backgroundLevel = 1f;\n\t\t\tApplyBackgroundVolume();")
        begin = source.index("\t\t\t_currentMusicSndProp = soundProp;", source.index("public static void PlayMusic("))
        end = source.index("\tpublic static bool IsPlayingMusic(", begin)
        source = source[:begin] + """			if (fadeOutCurrent && _music.isPlaying)
			{
				if (_pendingMusic == soundProp) return;
				FadeOutMusic(1f, StartPendingMusic);
				_pendingMusic = soundProp;
			}
			else
			{
				CancelPendingMusic();
				StartMusic(soundProp);
			}
		}
	}

	private static void StartPendingMusic()
	{
		SoundProp next = _pendingMusic;
		_pendingMusic = null;
		if (next != null) StartMusic(next);
	}

	// A newer cue supersedes the queued track. Keep unrelated scene callbacks.
	private static void CancelPendingMusic()
	{
		if (_pendingMusic == null) return;
		_pendingMusic = null;
		for (int i = _asFades.Count - 1; i >= 0; i--)
		{
			FadeAudioSource fade = (FadeAudioSource)_asFades[i];
			if (fade.fnCb == StartPendingMusic) _asFades.RemoveAt(i);
		}
	}

""" + source[end:]
        source = source.replace("private static void playMusicAfterFadeOut()\n\t{",
                                "private static void StartMusic(SoundProp soundProp)\n\t{\n\t\t_currentMusicSndProp = soundProp;")
        source = source.replace("_music.volume = MusicVolume * MasterVolume * ((float)_currentMusicSndProp.volume / 100f);",
                                "_musicLevel = 1f;\n\t\tApplyMusicVolume();")
        source = source.replace("_music.volume = 0f;", "_musicLevel = 0f;\n\t\t\tApplyMusicVolume();")
        source = source.replace("fadeAudioSource.targetVolume = MusicVolume * MasterVolume * ((float)soundProp.volume / 100f);",
                                "fadeAudioSource.targetVolume = 1f;")
        source = source.replace("\t\t\t_currentMusicSndProp = soundProp;",
                                "\t\t\tCancelPendingMusic();\n\t\t\t_currentMusicSndProp = soundProp;")
        for method in ("StopMusic", "StopAll", "FadeOutMusic", "FadeOutAll"):
            pos = source.index("\n\t{\n", source.index(f"public static void {method}(")) + 4
            source = source[:pos] + "\t\tCancelPendingMusic();\n" + source[pos:]
        source = source.replace("asFade.audioSrc.volume = asFade.targetVolume;",
                                "SetFadeLevel(asFade, asFade.targetVolume);")
        pos = source.index("\tpublic static void StopAll()")
        source = source[:pos] + """	// Restart and lobby unload the room. A pending objective callback can
	// reference a destroyed component and silence the next room's music.
	public static void AbandonRoomAudio()
	{
		StopMusic();
		StopBackground();
		_asFades.Clear();
		_fadeOutAllSoundsCallback = null;
		_fadingAllSounds = false;
	}

""" + source[pos:]
    if name == "GuiPauseManager":
        # Leaving the encounter from pause abandons its soundtrack. Do this
        # before the resume callback can reawaken the old room's sources.
        for marker in ("SceneMasterFG.SwitchToFirstRoom();", "Options.OnPause = false;\n\t\t\tSceneMasterFG.ReturnToLobby();"):
            pos = source.index("\t\t\t" + marker)
            source = source[:pos] + "\t\t\tSoundManager.AbandonRoomAudio();\n" + source[pos:]
    if name == "Picker3D":
        # A complete click can occur in one frame. The picker exposes one event
        # per frame and all three menu consumers select on the release.
        source = source.replace("if (Input.GetMouseButtonDown(0))",
                                "bool released = Input.GetMouseButtonUp(0);\n\t\tif (!released && Input.GetMouseButtonDown(0))")
        source = source.replace("else if (Input.GetMouseButtonUp(0))", "else if (released)")
    if name == "AnimGridLevelShadows":
        source = source.replace("GameObject[] ShadowGameObjects", "MeshRenderer[] shadowRenderers")
        source = source.replace('ShadowGameObjects = GameObject.FindGameObjectsWithTag("GridLevelShadows");',
                                'shadowRenderers = GetComponentsInChildren<MeshRenderer>(true);')
        source = source.replace("for (int i = 0; i < 15; i++)", "foreach (MeshRenderer shadow in shadowRenderers)")
        source = source.replace("ShadowGameObjects[i].renderer.material.color", "shadow.material.color")
    if name in ("GuiLabel", "GuiButton", "GuiBox", "GuiTextField"):
        source = re.sub(r'GUI\.(Label|Button|Box)\((\w+), text, style\)',
                        r'QuestBitmapText.\1(\2, text, style, GUISkin)', source)
        source = source.replace("GUI.TextField(finalRect, text, style)",
                                "QuestBitmapText.TextField(finalRect, text, 0, style, GUISkin)")
        source = source.replace("GUI.TextField(finalRect, text, MaxLength, style)",
                                "QuestBitmapText.TextField(finalRect, text, MaxLength, style, GUISkin)")
    source = re.sub(r'(gUIStyle2?)\.CalcSize\(new GUIContent\((TextObject|CharacterName|obj)\.text\)\)',
                    r'QuestBitmapText.Size(\1, \2.GUISkin, \2.text)', source)
    if name == "GuiDropDown":
        source = source.replace("\t\tbase.Start();", "\t\tif (!Application.isPlaying) return;\n\t\tbase.Start();")
    if name == "GuiTileableTexture":
        begin = source.index("\t\tif (!(texture != null))")
        end = source.index("\n\t}", begin)
        source = source[:begin] + """		if (!Application.isPlaying || texture == null || width <= 0 || height <= 0) return;
		Color32[] tile = texture.GetPixels32();
		Color32[] pixels = new Color32[width * height];
		for (int y = 0; y < height; y++)
		{
			int sourceRow = (y % texture.height) * texture.width;
			for (int x = 0; x < width; x += texture.width)
			{
				int count = Mathf.Min(texture.width, width - x);
				System.Array.Copy(tile, sourceRow, pixels, y * width + x, count);
			}
		}
		tileableTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
		tileableTexture.SetPixels32(pixels);
		tileableTexture.Apply(false, true);""" + source[end:]
        source = source.replace("\tpublic override void GuiDraw()", """	private void OnDestroy()
	{
		if (tileableTexture) Destroy(tileableTexture);
	}

	public override void GuiDraw()""")
    if name == "TileFloorBorderWall":
        source = source.replace("private void setUVs()\n\t{", """private void setUVs()
	{
#if UNITY_EDITOR
		if (UnityEditor.BuildPipeline.isBuildingPlayer) return;
#endif""")
    if name == "Strings":
        source = source.replace("internal class Strings", "public class Strings : MonoBehaviour")
    if name == "GuiCharSelManager":
        source = source.replace("ParticleEmitter", "QuestLegacyEmitter")
    if name == "DragRigidbody":
        # Translate the original Boo iterator's MoveNext into its C# coroutine.
        source = source.replace("using Boo.Lang;\nusing Boo.Lang.Runtime;\n", "")
        begin = source.index("\t[Serializable]")
        source = source[:begin] + source[source.index("\tpublic float spring;", begin):]
        source = source.replace('object target = gameObject.AddComponent("Rigidbody");',
                                'Rigidbody target = gameObject.AddComponent<Rigidbody>();')
        source = source.replace('(SpringJoint)gameObject.AddComponent("SpringJoint")',
                                'gameObject.AddComponent<SpringJoint>()')
        source = source.replace('RuntimeServices.SetProperty(target, "isKinematic", true);',
                                'target.isKinematic = true;')
        source = source.replace("return new DragObject_00241(distance, this).GetEnumerator();", """Rigidbody body = springJoint.connectedBody;
        float oldDrag = body.linearDamping;
        float oldAngularDrag = body.angularDamping;
        body.linearDamping = drag;
        body.angularDamping = angularDrag;
        Camera mainCamera = FindCamera();
        while (Input.GetMouseButton(0))
        {
            springJoint.transform.position = mainCamera.ScreenPointToRay(Input.mousePosition).GetPoint(distance);
            yield return null;
        }
        if (springJoint.connectedBody)
        {
            springJoint.connectedBody.linearDamping = oldDrag;
            springJoint.connectedBody.angularDamping = oldAngularDrag;
            springJoint.connectedBody = null;
        }""")
    # These are Unity 2.x component accessors. Raycast and collision hit
    # structures still expose their collider/rigidbody properties in Unity 6.
    for member, component in (("renderer", "Renderer"), ("animation", "Animation"),
                              ("camera", "Camera"), ("light", "Light")):
        source = re.sub(r"\." + member + r"\b", ".GetComponent<" + component + ">()", source)
    for member, component in (("rigidbody", "Rigidbody"), ("collider", "Collider")):
        source = re.sub(r"(?<!\bhit)(?<!\bhitInfo)\." + member + r"\b",
                        ".GetComponent<" + component + ">()", source)
    if name in ("MouseOrbit", "SmoothLookAt"):
        source = re.sub(r"\brigidbody\b", "GetComponent<Rigidbody>()", source)
    if name == "DragRigidbody":
        source = source.replace("if ((bool)camera)", "if (GetComponent<Camera>())")
        source = source.replace("return camera;", "return GetComponent<Camera>();")
    source = source.replace("Camera.mainCamera", "Camera.main")
    source = source.replace("mipmap: false", "mipChain: false")
    source = source.replace("distance: distance, layerMask:", "maxDistance: distance, layerMask:")
    source = re.sub(r'\.AddComponent\("(SoundList|SoundManager|MeshRenderer)"\)',
                    r".AddComponent<\1>()", source)
    if name == "Water":
        # FlareLayer was removed. The built-in renderer now handles lens
        # flares in cameras without a separate component on the camera.
        source = re.sub(r'^\s*\w+\.gameObject\.AddComponent\("FlareLayer"\);$', '', source, flags=re.M)
    if name == "LegoBackEndHttpUtil":
        source = source.replace("www.data", "www.text")
    if name == "SoundList":
        # R was a developer shortcut for optional hand-tuned overrides. The
        # authored values for all 103 sounds already exist in the game script.
        source = re.sub(r"\t\tXmlTextReader xmlTextReader = \(\(Application.platform.*?;\n", """		string path = Application.isEditor
			? System.IO.Path.Combine(Application.dataPath, "../Deploy/soundlist.xml")
			: "soundlist.xml";
		if (!System.IO.File.Exists(path))
		{
			_reloadingSounds = false;
			return;
		}
		XmlTextReader xmlTextReader = new XmlTextReader(path);
""", source, count=1)
    if name == "StarWarsTransition":
        source = source.replace("private void Start()", "private System.Collections.IEnumerator Start()")
        source = source.replace("private GameObject plane;", "private GameObject plane;\n\n\tprivate Mesh transitionMesh;")
        source = source.replace("Mesh mesh = new Mesh();", "Mesh mesh = transitionMesh = new Mesh();")
        source = source.replace("plane.AddComponent(typeof(MeshFilter));", "MeshFilter filter = plane.AddComponent<MeshFilter>();")
        source = source.replace("plane.AddComponent(typeof(MeshRenderer));",
                                "MeshRenderer display = plane.AddComponent<MeshRenderer>();\n\t\tdisplay.enabled = false;")
        source = source.replace("mesh.RecalculateNormals();", "mesh.RecalculateNormals();\n\t\tfilter.sharedMesh = mesh;\n\t\tyield return new WaitForEndOfFrame();")
        source = source.replace('Invoke("start", 4f);', 'display.enabled = true;\n\t\tInvoke("start", 4f);')
        source = source.replace("\t\tObject.Destroy(plane);\n", "")
        begin = source.index("\tprivate void setMaterial()")
        end = source.index("\tprivate Vector3 screenPos", begin)
        source = source[:begin] + """	private void setMaterial()
	{
		Shader shader = Resources.Load<Shader>("QuestImageEffects/TransitionPlane");
		mat = new Material(shader);
		mat.SetTexture("_MainTex", screenTex);
		mat.SetTexture("_AlphaTex", Resources.Load<Texture2D>("TransitionTransparency"));
		mat.SetColor("_Color", Color.white);
		mat.SetTextureOffset("_AlphaTex", new Vector2(t.begin, 0f));
		plane.GetComponent<MeshRenderer>().sharedMaterial = mat;
	}

	private void OnDestroy()
	{
		if (mat) Destroy(mat);
		if (screenTex) Destroy(screenTex);
		if (transitionMesh) Destroy(transitionMesh);
		if (plane) Destroy(plane);
	}

""" + source[end:]
    if name == "MeshCombineUtility":
        begin = source.index("\tpublic static Mesh Combine(")
        end = source.index("\tprivate static void Copy(", begin)
        source = source[:begin] + (HERE / "mesh_combine_method.cs.txt").read_text(encoding="utf-8") + "\n" + source[end:]
    if name == "Combiner":
        begin = source.index("\tprivate void CalculateGrid(int pos)")
        public_methods = source[source.index("\tpublic void Rebuild()", begin):source.index("\tpublic int[] GetGridSize(int pos)", begin)]
        end = source.index("\tpublic GameObject[] GetGameObjectsByPos(int pos)", begin)
        grid = (HERE / "combiner_grid.cs.txt").read_text(encoding="utf-8")
        source = source[:begin] + grid + "\n" + public_methods + source[end:]
    if name == "RandomColor":
        # Some planet_deep grouping nodes in the authored rooms have no renderer.
        original = "if (originalMaterial != null)\n\t\t{\n\t\t\tbase.GetComponent<Renderer>().material = originalMaterial;"
        if source.count(original) != 1:
            raise ValueError("Unexpected RandomColor initialization")
        source = source.replace(original, "var target = GetComponent<Renderer>();\n\t\tif (originalMaterial != null && target != null)\n\t\t{\n\t\t\ttarget.material = originalMaterial;")
    if name == "WigDisabler":
        # Unity calls OnEnable before Start on the newly activated hair object.
        lookup = "\t\t_mr = base.gameObject.GetComponent(typeof(MeshRenderer)) as MeshRenderer;\n"
        if source.count(lookup) != 1:
            raise ValueError("Unexpected hair renderer initialization")
        source = source.replace(lookup, "").replace("Object.DontDestroyOnLoad(this);",
            "_mr = GetComponent<MeshRenderer>();\n\t\tObject.DontDestroyOnLoad(this);")
    if name == "GuiResultsWinManager":
        call = "SoundManager.PlaySound(Camera.current.transform.position, "
        if source.count(call) != 5:
            raise ValueError("Unexpected victory sound sequence")
        source = source.replace(call, "PlayResultSound(")
        helper = """private static void PlayResultSound(SndId sound)
    {
        // The results sequence runs from Invoke, outside rendering callbacks.
        Camera camera = Camera.main;
        SoundManager.PlaySound(camera ? camera.transform.position : Vector3.zero, sound);
    }

    """
        source = source.replace("private void showScorePanel()", helper.replace("    ", "\t") + "private void showScorePanel()")
    if name in ("Particle", "test2"):
        source = source.replace(".particleEmitter", ".GetComponent<QuestLegacyEmitter>()")
    source = source.replace("Application.LoadLevel(", "UnityEngine.SceneManagement.SceneManager.LoadScene(")
    source = source.replace("Application.loadedLevelName", "UnityEngine.SceneManagement.SceneManager.GetActiveScene().name")
    # All scenes ship inside the install; the old Web Player stream has no
    # asynchronous download phase in a standalone Windows player.
    source = re.sub(r"Application\.GetStreamProgressForLevel\(([\w.]+)\)",
                    r"(Application.CanStreamedLevelBeLoaded(\1) ? 1f : 0f)", source)
    return port_windows22(name, port_windows19(name, port_pause19(name, source)))


def write_shader(out, shader_name, text):
    resource = f"QuestImageEffects/{shader_name}"
    asset = out / "CSharp/Resources" / (resource + ".shader")
    asset.parent.mkdir(parents=True, exist_ok=True)
    asset.write_text(text.rstrip() + "\n", encoding="utf-8", newline="\n")
    asset.with_suffix(".shader.meta").write_text(
        "fileFormatVersion: 2\nguid: " + guid("CSharp", resource) + "\nShaderImporter:\n  externalObjects: {}\n"
        "  defaultTextures: []\n  nonModifiableTextures: []\n  userData:\n  assetBundleName:\n  assetBundleVariant:\n",
        encoding="utf-8", newline="\n")
    return resource


def extract_shader_assets(name, source, out):
    if name == "StarWarsTransition":
        write_shader(out, "TransitionPlane", (HERE / "TransitionPlane.shader.txt").read_text(encoding="utf-8"))
    if name not in ("BlurEffect", "GlowEffect", "ImageEffects"):
        return source
    shaders = {}
    literals = re.compile(r'"Shader (?:\\.|[^"\\])*"')
    for match in list(literals.finditer(source)):
        text = json.loads(match.group())
        shader_name = re.match(r'^Shader "([^"]+)"', text)[1]
        # Unity's former rectangle texture used normalized sample coordinates
        # at these call sites; Unity 6 RenderTextures are two-dimensional.
        text = text.replace(", RECT)", ", 2D)").replace('Shader "' + shader_name + '"',
                                                      'Shader "Hidden/QuestR2D2/' + shader_name + '"', 1)
        resource = write_shader(out, shader_name, text)
        shaders[match.group()] = '"' + resource + '"'
    for literal, resource in shaders.items():
        source = source.replace(literal, resource)
    source = re.sub(r'new Material\((blurMatString|compositeMatString|"QuestImageEffects/\w+")\)',
                    r"new Material(Resources.Load<Shader>(\1))", source)
    # These shaders are now imported assets. Drop legacy disposal/hide operations
    # on their shader objects, retaining all material lifetime operations.
    source = re.sub(r'^\s*(?:Object\.DestroyImmediate\([^;]+\.shader\);|\w+(?:\[.+?\])?\.shader\.hideFlags = [^;]+;)$',
                    "", source, flags=re.M)
    return source


def generate(out):
    original = ROOT / "legacy/recovered-source"
    out.mkdir(parents=True, exist_ok=False)
    for family in ("CSharp", "UnityScript"):
        index = json.loads((original / (family + ".identity.json")).read_text(encoding="utf-8"))
        for file_name, digest in index["source_sha256_lf"].items():
            if file_name.startswith("Properties/"):
                continue
            relative = Path(file_name)
            source = (original / family / relative).read_text(encoding="utf-8")
            if hashlib.sha256(source.encode()).hexdigest() != digest:
                raise ValueError(f"Original source has changed: {family}/{file_name}")
            name = relative.stem
            if family == "CSharp":
                source = adapt(name, source)
            source = normalize_source(name, source)
            source = extract_shader_assets(name, source, out)
            output = out / family / relative
            output.parent.mkdir(parents=True, exist_ok=True)
            output.write_text(source, encoding="utf-8", newline="\n")
            meta = "fileFormatVersion: 2\nguid: " + guid(family, name) + """
MonoImporter:
  externalObjects: {}
  serializedVersion: 2
  defaultReferences: []
  executionOrder: 0
  icon: {instanceID: 0}
  userData:
  assetBundleName:
  assetBundleVariant:
"""
            output.with_suffix(".cs.meta").write_text(meta, encoding="utf-8", newline="\n")
    # FPSWalker and SmoothFollow exist under the same names in both original
    # assemblies. UnityScript is independent of the C# assembly.
    asm = out / "UnityScript/eba9dc3acbb3a431f86d8b60d20f4fca.asmdef"
    asm.write_text(json.dumps({"name": asm.stem, "autoReferenced": False}, indent=2) + "\n", encoding="utf-8", newline="\r\n")
    asm.with_suffix(".asmdef.meta").write_text(
        "fileFormatVersion: 2\nguid: " + guid("UnityScript", "assembly-definition") +
        "\nAssemblyDefinitionImporter:\n  externalObjects: {}\n  userData:\n  assetBundleName:\n  assetBundleVariant:\n",
        encoding="utf-8", newline="\n")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--out", type=Path, default=ROOT / "unity-project/Assets/Recovered/Scripts")
    generate(parser.parse_args().out)
