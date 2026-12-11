using UnityEngine;

public class ParticleManager : MonoBehaviour
{
	public enum ParticleType
	{
		SPARKS,
		SMOKE
	}

	public const int SPARK_PS_COUNT = 5;

	public const int SMOKE_PS_COUNT = 5;

	public GameObject sparks;

	public GameObject smoke;

	private static ParticleManager _instance;

	private Particle[] sparksObjs;

	private Particle[] smokeObjs;

	private void Awake()
	{
		_instance = this;
		sparksObjs = new Particle[5];
		for (int i = 0; i < 5; i++)
		{
			sparksObjs[i] = new Particle((GameObject)Object.Instantiate(sparks));
		}
		smokeObjs = new Particle[5];
		for (int j = 0; j < 5; j++)
		{
			smokeObjs[j] = new Particle((GameObject)Object.Instantiate(smoke));
		}
	}

	private void Update()
	{
		for (int i = 0; i < 5; i++)
		{
			if (sparksObjs[i].active)
			{
				sparksObjs[i].Update();
			}
		}
		for (int j = 0; j < 5; j++)
		{
			if (smokeObjs[j].active)
			{
				smokeObjs[j].Update();
			}
		}
	}

	public static Particle EmitSparks(Vector3 pos, Transform attachToTransform)
	{
		return EmitSparks(pos, attachToTransform, 2f);
	}

	public static Particle EmitSparks(Vector3 pos, Transform attachToTransform, float lifeTime)
	{
		for (int i = 0; i < 5; i++)
		{
			if (!_instance.sparksObjs[i].active)
			{
				_instance.sparksObjs[i].Emit(pos, attachToTransform, lifeTime);
				return _instance.sparksObjs[i];
			}
		}
		_instance.sparksObjs[0].Emit(pos, attachToTransform, 2f);
		return _instance.sparksObjs[0];
	}

	public static Particle EmitSmoke(Vector3 pos, Transform attachToTransform)
	{
		return EmitSmoke(pos, attachToTransform, 20f);
	}

	public static Particle EmitSmoke(Vector3 pos, Transform attachToTransform, float lifeTime)
	{
		for (int i = 0; i < 5; i++)
		{
			if (!_instance.smokeObjs[i].active)
			{
				_instance.smokeObjs[i].Emit(pos, attachToTransform, lifeTime);
				return _instance.smokeObjs[i];
			}
		}
		_instance.smokeObjs[0].Emit(pos, attachToTransform, lifeTime);
		return _instance.smokeObjs[0];
	}
}
