using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

/// <summary>Persistent 2D music with continuous Stage 1/2 playback and soft scene/loop crossfades.</summary>
public sealed class StageMusicPlayer : MonoBehaviour
{
    [SerializeField] private AudioClip parkourMusic;
    [SerializeField] private AudioClip sandboxMusic;
    [SerializeField, Range(0, 1)] private float parkourVolume = 0.22f;
    [SerializeField, Range(0, 1)] private float sandboxVolume = 0.22f;
    [SerializeField, Min(0.1f)] private float entryFadeSeconds = 1.8f;
    [SerializeField, Min(0.1f)] private float transitionSeconds = 2.5f;
    [SerializeField, Min(0.1f)] private float loopBlendSeconds = 1.5f;
    [SerializeField] private AudioMixerGroup musicOutput;
    private static StageMusicPlayer instance;
    private readonly AudioSource[] sources = new AudioSource[2];
    private Coroutine transition;
    private int active;
    private int requestedStage;
    public bool IsTransitioning => transition != null;
    public int CurrentMusicStage => requestedStage;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        if (instance != null) return;
        var prefab = Resources.Load<GameObject>("FlowUI/StageMusic");
        if (prefab != null && prefab.activeSelf)
            Instantiate(prefab).name = "StageMusic";
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (instance == null) return;
        if (scene.name == "Phase3Sandbox") instance.SelectMusic(3);
    }

    public static void StartParkourMusic()
    {
        if (instance != null) instance.SelectMusic(1);
    }

    private void Start()
    {
        // Enter Play Mode can retain the open scene without raising sceneLoaded.
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
        for (int i = 0; i < sources.Length; i++)
        {
            sources[i] = gameObject.AddComponent<AudioSource>();
            sources[i].playOnAwake = false;
            sources[i].spatialBlend = 0;
            sources[i].volume = 0;
            sources[i].loop = false;
            sources[i].outputAudioMixerGroup = musicOutput;
        }
    }

    public void SelectMusic(int stage)
    {
        if (stage == 2) stage = 1;
        if (stage == requestedStage) return;
        AudioClip clip = stage == 3 ? sandboxMusic : parkourMusic;
        if (clip == null) return;
        bool first = requestedStage == 0;
        requestedStage = stage;
        BeginCrossfade(clip, stage == 3 ? sandboxVolume : parkourVolume,
            first ? entryFadeSeconds : transitionSeconds);
    }

    private void Update()
    {
        if (transition != null || requestedStage == 0) return;
        AudioSource current = sources[active];
        if (current.clip == null || current.clip.length < loopBlendSeconds * 3) return;
        float remaining = current.clip.length - current.time;
        if (current.isPlaying && remaining <= loopBlendSeconds + 0.2f)
            BeginCrossfade(current.clip, requestedStage == 3 ? sandboxVolume : parkourVolume,
                Mathf.Max(0.1f, remaining - 0.05f));
    }

    private void BeginCrossfade(AudioClip clip, float volume, float duration)
    {
        if (transition != null) StopCoroutine(transition);
        transition = StartCoroutine(Crossfade(clip, volume, duration));
    }

    private IEnumerator Crossfade(AudioClip clip, float volume, float duration)
    {
        // Keep the louder source intact if a scene change interrupts a loop blend.
        int outgoing = sources[0].volume >= sources[1].volume ? 0 : 1;
        int incoming = 1 - outgoing;
        float spareVolume = sources[incoming].volume;
        if (spareVolume > 0.001f)
        {
            float clearing = 0;
            while (clearing < 0.15f)
            {
                clearing += Time.unscaledDeltaTime;
                sources[incoming].volume = Mathf.Lerp(spareVolume, 0, Mathf.Clamp01(clearing / 0.15f));
                yield return null;
            }
        }
        sources[incoming].Stop();
        sources[incoming].clip = clip;
        sources[incoming].volume = 0;
        sources[incoming].time = 0;
        sources[incoming].Play();
        float from = sources[outgoing].volume;
        float elapsed = 0;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0, 1, Mathf.Clamp01(elapsed / duration));
            // Interpolate power rather than raw amplitude to avoid a hollow midpoint.
            sources[outgoing].volume = from * Mathf.Sqrt(1 - t);
            sources[incoming].volume = volume * Mathf.Sqrt(t);
            yield return null;
        }
        sources[outgoing].volume = 0;
        sources[outgoing].Stop();
        sources[incoming].volume = volume;
        active = incoming;
        transition = null;
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
