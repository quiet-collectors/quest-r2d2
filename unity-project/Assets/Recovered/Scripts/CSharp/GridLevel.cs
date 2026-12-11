using UnityEngine;

public class GridLevel : Tweenable
{
	private GridMissionNum MissionNum;

	public Vector3 positionTo;

	public Vector3 positionFrom;

	public float positionToDuration;

	public float positionFromDuration;

	public float positionToDelay;

	public float positionFromDelay;

	public GameObject hotspot;

	private Vector3 sizeOriginal;

	private Vector3 rotationOriginal;

	private Vector3 rotationSelected;

	public Vector3 sizeSelected;

	public Vector3 positionSelected;

	public easings easingTo;

	public easings easingFrom;

	public bool modifiedOnStart;

	private Vector3 sizeStart;

	private Vector3 sizeEnd;

	private Vector3 rotationStart;

	private Vector3 rotationEnd;

	private Vector3 positionStart;

	private Vector3 positionEnd;

	private Vector3 positionOriginal;

	public int levelID;

	public int levelStatus;

	public int levelConqueror;

	public GuiTexture iconBronce;

	public GuiTexture iconSilver;

	public GuiTexture iconGold;

	public GuiTexture iconDarkSide;

	public GuiTexture iconLightSide;

	public GuiTexture iconLocked;

	public GuiTexture iconComingSoon;

	public GuiLabel tipAvailableLabel;

	public GuiLabel tipConqueredLabel;

	public GuiLabel tipNALabel;

	private GuiLevelTip tipAvailable;

	private GuiLevelTipExt tipConquered;

	private GuiLevelTip tipNA;

	public GameObject objectGo;

	public Material proyectedMaterial;

	public Material realMaterial;

	public double scoreLightSide;

	public double scoreDarkSide;

	private bool animatingToSelected;

	public GuiGroup darkSidePoints;

	public GuiBox darkSideShade;

	public GuiGroup lightSidePoints;

	public GuiBox lightSideShade;

	public GridLevel()
	{
		ref Vector3 reference = ref positionTo;
		reference = new Vector3(0f, 0f, 0f);
		positionTo = positionTo;
		ref Vector3 reference2 = ref positionFrom;
		reference2 = new Vector3(0f, 0f, 0f);
		positionFrom = positionFrom;
		positionToDuration = 0.5f;
		positionFromDuration = 0.5f;
		ref Vector3 reference3 = ref rotationSelected;
		reference3 = new Vector3(0f, 0f, 0f);
		rotationSelected = rotationSelected;
		ref Vector3 reference4 = ref sizeSelected;
		reference4 = new Vector3(5f, 5f, 5f);
		sizeSelected = sizeSelected;
		ref Vector3 reference5 = ref positionSelected;
		reference5 = new Vector3(0f, 0.25f, 0f);
		positionSelected = positionSelected;
		modifiedOnStart = true;
	}

	private void Awake()
	{
		MissionNum = base.gameObject.GetComponentInChildren(typeof(GridMissionNum)) as GridMissionNum;
		resetGui();
		t = new Tween(this);
		positionOriginal = base.gameObject.transform.localPosition;
		sizeOriginal = base.gameObject.transform.localScale;
		rotationOriginal = base.gameObject.transform.localRotation.eulerAngles;
		ref Vector3 reference = ref positionFrom;
		reference = new Vector3(positionOriginal.x, positionFrom.y, positionOriginal.z);
		ref Vector3 reference2 = ref positionTo;
		reference2 = new Vector3(positionOriginal.x, positionTo.y, positionOriginal.z);
		if (modifiedOnStart)
		{
			positionStart = (positionEnd = positionFrom);
		}
		else
		{
			positionStart = (positionEnd = positionOriginal);
		}
		t.duration = positionToDuration;
		t.func = getEasingFunction((int)easingTo);
		t.rewind();
		Update();
	}

