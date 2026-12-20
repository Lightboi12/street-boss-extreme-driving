using UnityEngine;

public class RainController : MonoBehaviour
{
    public ParticleSystem rain;          // looping, world-space, emitter above the camera
    public Transform follow;             // main camera
    [Range(0, 1)] public float rainChance = 0.25f;
    public float checkEverySeconds = 90f;
    public float wetGrip = 0.75f;
    public bool Raining { get; private set; }

    float timer;

    void Start() { SetRaining(false); timer = checkEverySeconds; }

    void Update()
    {
        if (follow && rain) rain.transform.position = follow.position + Vector3.up * 15f;
        timer -= Time.deltaTime;
        if (timer <= 0f) { timer = checkEverySeconds; SetRaining(Random.value < rainChance); }
    }

    public void SetRaining(bool on)
    {
        Raining = on;
        if (rain) { var e = rain.emission; e.enabled = on; }
        RenderSettings.fog = on;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = on ? 0.012f : 0f;
        CarController.GripMultiplier = on ? wetGrip : 1f;
    }

    void OnDestroy() { CarController.GripMultiplier = 1f; }
}
