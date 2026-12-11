using UnityEngine;

public class HelmetCheat : MonoBehaviour
{
	public Transform headBone;

	public GameObject def;

	public GameObject helmet;

	public GameObject helmet2;

	private GameObject helmetObj;

	private bool enableStatusHelmet1;

	private bool enableStatusHelmet2;

	private void Start()
	{
		enableStatusHelmet1 = false;
		enableStatusHelmet2 = false;
	}

	private void OnEnable()
	{
		if (enableStatusHelmet1)
		{
			enableHelmet(helmet);
		}
		else if (enableStatusHelmet2)
		{
			enableHelmet(helmet2);
		}
	}

	private void OnDisable()
	{
		if (helmetObj != null)
		{
			Object.Destroy(helmetObj);
		}
	}

	private void enableHelmet(GameObject thisHelmet)
	{
		Vector3 position = Vector3.zero;
		Quaternion rotation = Quaternion.EulerAngles(Vector3.zero);
		Vector3 localScale = Vector3.one;
		if (def != null)
		{
			position = def.transform.position;
			rotation = def.transform.rotation;
			localScale = def.transform.localScale;
			def.active = false;
		}
		helmetObj = Object.Instantiate(thisHelmet, position, rotation) as GameObject;
		helmetObj.transform.localScale = localScale;
		helmetObj.transform.parent = headBone.transform;
		if (def == null)
		{
			helmetObj.transform.localPosition = Vector3.zero;
			helmetObj.transform.localRotation = Quaternion.EulerAngles(Vector3.zero);
		}
	}

	private void disableHelmet()
	{
		Object.Destroy(helmetObj);
		if (def != null)
		{
			def.active = true;
		}
	}

	public void EnableHelmet1()
	{
		if (enableStatusHelmet2)
		{
			disableHelmet();
			enableStatusHelmet2 = false;
		}
		if (!enableStatusHelmet1)
		{
			enableHelmet(helmet);
			enableStatusHelmet1 = true;
		}
		else
		{
			disableHelmet();
			enableStatusHelmet1 = false;
		}
	}

	public void EnableHelmet2()
	{
		if (enableStatusHelmet1)
		{
			disableHelmet();
			enableStatusHelmet1 = false;
		}
		if (!enableStatusHelmet2)
		{
			enableHelmet(helmet2);
			enableStatusHelmet2 = true;
		}
		else
		{
			disableHelmet();
			enableStatusHelmet2 = false;
		}
	}

	public void DisableHelmet()
	{
		if (enableStatusHelmet1 || enableStatusHelmet2)
		{
			disableHelmet();
			enableStatusHelmet1 = false;
			enableStatusHelmet2 = false;
		}
	}

	public bool IsAnyHelmetEnabled()
	{
		return enableStatusHelmet1 || enableStatusHelmet2;
	}
}
