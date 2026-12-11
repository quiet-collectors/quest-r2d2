using UnityEngine;

[ExecuteInEditMode]
public class AnimCameraPosition : Tweenable
{
	public const int PROFILE_NOT_LOGGED = 100;

	public const int OPTIONS_NOT_LOGGED = 101;

	public const int LEVEL_SELECTION_NOT_LOGGED = 102;

	public Transform CameraTarget;

	public Transform CameraSource;

	public easings easingInSkip;

	public easings easingOutSkip;

	public easings introEasing;

	public easings easing;

	public float introAnimDuration = 3f;

	public float animDuration = 1.5f;

	public Transform SpaceTarget;

	public Transform SpaceSource;

	public Transform CharacterSelectionTarget;

	public Transform CharacterSelectionSource;

	public Transform CharacterProfileTarget;

	public Transform CharacterProfileSource;

	public Transform LevelSelectionTarget;

	public Transform LevelSelectionSource;

	public Transform LevelSelectionGridTarget;

	public Transform LevelSelectionGridSource;

	public Transform LevelSelectedTarget;

	public Transform LevelSelectedSource;

	public Transform OptionsTarget;

	public Transform OptionsSource;

	public Transform OptionsZoomedTarget;

	public Transform OptionsZoomedSource;

	public Transform ProfileTarget;

	public Transform ProfileSource;

	public Transform ProfileZoomedTarget;

	public Transform ProfileZoomedSource;

	public Transform ObiwanTarget;

	public Transform ObiwanSource;

	public Transform AnakinTarget;

	public Transform AnakinSource;

	public Transform AsajjTarget;

	public Transform AsajjSource;

	public Transform DookuTarget;

	public Transform DookuSource;

	public Transform GameWinTarget;

	public Transform GameWinSource;

	private Vector3 SourcePositionStart;

	private Vector3 SourcePositionEnd;

	private Vector3 TargetPositionStart;

	private Vector3 TargetPositionEnd;

	private bool tweening;

	private void Awake()
	{
	}

	private void Start()
	{
		t = new Tween(this);
		SourcePositionStart = (SourcePositionEnd = SpaceSource.position);
		TargetPositionStart = (TargetPositionEnd = SpaceTarget.position);
		t.duration = animDuration;
		t.func = getEasingFunction((int)easing);
		t.rewind();
	}

	private void Update()
	{
		update();
		if (Application.isPlaying && tweening)
		{
			CameraSource.position = Vector3.Lerp(SourcePositionStart, SourcePositionEnd, value);
			CameraTarget.position = Vector3.Lerp(TargetPositionStart, TargetPositionEnd, value);
		}
		CameraSource.transform.LookAt(CameraTarget);
	}

	public void resetCameraPosition()
	{
		CameraSource.position = SpaceSource.position;
		CameraTarget.position = SpaceTarget.position;
		tweening = true;
	}

	public void goToSection(object sender, int section)
	{
		goToSection(section);
	}

