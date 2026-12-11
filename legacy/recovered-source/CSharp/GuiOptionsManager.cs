using UnityEngine;

public class GuiOptionsManager : MonoBehaviour
{
	public static GuiOptionsManager instance;

	public AnimColorFromTo contentsAnim;

	public AnimColorFromTo backgroundAnim;

	public Color republicColor;

	public Color separatistColor;

	public GuiHorizontalSlider masterSlider;

	public GuiHorizontalSlider musicSlider;

	public GuiHorizontalSlider fxSlider;

	private bool settingVolumes;

	public GuiSpecialButton BackButton;

	private GuiObject obj;

	public GuiOptionsManager()
	{
		ref Color reference = ref republicColor;
		reference = new Color(0.141f, 0.718f, 0.933f, 1f);
		republicColor = republicColor;
		ref Color reference2 = ref separatistColor;
		reference2 = new Color(1f, 0.146f, 0.146f, 1f);
		separatistColor = separatistColor;
		base._002Ector();
	}

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		obj.visible = false;
		BackButton.MouseEvent += BackButtonHandle;
	}

	private void BackButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			BackButton.playOverAnim();
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BackButton.playOutAnim();
			break;
		case MouseInteraction.MouseUp:
			CancelInvoke();
			BackButton.MouseEnabled = false;
			GuiMainMenuManager.instance.goToSection(3);
			break;
		}
	}

	private void reset()
	{
		colorizeGui();
		settingVolumes = true;
	}

	public void Show(object sender, int num)
	{
		Show();
	}

	public void Show()
	{
		masterSlider.currentValue = SoundManager.MasterVolume;
		musicSlider.currentValue = SoundManager.MusicVolume;
		fxSlider.currentValue = SoundManager.FxVolume;
		obj.visible = true;
		reset();
		showBackground();
	}

	public void Hide()
	{
		settingVolumes = false;
		contentsAnim.comeFromColor(contentsAnim.name);
		Invoke("hideBackGround", 0.5f);
	}

	private void showSection(GuiObject obj)
	{
		BroadcastMessage("goToColor", obj.name);
		obj.visible = true;
	}

	private void hideSection(GuiObject obj)
	{
		obj.visible = false;
	}

	private void hideBackGround()
	{
		backgroundAnim.comeFromColor(backgroundAnim.name);
		Invoke("OnHidden", 0.5f);
	}

	private void OnHidden()
	{
		obj.visible = false;
	}

	private void showBackground()
	{
		backgroundAnim.goToColor(backgroundAnim.name);
		Invoke("showContents", 0.5f);
	}

	private void showContents()
	{
		BackButton.MouseEnabled = true;
		contentsAnim.goToColor(contentsAnim.name);
	}

	private void colorizeGui()
	{
		BroadcastMessage("setTeamColor", PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter), SendMessageOptions.DontRequireReceiver);
	}

	private void Update()
	{
		if (settingVolumes)
		{
			SoundManager.MasterVolume = masterSlider.currentValue;
			SoundManager.MusicVolume = musicSlider.currentValue;
			SoundManager.FxVolume = fxSlider.currentValue;
		}
	}
}
