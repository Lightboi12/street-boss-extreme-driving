using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light sun;
    [Range(0, 24)] public float hour = 9f;
    public float dayLengthMinutes = 10f;
    public Color dayColor = new Color(1f, 0.96f, 0.88f), duskColor = new Color(1f, 0.55f, 0.3f), nightColor = new Color(0.1f, 0.12f, 0.3f);

    public bool IsNight { get; private set; }
    float carCheck;

    void Update()
    {
        hour = (hour + Time.deltaTime * 24f / (dayLengthMinutes * 60f)) % 24f;
        float daylight = Mathf.Clamp01(Mathf.Sin((hour - 6f) / 12f * Mathf.PI) * 2f);   // 0 at night, 1 at midday
        float angle = (hour / 24f) * 360f - 90f;
        sun.transform.rotation = Quaternion.Euler(angle, 30f, 0f);
        sun.intensity = daylight * 1.2f;
        sun.color = Color.Lerp(duskColor, dayColor, Mathf.Clamp01(daylight * 1.5f));
        RenderSettings.ambientIntensity = Mathf.Lerp(0.25f, 1f, daylight);
        RenderSettings.ambientLight = Color.Lerp(nightColor, Color.white, daylight);

        bool night = daylight < 0.25f;
        carCheck -= Time.deltaTime;
        if (night != IsNight || carCheck <= 0f)
        {
            IsNight = night; carCheck = 5f;
            foreach (var c in FindObjectsOfType<CarController>()) c.SetHeadlights(night);
        }
    }
}
