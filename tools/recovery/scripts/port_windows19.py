"""Windows campaign ownership, droid damage and offline mission map."""
from textwrap import indent


def once(source, before, after):
    if source.count(before) != 1:
        raise ValueError(f"Unexpected source near {before!r}")
    return source.replace(before, after)


def port_windows19(name, source):
    if name == "SceneMasterFG":
        # A profile is in memory until the player exits. Serializing individual
        # writes cannot stop a second, stale copy from rolling back progress.
        source = once(source, "\tprivate void Awake()", """	// Keep the handle rooted for the lifetime of this process. The lock file
	// stays in place. Windows releases the handle even on abnormal exit.
	private static System.IO.FileStream campaignSession;
	private bool campaignBlocked;
	private string campaignFailure;

	private bool TryOpenCampaign()
	{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
		if (campaignSession == null)
		{
			try
			{
				campaignSession = QuestR2D2.Persistence.CampaignProfileStore.OpenSession(
					LegoBackEnd.CampaignDirectory, Application.persistentDataPath);
				Debug.Log("[CampaignSession] acquired");
			}
			catch (Exception error) when (error is System.IO.IOException || error is UnauthorizedAccessException
				|| error is System.IO.InvalidDataException || error is NotSupportedException)
			{
				campaignFailure = error is System.IO.InvalidDataException || error is NotSupportedException
					? "Cannot read this campaign. Check Saves and your previous LocalLow files."
					: "Close any other copy and check that the game can write to Saves.";
				Debug.LogWarning("[CampaignSession] blocked (" + error.GetType().Name + ")");
				return false;
			}
		}
#endif
		return true;
	}

	private void Awake()""")
        source = once(source, "\t\t_instance = this;", """		if (!TryOpenCampaign())
		{
			campaignBlocked = true;
			if (preloaderObj != null) preloaderObj.SetActive(false);
			if (Application.isBatchMode)
			{
				enabled = false;
				Application.Quit(19);
			}
			return;
		}
		_instance = this;""")
        for method in ("Start", "Update"):
            anchor = f"\tprivate void {method}()\n\t{{\n"
            source = once(source, anchor, anchor + "\t\tif (campaignBlocked) return;\n")
        anchor = "\tprivate void OnGUI()\n\t{\n"
        return once(source, anchor, anchor + r"""		if (campaignBlocked)
		{
			float x = Screen.width * 0.5f;
			float y = Screen.height * 0.5f;
			GUI.Box(new Rect(x - 235, y - 54, 470, 108),
				"Campaign unavailable\n" + campaignFailure);
			if (GUI.Button(new Rect(x - 55, y + 6, 110, 32), "Quit")) Application.Quit(19);
			return;
		}
""")
    if name == "BattleDroid":
        return once(source, "Mathf.Clamp(_lifeEnergy - Convert.ToInt32(damage), 0, 100)",
                    "Mathf.Clamp(_lifeEnergy - Convert.ToInt32(damage), 0, initialLifeEnery)")
    if name == "DroidDeath":
        # Use the same hostility check for kill credit and crystal drops.
        start = source.index("\t\tswitch (_sm.droidType)")
        end = source.index("\t\tif (PlayerStateMaster.instance.team != _sm.GetTeam())", start)
        spawn = source.index("\t\t\tObject.Instantiate(_sm.blueDiamond,", end)
        return source[:start] + source[end:spawn] + indent(source[start:end], "\t") + source[spawn:]
    if name == "GuiLevelGridManager":
        start = source.index("\t\t_accumTime += Time.deltaTime;")
        end = source.index("\t\tif (!hotspotsEnabled)", start)
        source = source[:start] + source[end:]
        source = once(source, "\tprivate float _accumTime;\n\n", "")
        source = once(source, "\t\t_accumTime = 0f;\n", "")
        anchor = "\t\tTimeGroup = RoundHours.Parent.Parent;"
        source = once(source, anchor, anchor + """
		// Reuse the original panel and tooltip area for the local campaign.
		RoundMins.Parent.enabled = false;
		foreach (GuiLabel label in RoundHours.Parent.GetComponentsInChildren<GuiLabel>(true))
		{
			if (label != RoundHours) label.enabled = false;
		}
		RoundHours.Parent.HorizontalPositioning = GuiObject.HorizontalPosition.Center;
		RoundHours.Parent.x = 0;
		RoundHours.Parent.width = TimeGroup.width;
		RoundHours.HorizontalPositioning = GuiObject.HorizontalPosition.Center;
		RoundHours.x = 0;
		RoundHours.width = TimeGroup.width;
		RoundHours.GUIStyle.alignment = TextAnchor.MiddleCenter;""")
        return once(source, """		RoundDays.text = Grid.GetLeftTimeInDays();
		RoundHours.text = Grid.GetLeftTimeHours();
		RoundMins.text = Grid.GetLeftTimeMins();
		if (PlayerSession.selectedCharacter != -1)
		{""", """		RoundDays.text = "MISSIONS";
		RoundHours.text = "";
		if (PlayerSession.selectedCharacter != -1)
		{
			CharacterProgress hero = PlayerSession.characterPrg[PlayerSession.selectedCharacter];
			RoundHours.text = hero.GetWonLevelCount() + " / " + hero.levelProgress.Length;""")
    if name == "Strings":
        anchor = "\t\ttry\n\t\t{\n\t\t\treturn _strs[(int)stringId];"
        return once(source, anchor, r"""		switch (stringId)
		{
		case StringConsts.ROUND_TIME:
			return "MISSIONS WON WITH THIS CHARACTER";
		case StringConsts.LS_GLOBAL_SCORE:
			return "LOCAL LIGHT SIDE SCORE";
		case StringConsts.DS_GLOBAL_SCORE:
			return "LOCAL DARK SIDE SCORE";
		case StringConsts.LS_GLOBAL_PERC:
			return "LIGHT SIDE SHARE OF LOCAL POINTS";
		case StringConsts.DS_GLOBAL_PERC:
			return "DARK SIDE SHARE OF LOCAL POINTS";
		case StringConsts.GRID_HELP_TEXT:
			return "SELECT AN UNLOCKED SHIP OR PLANET TO OPEN THE MISSION BRIEFING.\n\nMISSIONS SHOWS HOW MANY LEVELS YOU HAVE WON WITH THIS CHARACTER.\n\nTHE BLUE AND RED SCORES ADD UP YOUR BEST RESULTS ON COMPLETED MISSIONS FOR EACH SIDE. THE PERCENTAGES SHOW EACH SIDE'S SHARE OF THE LOCAL TOTAL.";
		}
""" + anchor)
    return source
