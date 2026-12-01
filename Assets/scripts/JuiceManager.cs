using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class JuiceManager : MonoBehaviour
{
    public static JuiceManager Instance { get; private set; }
    public static bool Enabled = true;

    [Header("Particles")]
    [SerializeField] Material particleMaterial;

    [Header("Post-processing")]
    [SerializeField] Volume volume; 

    [Header("Tuning")]
    [SerializeField] float hitStopScale = 0.05f;

    ParticleSystem hitFx, pickupFx, deathFx, dustFx, winFx;
    Camera cam;

    float shakeLeft, shakeDur, shakeMag;
    Vector3 shakeOffset;

    bool hitStopActive;
    float hitStopEnd, savedScale = 1f;

    Vignette vignette;
    float vigBaseIntensity, vigPulse;
    Color vigBaseColor;

    void Awake()
    {
        Instance = this;
        Enabled = true;

        if (!particleMaterial)
        {
            var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (!sh) sh = Shader.Find("Sprites/Default");
            particleMaterial = new Material(sh);
        }

        hitFx    = MakeSystem("Fx_Hit",    0.35f, 4.5f, 0.14f,  0.0f, 60,  false, false);
        pickupFx = MakeSystem("Fx_Pickup", 0.45f, 3.0f, 0.12f, -0.2f, 60,  false, false);
        deathFx  = MakeSystem("Fx_Death",  0.60f, 5.5f, 0.20f,  0.6f, 120, false, false);
        dustFx   = MakeSystem("Fx_Dust",   0.35f, 1.6f, 0.16f, -0.1f, 40,  true,  false);
        winFx    = MakeSystem("Fx_Win",    1.00f, 6.0f, 0.18f,  0.8f, 150, false, true); 

        if (!volume) volume = FindFirstObjectByType<Volume>();
        if (volume && volume.profile.TryGet(out vignette))
        {
            vigBaseIntensity = vignette.intensity.value;
            vigBaseColor = vignette.color.value;
        }
    }

    void OnEnable()
    {
        RenderPipelineManager.beginCameraRendering += OnBeginCamera;
        RenderPipelineManager.endCameraRendering += OnEndCamera;
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
        RenderPipelineManager.endCameraRendering -= OnEndCamera;
        RestoreTime();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        RestoreTime();
    }

    public static void Hit(Vector3 pos)                  { if (Ok) Instance.DoHit(pos, true); }
    public static void EnemyHit(Vector3 pos)             { if (Ok) Instance.DoHit(pos, false); }
    public static void Pickup(Vector3 pos, Color color)  { if (Ok) Instance.Burst(Instance.pickupFx, pos, color, 12); }
    public static void Death(Vector3 pos)                { if (Ok) Instance.DoDeath(pos); }
    public static void Land(Vector3 pos)                 { if (Ok) Instance.Burst(Instance.dustFx, pos, new Color(0.85f, 0.8f, 0.7f, 0.8f), 6); }
    public static void Win(Vector3 pos)                  { if (Ok) Instance.Burst(Instance.winFx, pos, new Color(1f, 0.9f, 0.3f), 60); }
    public static void Shake(float magnitude, float duration) { if (Ok) Instance.AddShake(magnitude, duration); }
    public static void HitStop(float duration)           { if (Ok) Instance.StartHitStop(duration); }

    static bool Ok => Enabled && Instance != null;

    public static void SetEnabled(bool on)
    {
        Enabled = on;
        if (Instance && Instance.volume) Instance.volume.enabled = on;
    }

    void DoHit(Vector3 pos, bool player)
    {
        if (player)
        {
            Burst(hitFx, pos, new Color(1f, 0.25f, 0.2f), 14);
            AddShake(0.18f, 0.20f);
            StartHitStop(0.06f);
            vigPulse = 1f;
        }
        else
        {
            Burst(hitFx, pos, new Color(1f, 0.95f, 0.6f), 8);
            AddShake(0.06f, 0.10f);
            StartHitStop(0.03f);
        }
    }

    void DoDeath(Vector3 pos)
    {
        Burst(deathFx, pos, new Color(1f, 0.55f, 0.15f), 30);
        AddShake(0.25f, 0.30f);
        StartHitStop(0.08f);
    }

    void Burst(ParticleSystem ps, Vector3 pos, Color color, int count)
    {
        var ep = new ParticleSystem.EmitParams
        {
            position = pos,
            applyShapeToPosition = true,
            startColor = color
        };
        ps.Emit(ep, count);
    }

    ParticleSystem MakeSystem(string name, float life, float speed, float size, float gravity,
                              int max, bool coneUp, bool unscaled)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        if (coneUp) go.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
        var ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.useUnscaledTime = unscaled;
        main.maxParticles = max;
        main.startLifetime = life;
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.6f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
        main.gravityModifier = gravity;

        var emission = ps.emission; emission.enabled = false;

        var shape = ps.shape;
        shape.enabled = true;
        if (coneUp) { shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 35f; shape.radius = 0.2f; }
        else        { shape.shapeType = ParticleSystemShapeType.Circle; shape.radius = 0.05f; }

        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                  new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        col.color = g;

        var sz = ps.sizeOverLifetime;
        sz.enabled = true;
        sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = particleMaterial;
        r.sortingOrder = 100;
        return ps;
    }

    void AddShake(float mag, float dur)
    {
        float current = shakeDur > 0f ? shakeMag * Mathf.Clamp01(shakeLeft / shakeDur) : 0f;
        if (mag < current) return;
        shakeMag = mag; shakeDur = dur; shakeLeft = dur;
    }

    void OnBeginCamera(ScriptableRenderContext ctx, Camera c)
    {
        if (!cam) cam = Camera.main;
        if (c != cam || shakeOffset == Vector3.zero) return;
        c.transform.position += shakeOffset;
    }

    void OnEndCamera(ScriptableRenderContext ctx, Camera c)
    {
        if (c != cam || shakeOffset == Vector3.zero) return;
        c.transform.position -= shakeOffset;
    }

    void Update()
    {
        if (shakeLeft > 0f)
        {
            shakeLeft -= Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(shakeLeft / shakeDur);
            Vector2 r = Random.insideUnitCircle * shakeMag * k * k;
            shakeOffset = new Vector3(r.x, r.y, 0f);
        }
        else shakeOffset = Vector3.zero;

        if (vignette != null && vigPulse > 0f)
        {
            vigPulse = Mathf.MoveTowards(vigPulse, 0f, Time.unscaledDeltaTime * 3f);
            vignette.intensity.Override(vigBaseIntensity + 0.25f * vigPulse);
            vignette.color.Override(Color.Lerp(vigBaseColor, new Color(0.7f, 0f, 0f), vigPulse));
        }

        if (hitStopActive && Time.unscaledTime >= hitStopEnd) RestoreTime();
    }

    void StartHitStop(float duration)
    {
        if (Time.timeScale < 0.5f && !hitStopActive) return;
        if (!hitStopActive)
        {
            savedScale = Time.timeScale;
            hitStopActive = true;
        }
        hitStopEnd = Mathf.Max(hitStopEnd, Time.unscaledTime + duration);
        Time.timeScale = hitStopScale;
    }

    void RestoreTime()
    {
        if (!hitStopActive) return;
        hitStopActive = false;
        if (Mathf.Approximately(Time.timeScale, hitStopScale)) Time.timeScale = savedScale;
    }

    public static void Spark(Vector3 pos, Color color)
    {
        if (Ok) Instance.Burst(Instance.hitFx, pos, color, 6);
    }
}
