using System;
using UnityEngine;

[ExecuteInEditMode]
public class CinObject : MonoBehaviour
{
	public enum CameraLook
	{
		UsePointRotation,
		LookAtPath,
		LookAtObject,
		LookAtEndPoint
	}

	public enum TransfInterpType
	{
		Absolute,
		Relative
	}

	public enum SpeedMove
	{
		UseNodeFrameInfo,
		UseConstantSpeed
	}

	public enum BehaveAtEnd
	{
		StayAtLastNode,
		Loop,
		ReturnToFirstNode
	}

	public bool drawOrigin = true;

	public bool useSpline = true;

	public bool drawSpline = true;

	public bool drawLines = true;

	public int frameRate = 30;

	public CameraLook camLookAt;

	public GameObject objectToTransform;

	public TransfInterpType moveType;

	public TransfInterpType rotType;

	public SpeedMove speedMove;

	public BehaveAtEnd behaveAtEnd;

	public GameObject objectToLook;

	protected Transform[] point;

	protected Spline _spline;

	protected int[] frameNumbers;

	protected Vector3 originalObjToTransfPos;

	protected Quaternion originalObjToTransRot;

	protected float totalLineLength;

	protected Vector3 _translationDir;

	public Color lineColor = Color.blue;

	protected Color splineColor = Color.red;

	protected int currentNode;

	protected float currentFrame;

	protected float accumTime;

	protected void Awake()
	{
		updatePoints();
		if (objectToTransform != null)
		{
			originalObjToTransfPos = objectToTransform.transform.position;
			originalObjToTransRot = objectToTransform.transform.rotation;
		}
	}

	protected void Update()
	{
		if (!Application.isPlaying)
		{
			updatePoints();
			if (speedMove == SpeedMove.UseConstantSpeed && point.Length > 2)
			{
				Component[] componentsInChildren = GetComponentsInChildren(typeof(CinObjectNode), includeInactive: true);
				float num = (float)frameNumbers[0] / Vector3.Distance(point[0].position, point[1].position);
				for (int i = 1; i < point.Length - 1; i++)
				{
					frameNumbers[i] = frameNumbers[i - 1] + Convert.ToInt32(Vector3.Distance(point[i].position, point[i + 1].position) * num);
					CinObjectNode cinObjectNode = componentsInChildren[i] as CinObjectNode;
					cinObjectNode.frameTo = frameNumbers[i];
				}
			}
		}
		drawDebugLines();
	}

