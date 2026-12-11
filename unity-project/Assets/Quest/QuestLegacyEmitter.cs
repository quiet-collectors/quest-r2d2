using UnityEngine;

// Adapter for the EllipsoidParticleEmitter, ParticleAnimator and ParticleRenderer
// triplets serialized in the original scenes and prefabs.
public sealed class QuestLegacyEmitter : MonoBehaviour
{
    [SerializeField] bool emitting, oneShot, worldSpace, animateColor, rendererEnabled, sorted;
    [SerializeField] float minSize, maxSize, minEnergy, maxEnergy, minEmission, maxEmission;
    [SerializeField] float minRange, emitterVelocityScale, damping, sizeGrow, maxParticleSize;
    [SerializeField] Vector3 ellipsoid, worldVelocity, localVelocity, randomVelocity, tangentVelocity;
    [SerializeField] Vector3 force, randomForce;
    [SerializeField] Color[] colors;
    [SerializeField] Material particleMaterial;

    readonly System.Random random = new System.Random();
    ParticleSystem systemParticles;
    ParticleSystem.Particle[] live;
    Vector3 previousPosition, movement;
    float remainder;
    bool pendingBurst;

    public bool emit
    {
        get { return emitting; }
        set
        {
            if (emitting != value)
                pendingBurst = value && oneShot;
            emitting = value;
        }
    }

    void OnEnable()
    {
        previousPosition = transform.position;
        movement = Vector3.zero;
        remainder = 0;
        pendingBurst = oneShot && emitting;
    }

    void Initialize()
    {
        if (systemParticles != null)
            return;
        var child = new GameObject("Particles");
        child.layer = gameObject.layer;
        child.transform.SetParent(transform, false);
        systemParticles = child.AddComponent<ParticleSystem>();
        systemParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = systemParticles.main;
        main.playOnAwake = false;
        main.simulationSpace = worldSpace ? ParticleSystemSimulationSpace.World : ParticleSystemSimulationSpace.Local;
        main.maxParticles = Mathf.Max(1000, Mathf.CeilToInt(maxEmission * (1 + maxEnergy)));
        var emission = systemParticles.emission;
        emission.enabled = false;
        var shape = systemParticles.shape;
        shape.enabled = false;
        var display = child.GetComponent<ParticleSystemRenderer>();
        display.enabled = rendererEnabled;
        display.sharedMaterial = particleMaterial;
        display.renderMode = ParticleSystemRenderMode.Billboard;
        display.sortMode = sorted ? ParticleSystemSortMode.Distance : ParticleSystemSortMode.None;
        display.maxParticleSize = maxParticleSize;
        if (animateColor && colors != null && colors.Length >= 2)
        {
            var rgb = new GradientColorKey[colors.Length];
            var alpha = new GradientAlphaKey[colors.Length];
            for (int i = 0; i < colors.Length; i++)
            {
                float t = (float)i / (colors.Length - 1);
                rgb[i] = new GradientColorKey(colors[i], t);
                alpha[i] = new GradientAlphaKey(colors[i].a, t);
            }
            var gradient = new Gradient();
            gradient.SetKeys(rgb, alpha);
            var tint = systemParticles.colorOverLifetime;
            tint.enabled = true;
            tint.color = gradient;
        }
        live = new ParticleSystem.Particle[main.maxParticles];
        systemParticles.Play(false);
    }

    float Range(float low, float high)
    {
        return Mathf.Lerp(low, high, (float)random.NextDouble());
    }

    Vector3 SignedVector(Vector3 scale)
    {
        return new Vector3(Range(-scale.x, scale.x), Range(-scale.y, scale.y), Range(-scale.z, scale.z));
    }

    void Spawn(int count)
    {
        if (count <= 0) return;
        Initialize();
        for (int i = 0; i < count; i++)
        {
            float z = Range(-1, 1);
            float angle = Range(0, 2 * Mathf.PI);
            float xy = Mathf.Sqrt(1 - z * z);
            var axis = new Vector3(xy * Mathf.Cos(angle), z, xy * Mathf.Sin(angle));
            float inner = Mathf.Clamp01(minRange);
            float radius = Mathf.Pow(Range(inner * inner * inner, 1), 1f / 3f);
            Vector3 offset = Vector3.Scale(axis, ellipsoid) * radius;
            Vector3 tangent = Vector3.Cross(tangentVelocity, axis);
            Vector3 local = localVelocity + SignedVector(randomVelocity) + tangent;
            Vector3 world = worldVelocity + movement * emitterVelocityScale;
            var particle = new ParticleSystem.EmitParams();
            particle.position = worldSpace ? transform.TransformPoint(offset) : offset;
            particle.velocity = worldSpace ? transform.TransformDirection(local) + world : local + transform.InverseTransformDirection(world);
            particle.startLifetime = Range(minEnergy, maxEnergy);
            particle.startSize = Range(minSize, maxSize);
            particle.startColor = Color.white;
            systemParticles.Emit(particle, 1);
        }
    }

    public void Emit()
    {
        pendingBurst = false;
        Spawn(Mathf.RoundToInt(Range(minEmission, maxEmission)));
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0) return;
        movement = (transform.position - previousPosition) / dt;
        previousPosition = transform.position;
        if (pendingBurst) Emit();
        else if (emitting && !oneShot)
        {
            remainder += Range(minEmission, maxEmission) * dt;
            int count = Mathf.FloorToInt(remainder);
            remainder -= count;
            Spawn(count);
        }
        if (systemParticles == null || systemParticles.particleCount == 0) return;
        int n = systemParticles.GetParticles(live);
        float speedScale = Mathf.Pow(Mathf.Max(0, damping), dt);
        for (int i = 0; i < n; i++)
        {
            live[i].velocity = live[i].velocity * speedScale + (force + SignedVector(randomForce)) * dt;
            live[i].startSize = Mathf.Max(0, live[i].startSize + sizeGrow * dt);
        }
        systemParticles.SetParticles(live, n);
    }
}
