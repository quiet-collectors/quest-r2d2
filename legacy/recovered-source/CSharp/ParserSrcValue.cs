using System.Collections;
using UnityEngine;

public class ParserSrcValue
{
	public static Hashtable Parse()
	{
		string[] array = Application.srcValue.Split('?');
		if (array.Length > 1)
		{
			Hashtable hashtable = new Hashtable();
			array = array[1].Split('&');
			if (array.Length > 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split('=');
					if (array2.Length == 2)
					{
						hashtable.Add(array2[0], array2[1]);
					}
				}
			}
			return hashtable;
		}
		return null;
	}
}
