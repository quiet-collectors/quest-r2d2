using System.Collections.Generic;
using UnityEngine;

public class SmoothFollow : MonoBehaviour
{
	public static Vector3 roomMin;

	public static Vector3 roomMax;

	public GameObject target;

	public float maxZoomOut;

	public float maxCombatRadius;

	public Camera mainCamera;

	private Vector3 posPrev;

	private Vector3 posCurrent;

	private Vector3 returnVector;

	private Vector3 goVector;

	private Vector3 v;

	private Vector3 input;

	private float distance;

	private float goVelocity;

	private float returnVelocity;

	private float velocity;

	private float offset;

	private bool camEnabled = true;

	public Vector3 distanceFromPlayer;

	public float inertiaSpeed = 6f;

	public float inertiaTime = 0.2f;

	public float easeSpeed = 10f;

	public float easeDistance = 1.2f;

	public float easeTime = 0.4f;

	public float returnFactor = 1000f;

	public float zoomOutSpeed = 3f;

	private void OnEnable()
	{
		target = GameObject.FindWithTag("Player");
		camEnabled = true;
	}

	public void FixedUpdate()
	{
		if (!base.gameObject.GetComponent<Camera>().enabled || !camEnabled)
		{
			return;
		}
		if (target == null)
		{
			target = GameObject.FindWithTag("Player");
			if (target == null)
			{
				return;
			}
		}
		Vector3 vector = ((CharacterController)target.GetComponent<Collider>()).velocity;
		if (vector.x != 0f || vector.z != 0f)
		{
			distance = Mathf.SmoothDamp(distance, easeDistance, ref goVelocity, easeTime);
			input = Vector3.zero;
			if (vector.x > 0f)
			{
				input.x = 1f;
			}
			else if (vector.x < 0f)
			{
				input.x = -1f;
			}
			input.z = ((vector.z < 0f) ? (-1) : 0);
			goVector = input / easeSpeed * distance;
		}
		else
		{
			distance = Mathf.SmoothDamp(distance, 0f, ref returnVelocity, inertiaTime);
			goVector = input / inertiaSpeed * distance;
		}
		v = posCurrent - posPrev;
		Vector3 vector2 = new Vector3(Mathf.Min(3f, Mathf.Max(-3f, v.x + goVector.x + returnVector.x)), 0f, Mathf.Min(3f, Mathf.Max(-3f, v.z + goVector.z + returnVector.z)));
		posCurrent = posPrev + vector2;
		posPrev = posCurrent;
		returnVector = -posCurrent / (returnFactor * Time.deltaTime);
		float num = CombatHandler.instance.activeEnemies.Count;
		float num2 = 0f;
		if (num > 0f)
		{
			mainCamera.transform.position -= mainCamera.transform.forward;
			List<GameObject> activeEnemies = CombatHandler.instance.activeEnemies;
			List<GameObject>.Enumerator enumerator = activeEnemies.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					GameObject current = enumerator.Current;
					if (current != null)
					{
						float num3 = Vector3.Distance(target.transform.position, current.transform.position);
						if (num3 > num2)
						{
							num2 = num3;
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}
		float current2 = offset;
		offset = num2;
		if (offset > maxCombatRadius)
		{
			offset = 0f;
		}
		offset = Mathf.SmoothDamp(current2, offset, ref velocity, zoomOutSpeed);
		if (offset > maxZoomOut)
		{
			offset = maxZoomOut;
		}
		Vector3 zero = Vector3.zero;
		zero.x = target.transform.position.x + posCurrent.x - mainCamera.transform.forward.x * (distanceFromPlayer.z + offset);
		zero.y = target.transform.position.y + posCurrent.y + distanceFromPlayer.y;
		zero.z = target.transform.position.z + posCurrent.z - mainCamera.transform.forward.z * (distanceFromPlayer.z + offset);
		if (!(zero.x >= roomMin.x) || zero.x > roomMax.x)
		{
			zero.x = mainCamera.transform.position.x;
		}
		if (zero.y < roomMax.y)
		{
			zero.y = mainCamera.transform.position.y;
		}
		mainCamera.transform.position = zero;
	}

	public void TransitionStarted(object sender)
	{
		Debug.Log("started");
	}

	public void RoomReady(object sender)
	{
		PlayerStateMaster.SetInputLock(val: true);
		Debug.Log("ready");
	}

	public void TransitionFinished(object sender)
	{
		PlayerStateMaster.SetInputLock(val: false);
		Debug.Log("finished");
	}

	public void LocateCamera()
	{
		if (target == null)
		{
			target = GameObject.FindWithTag("Player");
			if (target == null)
			{
				return;
			}
		}
		Transform obj = base.transform;
		Vector3 position = new Vector3(target.transform.position.x, target.transform.position.y + 4.51f, target.transform.position.z - 7.3f);
		obj.position = position;
	}

	public void LocateCamera(GameObject target)
	{
		Transform obj = base.transform;
		Vector3 position = new Vector3(target.transform.position.x, target.transform.position.y + 4.51f, target.transform.position.z - 7.3f);
		obj.position = position;
	}

	public void SetEnable(bool val)
	{
		if (val)
		{
			posPrev = (posCurrent = Vector3.zero);
			input = Vector3.zero;
			distance = 0f;
		}
		camEnabled = val;
	}
}
