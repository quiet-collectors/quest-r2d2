using UnityEngine;

public class ParticleExplosion : MonoBehaviour
{
	public GameObject[] parts;

	private void Start()
	{
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(Rigidbody));
		parts = new GameObject[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			parts[i] = ((Rigidbody)componentsInChildren[i]).gameObject;
		}
		Explode();
	}

	private void Update()
	{
	}

	public void Explode()
	{
		for (int i = 0; i < parts.Length; i++)
		{
			Vector3 vector = new Vector3(PseudoRandom.GetNextSingle(), 0.5f, PseudoRandom.GetNextSingle());
			vector.Normalize();
			vector = new Vector3(vector.x * 100f, vector.y * 400f, vector.z * 100f);
			parts[i].GetComponent<Rigidbody>().AddForce(vector);
		}
	}
}
