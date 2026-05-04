using UnityEngine;
public class AtmosphereManager : MonoBehaviour
{
    [Header("Polvo")]
    [SerializeField] private int dustCount = 40;
    [SerializeField] private Color dustColor = new Color(0.7f, 0.65f, 0.55f, 0.15f);
    [Header("Humo")]
    [SerializeField] private int smokeCount = 8;
    [SerializeField] private Color smokeColor = new Color(0.4f, 0.4f, 0.45f, 0.06f);
    private ParticleSystem dustPS;
    private ParticleSystem smokePS;
    private void Start()
    {
        CreateDustSystem();
        CreateSmokeSystem();
    }
    private void CreateDustSystem()
    {
        GameObject dustObj = new GameObject("DustParticles");
        dustObj.transform.SetParent(transform);
        dustObj.transform.localPosition = Vector3.zero;
        dustPS = dustObj.AddComponent<ParticleSystem>();
        dustPS.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = dustPS.main;
        main.duration = 8f;
        main.maxParticles = dustCount;
        main.startLifetime = 6f;
        main.startSpeed = 0.15f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.08f);
        main.startColor = dustColor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.playOnAwake = false;
        main.loop = true;
        main.gravityModifier = -0.01f;
        var emission = dustPS.emission;
        emission.rateOverTime = dustCount / 4f;
        var shape = dustPS.shape;
        shape.shapeType = ParticleSystemShapeType.Rectangle;
        shape.scale = new Vector3(18f, 12f, 1f);
        var colorOverLifetime = dustPS.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 0.2f),
                new GradientAlphaKey(1f, 0.8f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = g;
        var noise = dustPS.noise;
        noise.enabled = true;
        noise.strength = 0.3f;
        noise.frequency = 0.5f;
        noise.scrollSpeed = 0.1f;
        var renderer = dustObj.GetComponent<ParticleSystemRenderer>();
        renderer.sortingOrder = 95;
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        dustPS.Play();
    }
    private void CreateSmokeSystem()
    {
        GameObject smokeObj = new GameObject("SmokeParticles");
        smokeObj.transform.SetParent(transform);
        smokeObj.transform.localPosition = Vector3.zero;
        smokePS = smokeObj.AddComponent<ParticleSystem>();
        smokePS.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = smokePS.main;
        main.duration = 12f;
        main.maxParticles = smokeCount;
        main.startLifetime = 10f;
        main.startSpeed = 0.05f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.8f, 2f);
        main.startColor = smokeColor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.playOnAwake = false;
        main.loop = true;
        var emission = smokePS.emission;
        emission.rateOverTime = smokeCount / 5f;
        var shape = smokePS.shape;
        shape.shapeType = ParticleSystemShapeType.Rectangle;
        shape.scale = new Vector3(16f, 10f, 1f);
        var sizeOverLifetime = smokePS.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve(
            new Keyframe(0f, 0.5f),
            new Keyframe(0.5f, 1f),
            new Keyframe(1f, 0.3f)
        );
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);
        var colorOverLifetime = smokePS.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 0.3f),
                new GradientAlphaKey(0.5f, 0.7f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = g;
        var noise = smokePS.noise;
        noise.enabled = true;
        noise.strength = 0.15f;
        noise.frequency = 0.3f;
        var renderer = smokeObj.GetComponent<ParticleSystemRenderer>();
        renderer.sortingOrder = 94;
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        smokePS.Play();
    }
}
