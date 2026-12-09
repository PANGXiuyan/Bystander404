using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

internal sealed class Phase2PaperScenery : MonoBehaviour
{
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private readonly List<Sprite> sprites = new List<Sprite>();
    private static readonly int Glow = Shader.PropertyToID("_Glow");
    private const float FadeSeconds = 0.28f;
    private MaterialPropertyBlock glowProperties;
    private Material lampsMaterial;
    private Phase2Controller settings;
    private Mesh paperMesh;
    private Material paperTop;
    private Material paperEdge;
    private readonly List<PlatformLamp> lamps = new List<PlatformLamp>();
    private Transform player;
    private Light fillLight;
    private float previousFillIntensity;
    private Camera view;

    private sealed class PlatformLamp
    {
        public Bounds Sensor;
        public AudioSource Audio;
        public Light Light;
        public SpriteRenderer Artwork;
        public bool Triggered;
        public float BrightIntensity;
    }
    private CameraClearFlags previousClearFlags;
    private Color previousBackground;

    private void Start()
    {
        glowProperties = new MaterialPropertyBlock();
        settings = GetComponentInParent<Phase2Controller>();
        Shader shadeShader = Resources.Load<Shader>("Phase2Paper/PaperLanternGlow");
        if (shadeShader != null)
            lampsMaterial = new Material(shadeShader);
        view = Camera.main;
        if (view != null)
        {
            previousClearFlags = view.clearFlags;
            previousBackground = view.backgroundColor;
        }

        player = GameObject.Find("Player")?.transform;
        fillLight = GameObject.Find("Directional Light")?.GetComponent<Light>();
        if (fillLight != null)
            previousFillIntensity = fillLight.intensity;
        ApplyNightSky();

        bool left = true;
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            string name = root.name;
            if (name.StartsWith("Platform_", System.StringComparison.Ordinal))
            {
                Tint(root, new Color32(189, 145, 111, 255));
                if (root.TryGetComponent(out MeshRenderer platform))
                {
                    ApplyPaperSurface(platform);
                    AddPlatformLamp(platform.bounds, left, name);
                    left = !left;
                }
            }
            else if (name.StartsWith("Hurdle_", System.StringComparison.Ordinal) ||
                     name == "RotatingBar" || name == "TallBlock")
                Tint(root, new Color32(167, 107, 138, 255));
        }

