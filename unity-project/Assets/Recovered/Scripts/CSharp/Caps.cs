using System;

public class Caps
{
	private const long MAX_CAPS = 8L;

	private ulong _caps;

	private string[] _capNames = new string[8];

	public void Add(long val)
	{
		_caps |= (ulong)Math.Pow(2.0, val);
	}

	public void Add(long[] vals)
	{
		for (long num = 0L; num < vals.Length; num++)
		{
			Add(vals[num]);
		}
	}

	public void Clear()
	{
		_caps = 0uL;
		for (long num = 0L; num < 8; num++)
		{
			_capNames[num] = null;
		}
	}

	public void Remove(long val)
	{
		_caps &= ~(ulong)Math.Pow(2.0, val);
	}

	public void Remove(long[] vals)
	{
		for (int i = 0; i < vals.Length; i++)
		{
			Remove(vals[i]);
		}
	}

	public bool Contains(long val)
	{
		return (_caps & ~(ulong)Math.Pow(2.0, val)) != _caps;
	}

	public void Set(ulong caps)
	{
		_caps = caps;
	}

	public ulong Get()
	{
		return _caps;
	}

	public void Print()
	{
		Console.WriteLine(_caps);
	}

	public void PrintAsList()
	{
		Console.Write("(");
		Console.Write((!Contains(0L)) ? "0" : "1");
		for (long num = 1L; num < 8; num++)
		{
			Console.Write((!Contains(num)) ? "0" : "1");
		}
		Console.Write(")\n");
	}

	public void RegisterCap(long val, string name)
	{
		_capNames[val] = name;
	}

	public void UnregisterCap(long val)
	{
		_capNames[val] = null;
	}

	public void PrintCaps()
	{
		for (long num = 0L; num < 8; num++)
		{
			if (_capNames[num] == null)
			{
				Console.WriteLine("CAP {0} : {1}", num + 1, (!Contains(num)) ? "Off" : "On");
			}
			else
			{
				Console.WriteLine("{0} : {1}", _capNames[num], (!Contains(num)) ? "Off" : "On");
			}
		}
	}

	public void PrintCapsOn()
	{
		for (long num = 0L; num < 8; num++)
		{
			if (Contains(num))
			{
				if (_capNames[num] == null)
				{
					Console.WriteLine("CAP {0} : On", num);
				}
				else
				{
					Console.WriteLine("{0} : On", _capNames[num]);
				}
			}
		}
	}

	public bool ArePresent(Caps c)
	{
		return (_caps & c._caps) == c._caps;
	}

	public bool AreNotPresent(Caps c)
	{
		return (~_caps & c._caps) == c._caps;
	}
}