	private void resetGui()
	{
		tipAvailable = (GuiLevelTip)tipAvailableLabel.Parent;
		if (tipConqueredLabel != null)
		{
			tipConquered = (GuiLevelTipExt)tipConqueredLabel.Parent;
		}
		tipNA = (GuiLevelTip)tipNALabel.Parent;
		iconBronce.visible = false;
		iconSilver.visible = false;
		iconGold.visible = false;
		iconLocked.visible = false;
		iconComingSoon.visible = false;
		MissionNum.visible = false;
		MissionNum.textObject.text = levelID.ToString();
		MissionNum.NewObj.visible = false;
		if (iconDarkSide != null)
		{
			iconDarkSide.visible = false;
		}
		if (iconLightSide != null)
		{
			iconLightSide.visible = false;
		}
		tipAvailable.visible = false;
		if (tipConquered != null)
		{
			tipConquered.visible = false;
		}
		tipNA.visible = false;
	}

	private void Update()
	{
		update();
		base.gameObject.transform.localPosition = Vector3.Lerp(positionStart, positionEnd, value);
		if (animatingToSelected)
		{
			base.gameObject.transform.localEulerAngles = Vector3.Lerp(rotationStart, rotationEnd, value);
			base.gameObject.transform.localScale = Vector3.Lerp(sizeStart, sizeEnd, value);
		}
	}

	public void goToPosition(string id)
	{
		if (base.name == id)
		{
			if (positionToDelay > 0f)
			{
				CancelInvoke();
				Invoke("startToAnim", positionToDelay);
			}
			else
			{
				startToAnim();
			}
		}
	}

	private void startToAnim()
	{
		animatingToSelected = false;
		t.begin = 0f;
		t.finish = 1f;
		t.duration = positionToDuration;
		t.func = getEasingFunction((int)easingTo);
		positionStart = positionFrom;
		positionEnd = positionTo;
		start();
	}

	public void goToPosition()
	{
		goToPosition(base.name);
	}

	public void setPosition(string id)
	{
		if (base.name == id)
		{
			goToPosition(id);
			t.fforward();
		}
	}

	public void setPosition()
	{
		setPosition(base.name);
	}

	public void comeFromPosition(string id)
	{
		if (base.name == id)
		{
			if (positionFromDelay > 0f)
			{
				CancelInvoke();
				Invoke("startFromAnim", positionFromDelay);
			}
			else
			{
				startFromAnim();
			}
		}
	}

	public void comeFromPosition()
	{
		comeFromPosition(base.name);
	}

	public void setVisible(bool visible)
	{
		base.transform.gameObject.SetActiveRecursively(visible);
	}

	private void startFromAnim()
	{
		animatingToSelected = false;
		if (t == null)
		{
			Debug.Log("Warning t is null. Prevent a browser crash.");
			return;
		}
		t.begin = 0f;
		t.finish = 1f;
		t.duration = positionFromDuration;
		t.func = getEasingFunction((int)easingFrom);
		positionStart = positionTo;
		positionEnd = positionFrom;
		start();
	}

	public void goToSelected()
	{
		animatingToSelected = true;
		if (t == null)
		{
			Debug.Log("Warning t is null. Prevent a browser crash.");
			return;
		}
		t.begin = 0f;
		t.finish = 1f;
		t.duration = positionToDuration;
		t.func = getEasingFunction((int)easingTo);
		positionStart = positionFrom;
		positionEnd = positionSelected;
		rotationStart = rotationOriginal;
		rotationEnd = rotationSelected;
		sizeStart = sizeOriginal;
		sizeEnd = sizeSelected;
		start();
	}