	public void goToSection(int section)
	{
		switch (section)
		{
		case 2:
		case 100:
		case 101:
			SoundManager.PlaySound(SndId.SND_GUI_PAN_LEFT_RITE);
			break;
		case 0:
		case 5:
		case 7:
			SoundManager.PlaySound(SndId.SND_GUI_PAN_IN_OUT);
			break;
		}
		t.func = getEasingFunction((int)easing);
		t.duration = animDuration;
		switch (section)
		{
		case 10:
			t.func = getEasingFunction((int)introEasing);
			t.duration = introAnimDuration;
			SourcePositionEnd = CharacterSelectionSource.position;
			TargetPositionEnd = CharacterSelectionTarget.position;
			break;
		case 2:
			SourcePositionEnd = LevelSelectionSource.position;
			TargetPositionEnd = LevelSelectionTarget.position;
			break;
		case 5:
			SourcePositionEnd = LevelSelectionGridSource.position;
			TargetPositionEnd = LevelSelectionGridTarget.position;
			break;
		case 1:
			SourcePositionEnd = CharacterSelectionSource.position;
			TargetPositionEnd = CharacterSelectionTarget.position;
			break;
		case 3:
			SourcePositionEnd = OptionsSource.position;
			TargetPositionEnd = OptionsTarget.position;
			break;
		case 4:
			SourcePositionEnd = ProfileSource.position;
			TargetPositionEnd = ProfileTarget.position;
			break;
		case 6:
			SourcePositionEnd = ProfileZoomedSource.position;
			TargetPositionEnd = ProfileZoomedTarget.position;
			break;
		case 7:
			SourcePositionEnd = OptionsZoomedSource.position;
			TargetPositionEnd = OptionsZoomedTarget.position;
			break;
		case 8:
			SourcePositionEnd = LevelSelectedSource.position;
			TargetPositionEnd = LevelSelectedTarget.position;
			break;
		case 9:
			SourcePositionEnd = CharacterProfileSource.position;
			TargetPositionEnd = CharacterProfileTarget.position;
			break;
		case 100:
			t.func = getEasingFunction((int)easingInSkip);
			t.duration = 0.5f;
			SourcePositionEnd = ProfileSource.position;
			TargetPositionEnd = ProfileTarget.position;
			break;
		case 101:
			t.func = getEasingFunction((int)easingOutSkip);
			t.duration = 1f;
			SourcePositionEnd = OptionsSource.position;
			TargetPositionEnd = OptionsTarget.position;
			break;
		case 102:
			t.func = getEasingFunction((int)easingOutSkip);
			t.duration = 1f;
			SourcePositionEnd = LevelSelectionSource.position;
			TargetPositionEnd = LevelSelectionTarget.position;
			break;
		case 11:
			t.func = getEasingFunction((int)introEasing);
			t.duration = introAnimDuration;
			SourcePositionEnd = ObiwanSource.position;
			TargetPositionEnd = ObiwanTarget.position;
			break;
		case 12:
			t.func = getEasingFunction((int)introEasing);
			t.duration = introAnimDuration;
			SourcePositionEnd = AnakinSource.position;
			TargetPositionEnd = AnakinTarget.position;
			break;
		case 13:
			t.func = getEasingFunction((int)introEasing);
			t.duration = introAnimDuration;
			SourcePositionEnd = AsajjSource.position;
			TargetPositionEnd = AsajjTarget.position;
			break;
		case 14:
			t.func = getEasingFunction((int)introEasing);
			t.duration = introAnimDuration;
			SourcePositionEnd = DookuSource.position;
			TargetPositionEnd = DookuTarget.position;
			break;
		case 15:
			t.func = getEasingFunction((int)introEasing);
			t.duration = introAnimDuration;
			SourcePositionEnd = GameWinSource.position;
			TargetPositionEnd = GameWinTarget.position;
			break;
		default:
			t.func = getEasingFunction((int)introEasing);
			t.duration = introAnimDuration;
			SourcePositionEnd = SpaceSource.position;
			TargetPositionEnd = SpaceTarget.position;
			break;
		}
		SourcePositionStart = CameraSource.position;
		TargetPositionStart = CameraTarget.position;
		t.begin = 0f;
		t.finish = 1f;
		start();
	}

	public void setSection(int section)
	{
		goToSection(section);
		t.fforward();
	}

