using UnityEngine;

public class StarWarsTextDynamicSetter : MonoBehaviour
{
	private void Start()
	{
		base.GetComponent<Renderer>().material.mainTexture = SceneMasterFG.GetStarWarsText();
		Transform obj = base.transform;
		Vector3 localScale = new Vector3(base.transform.localScale.x, base.transform.localScale.y, (float)base.GetComponent<Renderer>().material.mainTexture.height * 1.5f / 512f);
		obj.localScale = localScale;
		Debug.Log($"Star Wars Text setted. {(float)base.GetComponent<Renderer>().material.mainTexture.height * 1.5f / 512f}");
	}

	private void Update()
	{
		if (base.GetComponent<Renderer>().material.mainTexture == null)
		{
			base.GetComponent<Renderer>().material.mainTexture = SceneMasterFG.GetStarWarsText();
			Transform obj = base.transform;
			Vector3 localScale = new Vector3(base.transform.localScale.x, base.transform.localScale.y, (float)base.GetComponent<Renderer>().material.mainTexture.height * 1.5f / 512f);
			obj.localScale = localScale;
			Debug.Log($"Star Wars Text setted. {(float)base.GetComponent<Renderer>().material.mainTexture.height * 1.5f / 512f}");
		}
	}
}
