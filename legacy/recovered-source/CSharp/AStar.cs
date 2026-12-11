using System.Collections.Generic;
using UnityEngine;

public class AStar
{
	private const int NOT_USING_DIAGONALS = 4;

	private const int USING_DIAGONALS = 8;

	private int MAX_DEPTH = 100;

	private AStarBase[] _bases;

	private int _lastUsedBase;

	private List<AStarBase> _openBases;

	private ArrayStack<AStarBase> _closedBases;

	private Vector3 _finalPos;

	private int _possibleMovesCount = 4;

	private PathGrid _map;

	private AStarBase _solutionBase;

	private AStarBase _cursorBase;

	private int _solutionLen;

	public bool MovingInDiagonals
	{
		get
		{
			return _possibleMovesCount == 8;
		}
		set
		{
			_possibleMovesCount = ((!value) ? 4 : 8);
		}
	}

	public bool Resolve(PathGrid map, Vector3 start, Vector3 finish)
	{
		_finalPos = finish;
		_map = map;
		_solutionLen = 0;
		int num = _map.cols * _map.rows * 2;
		if (_bases == null || _bases.Length < num)
		{
			CreateBases(num);
		}
		else
		{
			_lastUsedBase = 0;
			_openBases.Clear();
			_closedBases.Clear();
		}
		_solutionBase = null;
		return Resolve(new AStarBase(start, 0f), 0f, 0);
	}

	private void CreateBases(int count)
	{
		_bases = new AStarBase[count];
		_lastUsedBase = 0;
		_openBases = new List<AStarBase>(count);
		_closedBases = new ArrayStack<AStarBase>(count);
		for (int i = 0; i < count; i++)
		{
			_bases[i] = new AStarBase();
		}
	}

	public void SetMaxDepth(int maxDepth)
	{
		MAX_DEPTH = maxDepth;
	}

	private bool Resolve(AStarBase curBase, float Gn, int depth)
	{
		if (depth > MAX_DEPTH)
		{
			return false;
		}
		for (uint num = 0u; num < _possibleMovesCount; num++)
		{
			if (!_map.GetMove(num, curBase.pos, out var outPos) || IsInClosedBases(outPos) || _map.IsObstacle(outPos))
			{
				continue;
			}
			float num2 = Gn + CalculateFn(outPos, _finalPos);
			AStarBase aStarBase = GetOpenBase(outPos);
			if (aStarBase != null)
			{
				if (aStarBase.cost > num2)
				{
					aStarBase.cost = num2;
					aStarBase.prevBase = curBase;
				}
			}
			else
			{
				if (_lastUsedBase >= _bases.Length)
				{
					Debug.Log("There is no bases in the bases queue. A* algorithm error.");
					return false;
				}
				aStarBase = _bases[_lastUsedBase++];
				aStarBase.pos = outPos;
				aStarBase.cost = num2;
				aStarBase.prevBase = curBase;
				aStarBase.nextBase = null;
				_openBases.Add(aStarBase);
			}
			if (Vector3Util.DistanceXZ(outPos, _finalPos) <= _map.GetMaxDistanceToGoal())
			{
				aStarBase.prevBase = curBase;
				BuildNextBaseReferences(aStarBase);
				return true;
			}
		}
		AStarBase aStarBase2 = SelectBestMove();
		if (aStarBase2 != null)
		{
			_openBases.Remove(aStarBase2);
			_closedBases.Insert(curBase);
			if (!Resolve(aStarBase2, Gn + _map.GetBlockCost(aStarBase2.pos), depth + 1))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool IsInClosedBases(Vector3 pnt)
	{
		for (AStarBase aStarBase = _closedBases.GetFirst(); aStarBase != null; aStarBase = _closedBases.GetNext())
		{
			if (aStarBase.pos == pnt)
			{
				return true;
			}
		}
		return false;
	}

	private AStarBase GetOpenBase(Vector3 pos)
	{
		for (int i = 0; i < _openBases.Count; i++)
		{
			if (_openBases[i].pos == pos)
			{
				return _openBases[i];
			}
		}
		return null;
	}

	private void DebugShowSolution(AStarBase b)
	{
		for (AStarBase aStarBase = b; aStarBase != null; aStarBase = aStarBase.prevBase)
		{
			Debug.Log($"x: {aStarBase.pos.x} y: {aStarBase.pos.y}");
		}
		Debug.Log($"Open Bases: {_openBases.Count}");
		Debug.Log($"Closed Bases: {_closedBases.Count}");
	}

	private AStarBase SelectBestMove()
	{
		float num = float.MaxValue;
		AStarBase result = null;
		for (int num2 = _openBases.Count - 1; num2 >= 0; num2--)
		{
			if (_openBases[num2].cost < num)
			{
				num = _openBases[num2].cost;
				result = _openBases[num2];
			}
		}
		return result;
	}

	private void BuildNextBaseReferences(AStarBase finalBase)
	{
		_solutionLen = 1;
		AStarBase aStarBase = finalBase;
		AStarBase prevBase = aStarBase.prevBase;
		while (prevBase != null)
		{
			prevBase.nextBase = aStarBase;
			aStarBase = prevBase;
			prevBase = aStarBase.prevBase;
			_solutionLen++;
		}
		_solutionBase = aStarBase;
	}

	public bool GetFirstSolutionPos(out Vector3 pnt)
	{
		if (_solutionBase == null)
		{
			pnt = Vector3.zero;
			return false;
		}
		_cursorBase = _solutionBase;
		return GetNextSolutionPos(out pnt);
	}

	public bool GetNextSolutionPos(out Vector3 pnt)
	{
		if (_cursorBase == null)
		{
			pnt = Vector3.zero;
			return false;
		}
		pnt = _cursorBase.pos;
		_cursorBase = _cursorBase.nextBase;
		return true;
	}

	public int GetSolutionStepCount()
	{
		return _solutionLen;
	}

	public float CalculateFn(Vector3 p1, Vector3 p2)
	{
		if (_possibleMovesCount == 4)
		{
			return Mathf.Abs(p2.x - p1.x) + Mathf.Abs(p2.y - p1.y);
		}
		return Mathf.Sqrt((p2.x - p1.x) * (p2.x - p1.x) + (p2.y - p1.y) * (p2.y - p1.y));
	}
}
