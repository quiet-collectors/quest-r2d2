using System.Text;

public class LegoEncryptionSystem
{
	private static char[] _b64Chars = new char[64]
	{
		'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J',
		'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T',
		'U', 'V', 'W', 'X', 'Y', 'Z', 'a', 'b', 'c', 'd',
		'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n',
		'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x',
		'y', 'z', '0', '1', '2', '3', '4', '5', '6', '7',
		'8', '9', '+', '/'
	};

	private static string _encryptionKeySW = "17F4F048-3DCB-4146-8E0C-2076E37A18E0";

	private static int[] _b64Lookup;

	private static int[] buildB64Lookup()
	{
		int[] array = new int[256];
		for (int i = 0; i < _b64Chars.Length; i++)
		{
			array[(uint)_b64Chars[i]] = i;
		}
		return array;
	}

	private static string utf8Encode(string str)
	{
		string text = "";
		foreach (char c in str)
		{
			if (c < '\u0080')
			{
				text += char.ConvertFromUtf32(c);
			}
			else if (c > '\u007f' && c < 'ࠀ')
			{
				text += char.ConvertFromUtf32(((int)c >> 6) | 0xC0);
				text += char.ConvertFromUtf32((c & 0x3F) | 0x80);
			}
			else
			{
				text += char.ConvertFromUtf32(((int)c >> 12) | 0xE0);
				text += char.ConvertFromUtf32((((int)c >> 6) & 0x3F) | 0x80);
				text += char.ConvertFromUtf32((c & 0x3F) | 0x80);
			}
		}
		return text;
	}

	private static string utf8Decode(string utftext)
	{
		string text = "";
		int num = 0;
		while (num < utftext.Length)
		{
			int num2 = utftext[num];
			if (num2 < 128)
			{
				text += (char)num2;
				num++;
			}
			else if (num2 > 193 && num2 <= 223)
			{
				int num3 = utftext[num + 1];
				num2 = (num2 & 0x1F) << 6;
				num3 &= 0x3F;
				text += (char)(num2 | num3);
				num += 2;
			}
			else if (num2 >= 224 && num2 <= 239)
			{
				int num3 = utftext[num + 1];
				int num4 = utftext[num + 2];
				num2 = (num2 & 0xF) << 12;
				num3 = (num3 & 0x3F) << 6;
				num4 &= 0x3F;
				text += (char)(num2 | num3 | num4);
				num += 3;
			}
			else if (num2 >= 240 && num2 <= 244)
			{
				int num3 = utftext[num + 1];
				int num4 = utftext[num + 2];
				int num5 = utftext[num + 3];
				num2 = (num2 & 7) << 18;
				num3 = (num3 & 0x3F) << 12;
				num4 = (num4 & 0x3F) << 6;
				num5 &= 0x3F;
				text += (char)(num2 | num3 | num4 | num5);
				num += 4;
			}
		}
		return text;
	}

	private static string decodeBase64(string input, string key)
	{
		string text = "";
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		for (int i = 0; i < input.Length; i += 4)
		{
			num3 = _b64Lookup[(uint)input[i]];
			num4 = _b64Lookup[(uint)input[i + 1]];
			num5 = _b64Lookup[(uint)input[i + 2]];
			num6 = _b64Lookup[(uint)input[i + 3]];
			num2 = ((num3 << 2) & 0xFF) | (num4 >> 4);
			text += char.ConvertFromUtf32(num2 ^ key[num % key.Length]);
			num++;
			if (input[i + 2] != '=')
			{
				num2 = ((num4 << 4) & 0xFF) | (num5 >> 2);
				text += char.ConvertFromUtf32(num2 ^ key[num % key.Length]);
				num++;
			}
			if (input[i + 3] != '=')
			{
				num2 = ((num5 << 6) & 0xFF) | num6;
				text += char.ConvertFromUtf32(num2 ^ key[num % key.Length]);
				num++;
			}
		}
		return text;
	}

	private static string encodeBase64(string input, string key)
	{
		string text = "";
		int length = input.Length;
		int num = 0;
		int num2 = 0;
		while (num2 < length)
		{
			num = (input[num2] ^ key[num2 % key.Length]) >> 2;
			text += _b64Chars[num];
			if (length - num2 == 1)
			{
				num = ((input[num2] ^ key[num2 % key.Length]) << 4) & 0x30;
				text += _b64Chars[num];
				text += "==";
				num2++;
			}
			else if (length - num2 == 2)
			{
				num = (((input[num2] ^ key[num2 % key.Length]) << 4) & 0x30) | ((input[num2 + 1] ^ key[(num2 + 1) % key.Length]) >> 4);
				text += _b64Chars[num];
				num = input[num2 + 1] ^ key[(num2 + 1) % key.Length];
				num = (num << 2) & 0x3C;
				text += _b64Chars[num];
				text += "=";
				num2 += 2;
			}
			else
			{
				num = (((input[num2] ^ key[num2 % key.Length]) << 4) & 0x30) | ((input[num2 + 1] ^ key[(num2 + 1) % key.Length]) >> 4);
				text += _b64Chars[num];
				num = (((input[num2 + 1] ^ key[(num2 + 1) % key.Length]) << 2) & 0x3C) | ((input[num2 + 2] ^ key[(num2 + 2) % key.Length]) >> 6);
				text += _b64Chars[num];
				num = (input[num2 + 2] ^ key[(num2 + 2) % key.Length]) & 0x3F;
				text += _b64Chars[num];
				num2 += 3;
			}
		}
		return text;
	}

	private static byte[] strToByteArray(string str)
	{
		ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
		return aSCIIEncoding.GetBytes(str);
	}

	public static string Encrypt(string input)
	{
		if (_b64Lookup == null)
		{
			_b64Lookup = buildB64Lookup();
		}
		string input2 = utf8Encode(input);
		return encodeBase64(input2, _encryptionKeySW);
	}

	public static string Decrypt(string input)
	{
		if (_b64Lookup == null)
		{
			_b64Lookup = buildB64Lookup();
		}
		if (input.StartsWith("Unable to handle request"))
		{
			return null;
		}
		string utftext = decodeBase64(input, _encryptionKeySW);
		return utf8Decode(utftext);
	}
}
