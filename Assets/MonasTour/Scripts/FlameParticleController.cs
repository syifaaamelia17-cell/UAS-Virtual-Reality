using UnityEngine;

public class FlameParticleController : MonoBehaviour
{
    [Header("Flame Settings")]
    public float flameHeight = 14f;
    public float flameWidth = 3f;
    public Color flameColor = new Color(1f, 0.7f, 0.1f);
    public Color emberColor = new Color(1f, 0.3f, 0f);
    public float emissionRate = 30f;

    ParticleSystem ps;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();
        if (ps == null)
            ps = gameObject.AddComponent<ParticleSystem>();

        SetupParticles();
    }

    void SetupParticles()
    {
        var main = ps.main;
        main.startLifetime = 1.5f;
        main.startSpeed = 3f;
        main.startSize = 0.3f;
        main.startColor = flameColor;
        main.gravityModifier = -0.5f;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 100;

        var emission = ps.emission;
        emission.rateOverTime = emissionRate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 15f;
        shape.radius = flameWidth / 2f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(flameColor, 0f), new GradientColorKey(emberColor, 0.7f), new GradientColorKey(Color.black, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.5f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = gradient;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0.5f, 1f, 2f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

        var particleLight = ps.lights;
        particleLight.enabled = true;
        particleLight.useParticleColor = true;
        particleLight.intensityMultiplier = 0.5f;
        particleLight.range = 10f;

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
    }
}
