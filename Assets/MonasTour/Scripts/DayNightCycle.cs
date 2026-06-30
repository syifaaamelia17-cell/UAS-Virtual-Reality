using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Lighting")]
    public Light sunLight;
    public float dayDuration = 120f;

    [Header("Colors")]
    public Gradient sunColor;
    public Gradient ambientColor;
    public Gradient fogColor;

    [Header("Intensity")]
    public AnimationCurve sunIntensity;

    float timeOfDay = 0.25f;

    void Start()
    {
        if (sunLight == null) sunLight = FindAnyObjectByType<Light>();
        if (sunIntensity.length == 0)
        {
            sunIntensity = AnimationCurve.EaseInOut(0, 0, 0.5f, 1);
            sunIntensity.AddKey(0.5f, 1);
            sunIntensity.AddKey(1, 0);
        }
    }

    void Update()
    {
        timeOfDay += Time.deltaTime / dayDuration;
        if (timeOfDay > 1f) timeOfDay -= 1f;

        float sunAngle = timeOfDay * 360f;
        sunLight.transform.rotation = Quaternion.Euler(sunAngle - 90f, -30f, 0);

        sunLight.color = sunColor.Evaluate(timeOfDay);
        sunLight.intensity = sunIntensity.Evaluate(timeOfDay);

        RenderSettings.ambientLight = ambientColor.Evaluate(timeOfDay);
        RenderSettings.fogColor = fogColor.Evaluate(timeOfDay);
    }
}