        AddProp("PaperTree", new Vector3(-7.8f, -1.3f, 10), 7);
        AddProp("PaperTree", new Vector3(7.5f, -1.8f, 17), 7.4f);
        AddProp("PaperPennants", new Vector3(-5.8f, 3.4f, 10), 1.3f);
        AddProp("PaperCrane", new Vector3(3.3f, 0.04f, 4.0f), 0.55f);

    }

    private void AddPlatformLamp(Bounds platform, bool left, string platformName)
    {
        float side = left ? -1f : 1f;
        float height = Mathf.Clamp(platform.size.x * 0.57f + 0.45f, 2.05f, 3.55f);
        var foot = new Vector3(platform.center.x + side * (platform.extents.x + 0.12f),
            platform.max.y, platform.center.z + platform.extents.z * 0.12f);
        SpriteRenderer artwork = AddProp("PaperLantern", foot, height);
        if (artwork != null)
        {
            artwork.name = "Paper Lantern Shade - " + platformName;
            artwork.flipX = !left;
            if (lampsMaterial != null) artwork.sharedMaterial = lampsMaterial;
        }

        Light light = new GameObject("Paper Lantern - " + platformName).AddComponent<Light>();
        light.transform.SetParent(transform, false);
        light.transform.position = foot + new Vector3(-side * height * 0.23f, height * 0.76f, 0);
        light.type = LightType.Point;
        light.color = new Color32(255, 183, 101, 255);
        // Aim for useful illumination across about two thirds of each landing.
        float coverage = platform.size.x * 0.67f;
        float reach = new Vector3(coverage, height * 0.76f, platform.extents.z * 0.72f).magnitude;
        light.range = reach * 1.35f;
        var audio = light.gameObject.AddComponent<AudioSource>();
        audio.playOnAwake = false;
        audio.spatialBlend = 1f;
        audio.rolloffMode = AudioRolloffMode.Linear;
        audio.minDistance = 7f;
        audio.maxDistance = 22f;
        audio.dopplerLevel = 0f;
        audio.outputAudioMixerGroup = settings.LanternSfxOutput;

        float firstZ = platform.min.z - 0.1f;
        if (platformName == "Platform_Start" && settings.Phase2Start != null)
            firstZ = Mathf.Max(firstZ, Mathf.Min(platform.max.z - 0.3f,
                settings.Phase2Start.position.z + settings.StartingLanternDelayDistance));
        float lastZ = Mathf.Min(platform.max.z + 0.15f, firstZ + settings.LanternTriggerDepth);
        var sensor = new Bounds();
        sensor.SetMinMax(new Vector3(platform.min.x - settings.LanternSidePadding, platform.max.y - 0.35f, firstZ),
            new Vector3(platform.max.x + settings.LanternSidePadding, platform.max.y + 2.8f, lastZ));
        var lamp = new PlatformLamp
        {
            Sensor = sensor, Light = light, Artwork = artwork, Audio = audio,
            BrightIntensity = 6.5f + reach
        };
        lamps.Add(lamp);
        ResetLamp(lamp);
    }

    private void Update()
    {
        if (player == null) return;
        Vector3 position = player.position;
        foreach (PlatformLamp lamp in lamps)
        {
            lamp.Audio.mute = settings.LanternSfxMuted;
            if (!lamp.Triggered && lamp.Sensor.Contains(position))
            {
                lamp.Triggered = true;
                lamp.Light.enabled = true;
                lamp.Light.intensity = lamp.BrightIntensity * 0.15f;
                SetShade(lamp, 0.15f);
                if (!lamp.Audio.mute && settings.LanternClick != null && settings.LanternSfxVolume > 0f)
                    lamp.Audio.PlayOneShot(settings.LanternClick, settings.LanternSfxVolume);
            }

            if (!lamp.Triggered || lamp.Light.intensity >= lamp.BrightIntensity) continue;
            lamp.Light.intensity = Mathf.MoveTowards(lamp.Light.intensity, lamp.BrightIntensity,
                Time.deltaTime * lamp.BrightIntensity / FadeSeconds);
            SetShade(lamp, lamp.Light.intensity / lamp.BrightIntensity);
        }
    }

    private void OnEnable()
    {
        ApplyNightSky();
        foreach (PlatformLamp lamp in lamps)
            ResetLamp(lamp);
    }

    private void ResetLamp(PlatformLamp lamp)
    {
        lamp.Triggered = false;
        lamp.Audio.Stop();
        lamp.Light.intensity = 0f;
        lamp.Light.enabled = false;
        SetShade(lamp, 0f);
    }

    private void SetShade(PlatformLamp lamp, float amount)
    {
        if (lamp.Artwork == null) return;
        if (lampsMaterial == null)
        {
            lamp.Artwork.color = Color.Lerp(new Color(0.48f, 0.44f, 0.52f), Color.white, amount);
            return;
        }
        lamp.Artwork.GetPropertyBlock(glowProperties);
        glowProperties.SetFloat(Glow, amount);
        lamp.Artwork.SetPropertyBlock(glowProperties);
    }

    private void OnDisable()
    {
        if (fillLight != null)
            fillLight.intensity = previousFillIntensity;
        if (view == null) return;
        view.clearFlags = previousClearFlags;
        view.backgroundColor = previousBackground;
    }

    private void OnDestroy()
    {
        Destroy(lampsMaterial);
        Destroy(paperMesh);
        Destroy(paperTop);
        Destroy(paperEdge);
        foreach (Sprite sprite in sprites)
            Destroy(sprite);
    }

    private void ApplyNightSky()
    {
        if (fillLight != null)
            fillLight.intensity = previousFillIntensity * 0.3f;
        if (view == null) return;
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = new Color32(36, 29, 60, 255);
    }

    private void ApplyPaperSurface(MeshRenderer platform)
    {
        MeshFilter filter = platform.GetComponent<MeshFilter>();
        if (filter == null || filter.sharedMesh == null || platform.sharedMaterial == null)
            return;

        if (paperMesh == null)
        {
            Mesh source = filter.sharedMesh;
            paperMesh = Instantiate(source);
            paperMesh.name = "Folded paper platform";
            Vector3[] vertices = source.vertices;
            Vector3[] normals = source.normals;
            var uv = new Vector2[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 vertex = vertices[i];
                Vector3 normal = normals[i];
                uv[i] = normal.y > 0.5f
                    ? new Vector2(vertex.x + 0.5f, vertex.z + 0.5f)
                    : new Vector2((Mathf.Abs(normal.x) > 0.5f ? vertex.z : vertex.x) + 0.5f, vertex.y + 0.5f);
            }

            var top = new List<int>();
            var edges = new List<int>();
            int[] indices = source.triangles;
            for (int i = 0; i < indices.Length; i += 3)
            {
                List<int> face = normals[indices[i]].y > 0.5f ? top : edges;
                face.Add(indices[i]);
                face.Add(indices[i + 1]);
                face.Add(indices[i + 2]);
            }
            paperMesh.uv = uv;
            paperMesh.subMeshCount = 2;
            paperMesh.SetTriangles(top, 0);
            paperMesh.SetTriangles(edges, 1);
            paperTop = CreatePaperMaterial(platform.sharedMaterial, "PaperTop");
            paperEdge = CreatePaperMaterial(platform.sharedMaterial, "PaperEdge");
        }

        filter.sharedMesh = paperMesh;
        platform.SetPropertyBlock(null);
        platform.sharedMaterials = new[] { paperTop, paperEdge };
    }

    private static Material CreatePaperMaterial(Material original, string textureName)
    {
        var paper = new Material(original);
        paper.SetColor(BaseColor, Color.white);
        paper.SetTexture("_BaseMap", Resources.Load<Texture2D>("Phase2Paper/" + textureName));
        paper.SetFloat("_Smoothness", 0.08f);
        return paper;
    }

    private static void Tint(GameObject root, Color color)
    {
        var properties = new MaterialPropertyBlock();
        foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>(true))
        {
            renderer.GetPropertyBlock(properties);
            properties.SetColor(BaseColor, color);
            renderer.SetPropertyBlock(properties);
        }
    }

    private SpriteRenderer AddProp(string name, Vector3 position, float height)
    {
        Texture2D texture = Resources.Load<Texture2D>("Phase2Paper/" + name);
        if (texture == null) return null;

        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0), texture.height / height);
        sprites.Add(sprite);
        var decoration = new GameObject(name).AddComponent<SpriteRenderer>();
        decoration.transform.SetParent(transform, false);
        decoration.transform.position = position;
        decoration.sprite = sprite;
        return decoration;
    }
}
