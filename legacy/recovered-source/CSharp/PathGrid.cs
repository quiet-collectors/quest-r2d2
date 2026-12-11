using UnityEngine;

[ExecuteInEditMode]
public class PathGrid : MonoBehaviour
{
	public float cellWidth = 1f;

	public float cellHeight = 1f;

	public float posY;

	public Cell[,] cells;

	public int rows;

	public int cols;

	public bool drawCells = true;

	public bool drawPaths = true;

	private Transform _pntA;

	private Transform _pntB;

	private float _maxDistanceToGoal;

	private void Start()
	{
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(Transform));
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (string.Compare(componentsInChildren[i].gameObject.name, "PointA", ignoreCase: false) == 0)
			{
				_pntA = componentsInChildren[i] as Transform;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "PointB", ignoreCase: false) == 0)
			{
				_pntB = componentsInChildren[i] as Transform;
			}
		}
		if (Application.isPlaying)
		{
			UpdatePathGrid();
		}
	}

	private void Update()
	{
		if (cells == null)
		{
			UpdatePathGrid();
		}
		float num = cellWidth / 2f;
		float num2 = cellHeight / 2f;
		if (!drawCells)
		{
			return;
		}
		for (int i = 0; i < cols; i++)
		{
			for (int j = 0; j < rows; j++)
			{
				if (cells[j, i].collide.IsObstacle())
				{
					Vector3 center = new Vector3(cells[j, i].pos.x, cells[j, i].pos.y, cells[j, i].pos.z);
					DebugEx.DrawRectCrossXZ(center, cellWidth, cellHeight, Color.red);
					continue;
				}
				Vector3 center2 = new Vector3(cells[j, i].pos.x, cells[j, i].pos.y, cells[j, i].pos.z);
				DebugEx.DrawRectXZ(center2, cellWidth, cellHeight, Color.green);
				if (drawPaths)
				{
					if (cells[j, i].collide.Contains(0u))
					{
						Vector3 start = new Vector3(cells[j, i].pos.x, cells[j, i].pos.y, cells[j, i].pos.z);
						Vector3 end = new Vector3(cells[j, i].pos.x, cells[j, i].pos.y, cells[j, i].pos.z + num2);
						Debug.DrawLine(start, end, Color.cyan);
					}
					if (cells[j, i].collide.Contains(1u))
					{
						Vector3 start2 = new Vector3(cells[j, i].pos.x, cells[j, i].pos.y, cells[j, i].pos.z);
						Vector3 end2 = new Vector3(cells[j, i].pos.x, cells[j, i].pos.y, cells[j, i].pos.z - num2);
						Debug.DrawLine(start2, end2, Color.cyan);
					}
					if (cells[j, i].collide.Contains(2u))
					{
						Vector3 start3 = new Vector3(cells[j, i].pos.x, cells[j, i].pos.y, cells[j, i].pos.z);
						Vector3 end3 = new Vector3(cells[j, i].pos.x + num, cells[j, i].pos.y, cells[j, i].pos.z);
						Debug.DrawLine(start3, end3, Color.cyan);
					}
					if (cells[j, i].collide.Contains(3u))
					{
						Vector3 start4 = new Vector3(cells[j, i].pos.x, cells[j, i].pos.y, cells[j, i].pos.z);
						Vector3 end4 = new Vector3(cells[j, i].pos.x - num, cells[j, i].pos.y, cells[j, i].pos.z);
						Debug.DrawLine(start4, end4, Color.cyan);
					}
				}
			}
		}
	}

	public void UpdatePathGrid()
	{
		_maxDistanceToGoal = Mathf.Sqrt(cellWidth * cellWidth + cellHeight * cellHeight);
		createCells();
		throwRays();
		checkSlopes();
	}

	public float GetBlockCost(Vector3 pos)
	{
		int num = (int)Mathf.Floor((pos.x - _pntA.position.x) / cellWidth);
		int num2 = (int)Mathf.Floor((pos.z - _pntA.position.z) / cellHeight);
		if (num >= 0 && num < rows && num2 >= 0 && num2 < cols)
		{
			return cells[num, num2].cost;
		}
		return float.MaxValue;
	}

	public bool IsObstacle(Vector3 pos)
	{
		int num = (int)Mathf.Floor((pos.x - _pntA.position.x) / cellWidth);
		int num2 = (int)Mathf.Floor((pos.z - _pntA.position.z) / cellHeight);
		if (num >= 0 && num < rows && num2 >= 0 && num2 < cols)
		{
			return cells[num, num2].collide.IsObstacle();
		}
		return true;
	}

	public bool GetMove(uint moveTo, Vector3 pos, out Vector3 outPos)
	{
		int num = (int)Mathf.Floor((pos.x - _pntA.position.x) / cellWidth);
		int num2 = (int)Mathf.Floor((pos.z - _pntA.position.z) / cellHeight);
		if (num >= 0 && num < rows && num2 >= 0 && num2 < cols)
		{
			switch (moveTo)
			{
			case 0u:
				if (num2 < cols - 1 && !cells[num, num2 + 1].collide.IsObstacle() && cells[num, num2].collide.Contains(0u))
				{
					outPos = cells[num, num2 + 1].pos;
					return true;
				}
				break;
			case 1u:
				if (num2 > 0 && !cells[num, num2 - 1].collide.IsObstacle() && cells[num, num2].collide.Contains(1u))
				{
					outPos = cells[num, num2 - 1].pos;
					return true;
				}
				break;
			case 2u:
				if (num < rows - 1 && !cells[num + 1, num2].collide.IsObstacle() && cells[num, num2].collide.Contains(2u))
				{
					outPos = cells[num + 1, num2].pos;
					return true;
				}
				break;
			case 3u:
				if (num > 0 && !cells[num - 1, num2].collide.IsObstacle() && cells[num, num2].collide.Contains(3u))
				{
					outPos = cells[num - 1, num2].pos;
					return true;
				}
				break;
			case 4u:
				if (num2 < cols - 1 && num < rows - 1 && !cells[num + 1, num2 + 1].collide.IsObstacle() && cells[num, num2].collide.Contains(4u))
				{
					outPos = cells[num + 1, num2 + 1].pos;
					return true;
				}
				break;
			case 5u:
				if (num2 < cols - 1 && num > 0 && !cells[num - 1, num2 + 1].collide.IsObstacle() && cells[num, num2].collide.Contains(5u))
				{
					outPos = cells[num - 1, num2 + 1].pos;
					return true;
				}
				break;
			case 6u:
				if (num2 > 0 && num < rows - 1 && !cells[num + 1, num2 - 1].collide.IsObstacle() && cells[num, num2].collide.Contains(6u))
				{
					outPos = cells[num + 1, num2 - 1].pos;
					return true;
				}
				break;
			case 7u:
				if (num2 > 0 && num > 0 && !cells[num - 1, num2 - 1].collide.IsObstacle() && cells[num, num2].collide.Contains(7u))
				{
					outPos = cells[num - 1, num2 - 1].pos;
					return true;
				}
				break;
			}
		}
		outPos = Vector3.zero;
		return false;
	}

	private void createCells()
	{
		int num = 0;
		float num2 = cellWidth / 2f;
		float num3 = cellHeight / 2f;
		rows = (int)Mathf.Ceil((_pntB.transform.position.x - _pntA.transform.position.x) / cellWidth);
		cols = (int)Mathf.Ceil((_pntB.transform.position.z - _pntA.transform.position.z) / cellHeight);
		cells = new Cell[rows, cols];
		for (int i = 0; i < cols; i++)
		{
			for (int j = 0; j < rows; j++)
			{
				ref Cell reference = ref cells[j, i];
				reference = new Cell(_pntA.position.x + cellWidth * (float)j + num2, _pntA.position.y, _pntA.position.z + cellHeight * (float)i + num3);
				num++;
			}
		}
	}

	private void throwRays()
	{
		Vector3 direction = new Vector3(0f, -1f, 0f);
		for (int i = 0; i < cols; i++)
		{
			for (int j = 0; j < rows; j++)
			{
				Vector3 origin = new Vector3(cells[j, i].pos.x, cells[j, i].pos.y + 500f, cells[j, i].pos.z);
				if (Physics.Raycast(origin, direction, out var hitInfo, 1000f, 38797312))
				{
					ref Vector3 pos = ref cells[j, i].pos;
					pos = new Vector3(cells[j, i].pos.x, hitInfo.point.y, cells[j, i].pos.z);
					if (hitInfo.transform.gameObject.layer == 22 || hitInfo.transform.gameObject.layer == 25)
					{
						cells[j, i].collide.SetAsObstacle();
					}
					else
					{
						cells[j, i].collide.RemoveAll();
					}
				}
				else
				{
					cells[j, i].collide.RemoveAll();
				}
			}
		}
	}

	private void checkSlopes()
	{
		for (int i = 0; i < cols; i++)
		{
			for (int j = 0; j < rows; j++)
			{
				Cell c = cells[j, i];
				if (!c.collide.IsObstacle())
				{
					c.collide.RemoveAll();
					if (j > 0 && canWalk(c, cells[j - 1, i]))
					{
						c.collide.Add(3u);
					}
					if (i < cols - 1 && canWalk(c, cells[j, i + 1]))
					{
						c.collide.Add(0u);
					}
					if (j < rows - 1 && canWalk(c, cells[j + 1, i]))
					{
						c.collide.Add(2u);
					}
					if (i > 0 && canWalk(c, cells[j, i - 1]))
					{
						c.collide.Add(1u);
					}
					if (i < cols - 1 && j < rows - 1 && canWalk(c, cells[j + 1, i + 1]))
					{
						c.collide.Add(4u);
					}
					if (i > 0 && j < rows - 1 && canWalk(c, cells[j + 1, i - 1]))
					{
						c.collide.Add(6u);
					}
					if (i > 0 && j > 0 && canWalk(c, cells[j - 1, i - 1]))
					{
						c.collide.Add(7u);
					}
					if (i < cols - 1 && j > 0 && canWalk(c, cells[j - 1, i + 1]))
					{
						c.collide.Add(4u);
					}
				}
			}
		}
	}

	private bool canWalk(Cell c1, Cell c2)
	{
		if (c2.collide.IsObstacle())
		{
			return false;
		}
		return Mathf.Abs(c1.pos.y - c2.pos.y) < 0.6f;
	}

	public float GetMaxDistanceToGoal()
	{
		return _maxDistanceToGoal;
	}
}