	public void comeFromSelected()
	{
		animatingToSelected = true;
		if (t == null)
		{
			Debug.Log("Warning t is null. Prevent a browser crash.");
			return;
		}
		t.begin = 0f;
		t.finish = 1f;
		t.duration = positionFromDuration;
		t.func = getEasingFunction((int)easingFrom);
		positionStart = positionSelected;
		positionEnd = positionFrom;
		rotationStart = rotationSelected;
		rotationEnd = rotationOriginal;
		sizeStart = sizeSelected;
		sizeEnd = sizeOriginal;
		start();
	}

	public void setStatus(int status, int conqueror, AchievementType at, bool backend)
	{
		resetGui();
		levelStatus = status;
		levelConqueror = conqueror;
		switch (status)
		{
		case 1:
			tipNALabel.text = Strings.Get(StringConsts.LOCKED);
			tipNA.visible = true;
			iconLocked.visible = true;
			objectGo.GetComponent<Renderer>().material = proyectedMaterial;
			return;
		case 2:
			tipNALabel.text = Strings.Get(StringConsts.COMING_SOON);
			tipNA.visible = true;
			iconComingSoon.visible = true;
			objectGo.GetComponent<Renderer>().material = proyectedMaterial;
			return;
		}
		MissionNum.visible = true;
		if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[levelID - 1].levelScore == 0)
		{
			MissionNum.NewObj.visible = true;
		}
		objectGo.GetComponent<Renderer>().material = realMaterial;
		if (backend)
		{
			tipConquered.LightScore.text = scoreLightSide + "%";
			tipConquered.DarkScore.text = scoreDarkSide + "%";
			switch (levelConqueror)
			{
			case 0:
				tipConqueredLabel.text = Strings.Get(StringConsts.MISSION) + " " + levelID;
				tipConquered.visible = true;
				iconLightSide.visible = true;
				tipConquered.BgObject.color = tipConquered.republicColor;
				break;
			case 1:
				tipConqueredLabel.text = Strings.Get(StringConsts.MISSION) + " " + levelID;
				tipConquered.visible = true;
				iconDarkSide.visible = true;
				tipConquered.BgObject.color = tipConquered.separatistColor;
				break;
			default:
				tipConqueredLabel.text = Strings.Get(StringConsts.MISSION) + " " + levelID;
				tipConquered.visible = true;
				tipConquered.BgObject.color = tipConquered.neutralColor;
				break;
			}
			iconBronce.visible = at == AchievementType.BRONZE;
			iconSilver.visible = at == AchievementType.SILVER;
			iconGold.visible = at == AchievementType.GOLD;
		}
		else
		{
			tipConqueredLabel.text = Strings.Get(StringConsts.MISSION) + " " + levelID;
			tipConquered.visible = true;
			tipConquered.BgObject.color = tipConquered.neutralColor;
			darkSidePoints.visible = false;
			darkSideShade.visible = false;
			lightSidePoints.visible = false;
			lightSideShade.visible = false;
		}
	}

	public void playOver()
	{
		BroadcastMessage("goToColor", "Tip", SendMessageOptions.DontRequireReceiver);
	}

	public void playOut()
	{
		BroadcastMessage("comeFromColor", "Tip", SendMessageOptions.DontRequireReceiver);
	}

	public override void onMotionFinished(Tween tween)
	{
		base.gameObject.transform.localPosition = positionEnd;
		if (animatingToSelected)
		{
			base.gameObject.transform.localEulerAngles = rotationEnd;
			base.gameObject.transform.localScale = sizeEnd;
		}
		animatingToSelected = false;
	}

	public void editorSetPositionTo()
	{
		positionTo = base.gameObject.transform.localPosition;
	}

	public void editorSetPositionFrom()
	{
		positionFrom = base.gameObject.transform.localPosition;
	}

	public void editorShowPositionTo()
	{
		base.gameObject.transform.localPosition = positionTo;
	}

	public void editorShowPositionFrom()
	{
		base.gameObject.transform.localPosition = positionFrom;
	}

	public void editorSetRealMaterial()
	{
		realMaterial = objectGo.GetComponent<Renderer>().material;
	}
}