	public void setSectionInEditor(int section)
	{
		switch (section)
		{
		case 2:
			CameraSource.position = LevelSelectionSource.position;
			CameraTarget.position = LevelSelectionTarget.position;
			break;
		case 5:
			CameraSource.position = LevelSelectionGridSource.position;
			CameraTarget.position = LevelSelectionGridTarget.position;
			break;
		case 1:
			CameraSource.position = CharacterSelectionSource.position;
			CameraTarget.position = CharacterSelectionTarget.position;
			break;
		case 3:
			CameraSource.position = OptionsSource.position;
			CameraTarget.position = OptionsTarget.position;
			break;
		case 4:
			CameraSource.position = ProfileSource.position;
			CameraTarget.position = ProfileTarget.position;
			break;
		case 6:
			CameraSource.position = ProfileZoomedSource.position;
			CameraTarget.position = ProfileZoomedTarget.position;
			break;
		case 7:
			CameraSource.position = OptionsZoomedSource.position;
			CameraTarget.position = OptionsZoomedTarget.position;
			break;
		case 8:
			CameraSource.position = LevelSelectedSource.position;
			CameraTarget.position = LevelSelectedTarget.position;
			break;
		case 9:
			CameraSource.position = CharacterProfileSource.position;
			CameraTarget.position = CharacterProfileTarget.position;
			break;
		case 11:
			CameraSource.position = ObiwanSource.position;
			CameraTarget.position = ObiwanTarget.position;
			break;
		case 12:
			CameraSource.position = AnakinSource.position;
			CameraTarget.position = AnakinTarget.position;
			break;
		case 13:
			CameraSource.position = AsajjSource.position;
			CameraTarget.position = AsajjTarget.position;
			break;
		case 14:
			CameraSource.position = DookuSource.position;
			CameraTarget.position = DookuTarget.position;
			break;
		case 15:
			CameraSource.position = GameWinSource.position;
			CameraTarget.position = GameWinTarget.position;
			break;
		default:
			CameraSource.position = SpaceSource.position;
			CameraTarget.position = SpaceTarget.position;
			break;
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.green;
		Vector3 position = CameraTarget.position;
		Vector3 size = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position, size);
		Gizmos.DrawLine(CameraSource.position, CameraTarget.position);
		Gizmos.color = Color.blue;
		Gizmos.DrawIcon(SpaceSource.position, "camera");
		Vector3 position2 = SpaceTarget.position;
		Vector3 size2 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position2, size2);
		Gizmos.DrawLine(SpaceSource.position, SpaceTarget.position);
		Gizmos.color = Color.blue;
		Gizmos.DrawIcon(CharacterSelectionSource.position, "camera1");
		Vector3 position3 = CharacterSelectionTarget.position;
		Vector3 size3 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position3, size3);
		Gizmos.DrawLine(CharacterSelectionSource.position, CharacterSelectionTarget.position);
		Gizmos.color = Color.blue;
		Gizmos.DrawIcon(CharacterProfileSource.position, "camera");
		Vector3 position4 = CharacterProfileTarget.position;
		Vector3 size4 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position4, size4);
		Gizmos.DrawLine(CharacterProfileSource.position, CharacterProfileTarget.position);
		Gizmos.color = Color.blue;
		Gizmos.DrawIcon(LevelSelectionSource.position, "camera2");
		Vector3 position5 = LevelSelectionTarget.position;
		Vector3 size5 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position5, size5);
		Gizmos.DrawLine(LevelSelectionSource.position, LevelSelectionTarget.position);
		Gizmos.color = Color.blue;
		Gizmos.DrawIcon(LevelSelectionGridSource.position, "camera");
		Vector3 position6 = LevelSelectionGridTarget.position;
		Vector3 size6 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position6, size6);
		Gizmos.DrawLine(LevelSelectionGridSource.position, LevelSelectionGridTarget.position);
		Gizmos.color = Color.red;
		Gizmos.DrawIcon(LevelSelectedSource.position, "camera");
		Vector3 position7 = LevelSelectedTarget.position;
		Vector3 size7 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position7, size7);
		Gizmos.DrawLine(LevelSelectedSource.position, LevelSelectedTarget.position);
		Gizmos.color = Color.blue;
		Gizmos.DrawIcon(ProfileSource.position, "camera3");
		Vector3 position8 = ProfileTarget.position;
		Vector3 size8 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position8, size8);
		Gizmos.DrawLine(ProfileSource.position, ProfileTarget.position);
		Gizmos.color = Color.red;
		Gizmos.DrawIcon(ProfileZoomedSource.position, "camera3");
		Vector3 position9 = ProfileZoomedTarget.position;
		Vector3 size9 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position9, size9);
		Gizmos.DrawLine(ProfileZoomedSource.position, ProfileZoomedTarget.position);
		Gizmos.color = Color.blue;
		Gizmos.DrawIcon(OptionsSource.position, "camera4");
		Vector3 position10 = OptionsTarget.position;
		Vector3 size10 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position10, size10);
		Gizmos.DrawLine(OptionsSource.position, OptionsTarget.position);
		Gizmos.color = Color.red;
		Gizmos.DrawIcon(OptionsZoomedSource.position, "camera4");
		Vector3 position11 = OptionsZoomedTarget.position;
		Vector3 size11 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position11, size11);
		Gizmos.DrawLine(OptionsZoomedSource.position, OptionsZoomedTarget.position);
		Gizmos.color = Color.yellow;
		Gizmos.DrawIcon(ObiwanSource.position, "camera");
		Vector3 position12 = ObiwanTarget.position;
		Vector3 size12 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position12, size12);
		Gizmos.DrawLine(ObiwanSource.position, ObiwanTarget.position);
		Gizmos.color = Color.yellow;
		Gizmos.DrawIcon(AnakinSource.position, "camera");
		Vector3 position13 = AnakinTarget.position;
		Vector3 size13 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position13, size13);
		Gizmos.DrawLine(AnakinSource.position, AnakinTarget.position);
		Gizmos.color = Color.yellow;
		Gizmos.DrawIcon(AsajjSource.position, "camera");
		Vector3 position14 = AsajjTarget.position;
		Vector3 size14 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position14, size14);
		Gizmos.DrawLine(AsajjSource.position, AsajjTarget.position);
		Gizmos.color = Color.yellow;
		Gizmos.DrawIcon(DookuSource.position, "camera");
		Vector3 position15 = DookuTarget.position;
		Vector3 size15 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position15, size15);
		Gizmos.DrawLine(DookuSource.position, DookuTarget.position);
		Gizmos.color = Color.yellow;
		Gizmos.DrawIcon(GameWinSource.position, "camera");
		Vector3 position16 = GameWinTarget.position;
		Vector3 size16 = new Vector3(0.25f, 0.25f, 0.25f);
		Gizmos.DrawCube(position16, size16);
		Gizmos.DrawLine(GameWinSource.position, GameWinTarget.position);
	}
}
