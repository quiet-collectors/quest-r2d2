public class ArrayStack
{
}
public class ArrayStack<T> where T : new()
{
	private T[] _list;

	private int _lastElement;

	private int _cursor;

	public int Count => _lastElement;

	public ArrayStack(int max)
	{
		_list = new T[max];
		_lastElement = 0;
	}

	public bool Insert(T p)
	{
		if (_lastElement == _list.Length)
		{
			return false;
		}
		_list[_lastElement] = p;
		_lastElement++;
		return true;
	}

	public bool Extract(out T p)
	{
		if (_lastElement == 0)
		{
			p = default(T);
			return false;
		}
		_lastElement--;
		p = _list[_lastElement];
		return true;
	}

	public T GetFirst()
	{
		if (_lastElement == 0)
		{
			return default(T);
		}
		_cursor = 0;
		return _list[_cursor];
	}

	public T GetNext()
	{
		_cursor++;
		if (_cursor >= _lastElement)
		{
			return default(T);
		}
		return _list[_cursor];
	}

	public void Clear()
	{
		_lastElement = 0;
	}
}
