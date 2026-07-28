using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
public class LegoTwinkle : MonoBehaviour
{
    public enum Mode { Pulse, Twinkle }

    [Header("Target")]
    [Tooltip("Renderer yang akan diberi efek. Jika kosong, ambil Renderer di GameObject ini.")]
    public Renderer targetRenderer;

    [Header("Efek")]
    public Mode mode = Mode.Twinkle;
    [ColorUsage(true, true)] public Color emissionColor = Color.white; // HDR on
    [Range(0f, 10f)] public float minIntensity = 0.2f;
    [Range(0f, 10f)] public float maxIntensity = 3.5f;

    [Header("Kecepatan")]
    [Tooltip("Kecepatan denyut/kerlip utama")]
    [Range(0.1f, 10f)] public float speed = 2.0f;
    [Tooltip("Kasar/acak untuk mode Twinkle (noise). 0=halus")]
    [Range(0f, 5f)] public float twinkleRoughness = 1.25f;

    [Header("Variasi Antar-Objek")]
    [Tooltip("Seed variasi agar tiap objek punya fase berbeda")]
    public int randomSeed = 0;
    [Range(0f, 1f)] public float instanceOffset = 0.35f; // offset fase per-instance

    [Header("Opsional: Sinkron ke Light")]
    [Tooltip("Jika diisi, intensitas Light ikut mengikuti emisi")]
    public Light optionalLight;
    [Range(0f, 5f)] public float lightMaxIntensity = 1.5f;

    // --- internal ---
    MaterialPropertyBlock _mpb;
    int _emissionID;
    float _tOffset;

    void Reset()
    {
        targetRenderer = GetComponent<Renderer>();
        optionalLight = GetComponentInChildren<Light>();
        randomSeed = Random.Range(0, 100000);
    }

    void OnEnable()
    {
        if (!targetRenderer) targetRenderer = GetComponent<Renderer>();
        if (_mpb == null) _mpb = new MaterialPropertyBlock();
        _emissionID = Shader.PropertyToID("_EmissionColor");

        // aktifkan kata kunci emission di semua material renderer
        if (targetRenderer)
        {
            foreach (var mat in targetRenderer.sharedMaterials)
            {
                if (mat) mat.EnableKeyword("_EMISSION");
            }
        }

        // offset fase biar tiap instance beda
        _tOffset = randomSeed * 0.01337f + instanceOffset;
    }

    void Update()
    {
        if (!targetRenderer) return;

        float t = Application.isPlaying ? Time.time : Time.realtimeSinceStartup;
        float base01 = 0f;

        if (mode == Mode.Pulse)
        {
            // 0..1 halus
            base01 = 0.5f + 0.5f * Mathf.Sin((t + _tOffset) * speed * Mathf.PI * 2f);
        }
        else // Twinkle
        {
            // Perlin noise 0..1, tambah lapisan noise supaya “berbintang”
            float n1 = Mathf.PerlinNoise((t + _tOffset) * speed, 0.123f);
            float n2 = Mathf.PerlinNoise((t + _tOffset) * speed * (1f + twinkleRoughness), 7.89f);
            base01 = Mathf.Clamp01(0.6f * n1 + 0.4f * n2);
            // sedikit “spark” cepat
            float spark = Mathf.PerlinNoise((t + _tOffset) * speed * 4f, 3.21f);
            base01 = Mathf.Clamp01(Mathf.Lerp(base01, spark, 0.2f));
        }

        float intensity = Mathf.Lerp(minIntensity, maxIntensity, Smooth(base01));

        // set emission pakai MPB
        targetRenderer.GetPropertyBlock(_mpb);
        _mpb.SetColor(_emissionID, emissionColor * intensity);
        targetRenderer.SetPropertyBlock(_mpb);

        // sinkron ke Light opsional
        if (optionalLight)
        {
            optionalLight.intensity = Mathf.Lerp(0f, lightMaxIntensity, base01);
        }
    }

    // kurva S biar lebih “cinematic”
    static float Smooth(float x)
    {
        // smoothstep lalu sedikit power untuk highlight
        x = x * x * (3f - 2f * x);
        return Mathf.Pow(x, 1.1f);
    }
}
