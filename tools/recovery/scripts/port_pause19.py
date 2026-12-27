"""Windows game fixes for paused combat input and cheat feedback."""


def _replace(source, old, new):
    if source.count(old) != 1:
        raise ValueError(f"Unexpected pause input source near {old!r}")
    return source.replace(old, new)


def port_pause19(name, source):
    if name == "KeyCombo":
        read = "if (!comboComplete && Input.GetKeyDown(comboKeys[currentKey]))"
        source = _replace(source, read, """if (Options.OnPause)
		{
			// Input still runs while the combo's game-time clock is stopped.
			currentKey = 0;
			comboComplete = false;
			currentCooldown = cooldown;
			currentResetCooldown = resetCooldown;
			return;
		}
		""" + read)
    elif name == "PlayerStateMaster":
        source = _replace(source, "private int _reHealCounter;",
                          "private int _reHealCounter;\n\n\tpublic bool CanReHeal => _reHealCounter < MAX_REHEAL_NUM;")
        source = _replace(source, "if (_reHealCounter < 3)", "if (CanReHeal)")
    elif name == "CheatMaster":
        source = _replace(source, """public bool CheckCheat(string cheat)
	{""", """public bool CheckCheat(string cheat)
	{
		return CheckCheat(cheat, out _);
	}

	public bool CheckCheat(string cheat, out bool healLimitReached)
	{
		healLimitReached = false;""")
        test = "if (playerStateMaster.team == Team.REPUBLIC)"
        start = source.index("public bool CheckCheat(string cheat, out bool healLimitReached)")
        end = source.index("public bool HasCheatEnabled", start)
        source = source[:start] + _replace(source[start:end], test, """if (cheat == REHEAL && !playerStateMaster.CanReHeal)
				{
					healLimitReached = true;
					return false;
				}
				""" + test) + source[end:]
    elif name == "GuiPauseManager":
        source = _replace(source, """if (CheatMaster.instance.CheckCheat(cheatInputField.text))
		{
			cheatsMessage.text = Strings.Get(StringConsts.CHEATCODE_ACTIVATED);""",
                          """bool accepted = CheatMaster.instance.CheckCheat(cheatInputField.text, out bool healLimitReached);
		if (accepted || healLimitReached)
		{
			cheatsMessage.text = healLimitReached ? "REHEAL LIMIT REACHED" : Strings.Get(StringConsts.CHEATCODE_ACTIVATED);""")
        source = _replace(source, """cheatsButton.visible = true;
		cheatsPanel.visible = false;
		Interval.ClearInterval(hideCheatsId);
		GuiParameters.allowFullScreen = true;""",
                          """Interval.ClearInterval(hideCheatsId);
		hideCheats();""")
    return source
