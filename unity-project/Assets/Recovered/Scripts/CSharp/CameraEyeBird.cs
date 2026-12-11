using UnityEngine;

public class CameraEyeBird : MonoBehaviour
{
	public GameObject objectToFollow;

	public bool shouldDrawDeadArea = true;

	public int deadAreaWidth = 400;

	public int deadAreaHeight = 300;

	public float minimunX = 5f;

	public float maximunX = 90f;

	public float minimunZ = 1f;

	public float maximunZ = 1000f;

	public float cameraDistanceX;

	public float cameraDistanceY = -3f;

	public float cameraDistanceZ = 6.5f;

	private float cameraRotateX = 24.1f;

	private float cameraFOV = 40f;

	private Camera refCamera;

	private Polygon deadArea;

	private Vector3 lastTargetPos;

	private void Start()
	{
		if (objectToFollow == null)
		{
			objectToFollow = GameObject.FindWithTag("Player");
		}
		if (refCamera == null)
		{
			refCamera = base.gameObject.GetComponent(typeof(Camera)) as Camera;
		}
		refCamera.transform.rotation = Quaternion.Euler(cameraRotateX, 0f, 0f);
		refCamera.fieldOfView = cameraFOV;
		if (objectToFollow != null)
		{
			Transform obj = refCamera.transform;
			Vector3 position = new Vector3(objectToFollow.transform.position.x - cameraDistanceX, objectToFollow.transform.position.y - cameraDistanceY, objectToFollow.transform.position.z - cameraDistanceZ);
			obj.position = position;
		}
		setDeadArea();
	}

	private void setDeadArea()
	{
		deadArea = new Polygon(4);
		int num = Screen.width >> 1;
		int num2 = Screen.height >> 1;
		int num3 = deadAreaWidth >> 1;
		int num4 = deadAreaHeight >> 1;
		Polygon polygon = deadArea;
		Vector2 pointSS = new Vector2(num, num2 + num4);
		polygon.AddPointSS(pointSS, 0.1f);
		Polygon polygon2 = deadArea;
		Vector2 pointSS2 = new Vector2(num + num3, num2);
		polygon2.AddPointSS(pointSS2, 0.1f);
		Polygon polygon3 = deadArea;
		Vector2 pointSS3 = new Vector2(num, num2 - num4);
		polygon3.AddPointSS(pointSS3, 0.1f);
		Polygon polygon4 = deadArea;
		Vector2 pointSS4 = new Vector2(num - num3, num2);
		polygon4.AddPointSS(pointSS4, 0.1f);
	}

	private void Update()
	{
		checkCameraMove();
	}

	private void checkCameraMove()
	{
		if (!(objectToFollow == null))
		{
			Vector3 position = new Vector3(objectToFollow.transform.position.x - cameraDistanceX, objectToFollow.transform.position.y - cameraDistanceY, objectToFollow.transform.position.z - cameraDistanceZ);
			refCamera.transform.position = position;
		}
	}
}
