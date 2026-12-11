public class Characters
{
	public const int NONE = -1;

	public const int OBIWAN = 0;

	public const int ANAKIN = 1;

	public const int ASAJJ = 2;

	public const int DOOKU = 3;

	public const int CHAR_COUNT = 4;

	public static string GetFirstName(int charNum)
	{
		switch (charNum)
		{
		case 0:
			return Strings.Get(StringConsts.OBIWAN_FN);
		case 1:
			return Strings.Get(StringConsts.ANAKIN_FN);
		case 2:
			return Strings.Get(StringConsts.ASAJJ_FN);
		case 3:
			return Strings.Get(StringConsts.DOOKU_FN);
		default:
			return string.Empty;
		}
	}

	public static string GetLastName(int charNum)
	{
		switch (charNum)
		{
		case 0:
			return Strings.Get(StringConsts.OBIWAN_LN);
		case 1:
			return Strings.Get(StringConsts.ANAKIN_LN);
		case 2:
			return Strings.Get(StringConsts.ASAJJ_LN);
		case 3:
			return Strings.Get(StringConsts.DOOKU_LN);
		default:
			return string.Empty;
		}
	}
}