	private void updatePoints()
	{
		Component[] componentsInChildren = GetComponentsInChildren(typeof(CinObjectNode), includeInactive: true);
		if (useSpline && _spline == null)
		{
			_spline = new Spline();
		}
		if (point == null || point.Length != componentsInChildren.Length)
		{
			point = new Transform[componentsInChildren.Length];
		}
		if (frameNumbers == null || frameNumbers.Length != componentsInChildren.Length)
		{
			frameNumbers = new int[componentsInChildren.Length];
		}
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			CinObjectNode cinObjectNode = componentsInChildren[i] as CinObjectNode;
			cinObjectNode.nodeNumber = i;
			cinObjectNode.name = $"node{i}";
			point[i] = cinObjectNode.gameObject.transform;
			frameNumbers[i] = cinObjectNode.frameTo;
			totalLineLength = 0f;
			if (i > 0)
			{
				totalLineLength += Vector3.Distance(point[i].position, point[i - 1].position);
			}
		}
		if (useSpline && drawSpline)
		{
			_spline.Update(point);
		}
	}

	private void drawDebugLines()
	{
		Component[] componentsInChildren = GetComponentsInChildren(typeof(CinObjectNode), includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			CinObjectNode cinObjectNode = componentsInChildren[i] as CinObjectNode;
			if (i > 0 && drawLines)
			{
				CinObjectNode cinObjectNode2 = componentsInChildren[i - 1] as CinObjectNode;
				Debug.DrawLine(cinObjectNode2.transform.position, cinObjectNode.transform.position, lineColor);
			}
		}
		if (!useSpline || !drawSpline)
		{
			return;
		}
		Vector3 vector = _spline.GetPoint(2, 0f);
		Debug.DrawLine(point[0].position, vector, Color.green);
		for (int j = 2; j < point.Length - 1; j++)
		{
			for (int k = 1; !((float)k > _spline.splineSteps); k++)
			{
				Vector3 vector2 = _spline.GetPoint(j, (float)k / _spline.splineSteps);
				Debug.DrawLine(vector, vector2, splineColor);
				vector = vector2;
			}
		}
		Debug.DrawLine(vector, point[point.Length - 1].position, Color.green);
	}

	private int getCurrentNode(out int prevFrameTo, out int frameTo)
	{
		prevFrameTo = 0;
		if (point == null)
		{
			frameTo = 0;
			Debug.Log("ERROR: point is null");
			return -1;
		}
		for (int i = 0; i < point.Length; i++)
		{
			if (currentFrame < (float)frameNumbers[i])
			{
				if (i != point.Length - 1)
				{
					frameTo = frameNumbers[i];
					return i;
				}
				if (behaveAtEnd == BehaveAtEnd.Loop)
				{
					currentFrame = 0f;
					accumTime = 0f;
					frameTo = frameNumbers[0];
					return 0;
				}
			}
			prevFrameTo = frameNumbers[i];
		}
		frameTo = 0;
		return -1;
	}

	public virtual void StartCinematic()
	{
		currentNode = 0;
		currentFrame = 0f;
		accumTime = 0f;
		originalObjToTransfPos = objectToTransform.transform.position;
		originalObjToTransRot = objectToTransform.transform.rotation;
	}

	public virtual void UpdateCinematic()
	{
		accumTime += Time.deltaTime;
		currentFrame = accumTime * (float)frameRate;
		moveToCurrentFrame();
	}

	public void GoToFrame(int frameNumber)
	{
		currentNode = 0;
		accumTime = frameRate * frameNumber;
		currentFrame = frameNumber;
		moveToCurrentFrame();
	}

	private void moveToCurrentFrame()
	{
		if (useSpline)
		{
			float num = frameNumbers[frameNumbers.Length - 1];
			float distance = currentFrame * _spline.lengthTotal / num;
			int val;
			Vector3 pointAtDistance = _spline.GetPointAtDistance(distance, out val);
			if (moveType == TransfInterpType.Absolute)
			{
				updatePosition(pointAtDistance);
			}
			else
			{
				updatePosition(originalObjToTransfPos + (pointAtDistance - _spline.GetPoint(2, 0f)));
			}
			switch (camLookAt)
			{
			case CameraLook.LookAtObject:
				objectToTransform.transform.LookAt(objectToLook.transform.position);
				break;
			case CameraLook.LookAtEndPoint:
				objectToTransform.transform.LookAt(point[point.Length - 1].transform.position);
				break;
			}
			return;
		}
		currentNode = getCurrentNode(out var prevFrameTo, out var frameTo);
		updateTranslationDir(currentNode);
		if (currentNode == -1)
		{
			Debug.Log("current node is null");
			return;
		}
		float t = (currentFrame - (float)prevFrameTo) / (float)(frameTo - prevFrameTo);
		if (currentNode < point.Length - 1)
		{
			if (moveType == TransfInterpType.Absolute)
			{
				updatePosition(Vector3.Lerp(point[currentNode].position, point[currentNode + 1].position, t));
			}
			else
			{
				updatePosition(originalObjToTransfPos + (Vector3.Lerp(point[currentNode].position, point[currentNode + 1].position, t) - base.gameObject.transform.position));
			}
		}
		switch (camLookAt)
		{
		case CameraLook.UsePointRotation:
			if (currentNode < point.Length - 1)
			{
				if (rotType == TransfInterpType.Absolute)
				{
					objectToTransform.transform.rotation = Quaternion.Slerp(point[currentNode].rotation, point[currentNode + 1].rotation, t);
					break;
				}
				Quaternion quaternion = Quaternion.Slerp(point[currentNode].rotation, point[currentNode + 1].rotation, t);
				objectToTransform.transform.rotation = Quaternion.Euler(originalObjToTransRot.eulerAngles.x + (quaternion.eulerAngles.x - base.gameObject.transform.rotation.eulerAngles.x), originalObjToTransRot.eulerAngles.y + (quaternion.eulerAngles.y - base.gameObject.transform.rotation.eulerAngles.y), originalObjToTransRot.eulerAngles.z + (quaternion.eulerAngles.z - base.gameObject.transform.rotation.eulerAngles.z));
			}
			break;
		case CameraLook.LookAtPath:
			if (currentNode < point.Length - 1)
			{
				if (moveType == TransfInterpType.Absolute)
				{
					objectToTransform.transform.LookAt(point[currentNode + 1].transform);
				}
				else
				{
					objectToTransform.transform.LookAt(objectToTransform.transform.position + _translationDir);
				}
				Transform obj = objectToTransform.transform;
				Vector3 eulerAngles = new Vector3(0f, objectToTransform.transform.eulerAngles.y, 0f);
				obj.eulerAngles = eulerAngles;
			}
			break;
		case CameraLook.LookAtObject:
			objectToTransform.transform.LookAt(objectToLook.transform.position);
			break;
		case CameraLook.LookAtEndPoint:
			objectToTransform.transform.LookAt(point[point.Length - 1].transform);
			break;
		}
	}

	public int[] GetKeyframes()
	{
		return frameNumbers;
	}

	private void updateTranslationDir(int curNode)
	{
		int num = 0;
		if (curNode < point.Length - 1)
		{
			num = curNode + 1;
		}
		_translationDir = point[num].position - point[curNode].position;
		_translationDir.Normalize();
		Debug.Log(_translationDir);
	}

	protected virtual void updatePosition(Vector3 pos)
	{
		objectToTransform.transform.position = pos;
	}
}
