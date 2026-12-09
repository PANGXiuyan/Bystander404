#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Sets up supplied music and checks bilingual letter layout and music continuity in Play Mode.</summary>
public static class BilingualMusicCheck
{
    private const string MusicPrefab = "Assets/Resources/FlowUI/StageMusic.prefab";
    private const string Key = "Bystander404.BilingualMusic.Check";
    private const string PreviewKey = "Bystander404.BilingualMusic.Preview";
    private static readonly Stack<IEnumerator> steps = new Stack<IEnumerator>();
    private static double deadline;
    private static int errors;
    private static bool overlap;
    private static bool failed;

    [MenuItem("Tools/Bystander 404/Setup Bilingual Letters and Music")]
    public static void Setup()
    {
        PaperFlowCheck.Setup();
        if (AssetDatabase.LoadAssetAtPath<GameObject>(MusicPrefab) == null)
        {
            float parkourGain = Calibrate("Assets/Resources/StageMusic/Parkour.mp3", 0.035f);
            float sandboxGain = Calibrate("Assets/Resources/StageMusic/Sandbox.ogg", 0.032f);
            var root = new GameObject("StageMusic", typeof(StageMusicPlayer));
            var data = new SerializedObject(root.GetComponent<StageMusicPlayer>());
            data.FindProperty("parkourMusic").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/StageMusic/Parkour.mp3");
            data.FindProperty("sandboxMusic").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/StageMusic/Sandbox.ogg");
            data.FindProperty("parkourVolume").floatValue = parkourGain;
            data.FindProperty("sandboxVolume").floatValue = sandboxGain;
            data.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, MusicPrefab);
            UnityEngine.Object.DestroyImmediate(root);
        }
        // Persist newly added editable language fields without replacing existing Chinese copy.
        foreach (string path in new[] { "Assets/Resources/FlowUI/LetterIntro.prefab",
            "Assets/Resources/FlowUI/EndingLetter.prefab" })
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            EditorUtility.SetDirty(prefab);
            PrefabUtility.SavePrefabAsset(prefab);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("[Bilingual Music] Setup complete. Music gains are editable on FlowUI/StageMusic.");
    }

    private static float Calibrate(string path, float targetRms)
    {
        var importer = (AudioImporter)AssetImporter.GetAtPath(path);
        var settings = importer.defaultSampleSettings;
        settings.loadType = AudioClipLoadType.DecompressOnLoad;
        importer.defaultSampleSettings = settings;
        importer.SaveAndReimport();
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        clip.LoadAudioData();
        int channels = clip.channels, block = 8192;
        float[] buffer = new float[block * channels];
        double sum = 0;
        float peak = 0;
        long count = 0;
        for (int offset = 0; offset < clip.samples; offset += block)
        {
            if (!clip.GetData(buffer, offset)) throw new InvalidOperationException("Cannot analyse supplied music: " + path);
            int samples = Math.Min(block, clip.samples - offset) * channels;
            for (int i = 0; i < samples; i++)
            {
                sum += (double)buffer[i] * buffer[i];
                peak = Mathf.Max(peak, Mathf.Abs(buffer[i]));
            }
            count += samples;
        }
        float rms = (float)Math.Sqrt(sum / Math.Max(1, count));
        float gain = Mathf.Clamp(Mathf.Min(targetRms / Mathf.Max(0.0001f, rms),
            0.18f / Mathf.Max(0.0001f, peak)), 0, 0.5f);
        Debug.Log($"[Bilingual Music] {clip.name}: {clip.length:F1}s, RMS {20 * Mathf.Log10(Mathf.Max(rms, 0.0001f)):F1}dBFS, " +
            $"peak {20 * Mathf.Log10(Mathf.Max(peak, 0.0001f)):F1}dBFS, playback gain {gain:F3}.");
        settings.loadType = AudioClipLoadType.Streaming;
        importer.defaultSampleSettings = settings;
        importer.SaveAndReimport();
        return gain;
    }

    [MenuItem("Tools/Bystander 404/Verify Bilingual Letters and Music %#F9")]
    public static void Launch()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        Setup();
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        SessionState.SetBool(Key, true);
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("Tools/Bystander 404/Preview Bilingual Opening Letter %#F8")]
    public static void Preview()
    {
        if (EditorApplication.isPlaying) { PreviewOpening(); return; }
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        SessionState.SetBool(PreviewKey, true);
        EditorApplication.EnterPlaymode();
    }

    private static void PreviewOpening()
    {
        CheckStartRaycast();
        UnityEngine.Object.FindAnyObjectByType<StartScreenController>().OnStartClicked();
    }

    private static void CheckStartRaycast()
    {
        Canvas.ForceUpdateCanvases();
        foreach (var button in UnityEngine.Object.FindObjectsByType<Button>())
        {
            for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
            {
                if (button.onClick.GetPersistentMethodName(i) != "OnStartClicked") continue;
                Vector2 point = RectTransformUtility.WorldToScreenPoint(null, button.transform.position);
                var hits = new List<RaycastResult>();
                EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = point }, hits);
                string top = hits.Count == 0 ? "none" : hits[0].gameObject.name;
                Debug.Log($"[Bilingual Music] Start raycast: {top}, button={button.name}, screen={point}.");
                Require(hits.Count > 0 && hits[0].gameObject.GetComponentInParent<Button>() == button,
                    "Start button is blocked by another graphic.");
                return;
            }
        }
        throw new InvalidOperationException("Start button binding missing.");
    }

    [InitializeOnLoadMethod]
    private static void Register()
    {
        EditorApplication.playModeStateChanged -= OnPlay;
        EditorApplication.playModeStateChanged += OnPlay;
    }

    private static void OnPlay(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(PreviewKey, false))
        {
            SessionState.EraseBool(PreviewKey);
            EditorApplication.delayCall += PreviewOpening;
            return;
        }
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Key, false)) return;
        SessionState.EraseBool(Key);
        errors = 0; overlap = false; failed = false;
        deadline = EditorApplication.timeSinceStartup + 150;
        Application.logMessageReceived += OnLog;
        steps.Clear();
        steps.Push(Check());
        EditorApplication.update += Tick;
    }

    private static void OnLog(string message, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors++;
    }

    private static void Tick()
    {
        try
        {
            if (EditorApplication.timeSinceStartup > deadline) throw new TimeoutException("Music/UI verification timed out.");
            var music = UnityEngine.Object.FindAnyObjectByType<StageMusicPlayer>();
            if (music != null)
            {
                var sources = music.GetComponents<AudioSource>();
                if (sources.Length == 2 && sources[0].clip != sources[1].clip &&
                    sources[0].isPlaying && sources[1].isPlaying &&
                    sources[0].volume > 0.001f && sources[1].volume > 0.001f)
                    overlap = true;
            }
            if (steps.Count == 0) { Finish(); return; }
            IEnumerator top = steps.Peek();
            if (!top.MoveNext()) steps.Pop();
            else if (top.Current is IEnumerator nested) steps.Push(nested);
        }
        catch (Exception error) { failed = true; Debug.LogException(error); Finish(); }
    }

    private static void Finish()
    {
        Application.logMessageReceived -= OnLog;
        EditorApplication.update -= Tick;
        if (!failed) Debug.Log("[Bilingual Music] PASS: silent title, START-triggered music, envelope opening sounds, bilingual copy fits, original UI flow regression, continuous Stage 1/2, " +
            "Stage 3 crossfade, loop blend, one listener, zero runtime errors.");
        EditorApplication.ExitPlaymode();
        if (Application.isBatchMode) EditorApplication.delayCall += () => EditorApplication.Exit(failed ? 1 : 0);
    }

    private static IEnumerator Wait(float seconds)
    {
        float end = Time.unscaledTime + seconds;
        while (Time.unscaledTime < end) yield return null;
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException("[Bilingual Music] " + message);
    }

    private static AudioSource Audible(StageMusicPlayer music)
    {
        AudioSource best = null;
        foreach (var source in music.GetComponents<AudioSource>())
            if (source.isPlaying && (best == null || source.volume > best.volume)) best = source;
        return best;
    }

    private static void CheckText(PaperLetterController letter, bool ending)
    {
        string prefix = ending ? "Ending" : "";
        Text hint = letter.transform.Find(prefix + "Envelope/OpenHint").GetComponent<Text>();
        Text body = letter.transform.Find(prefix + "LetterPanel/" + prefix + "LetterBody").GetComponent<Text>();
        Text button = letter.transform.Find(prefix + "LetterPanel/" + prefix + "ReadButton/Caption").GetComponent<Text>();
        Require(hint.text.Contains("点击打开") && hint.text.Contains("CLICK TO OPEN"), "Envelope hint is not bilingual.");
        Require(button.text.Contains(ending ? "合上信封" : "继续") && button.text.Contains(ending ? "CLOSE" : "CONTINUE"), "Read button is not bilingual.");
        Require(body.text.Contains(ending ? "post-game survey" : "You have entered"), "English body missing.");
        Canvas.ForceUpdateCanvases();
        foreach (Text text in letter.GetComponentsInChildren<Text>(true))
        {
            Debug.Log($"[Bilingual Music] {letter.name}/{text.name} text height {text.preferredHeight:F1} / {text.rectTransform.rect.height:F1}.");
            Require(text.preferredHeight <= text.rectTransform.rect.height + 1,
                "Bilingual text would be clipped: " + text.name);
        }
    }

    private static IEnumerator Check()
    {
        yield return Wait(2.1f);
        var music = UnityEngine.Object.FindAnyObjectByType<StageMusicPlayer>();
        Require(music != null && UnityEngine.Object.FindObjectsByType<StageMusicPlayer>().Length == 1, "Music manager missing/duplicated.");
        Require(music.CurrentMusicStage == 0 && Audible(music) == null && !music.IsTransitioning,
            "Background music played before START.");
        Debug.Log("[Bilingual Music] Title remains silent before START.");
        CheckStartRaycast();
        var start = UnityEngine.Object.FindAnyObjectByType<StartScreenController>();
        start.OnStartClicked();
        start.OnStartClicked();
        Require(music.CurrentMusicStage == 1 && music.IsTransitioning, "START did not begin the music fade-in.");
        yield return Wait(2.1f);
        AudioSource source = Audible(music);
        foreach (var diagnostic in music.GetComponents<AudioSource>())
            Debug.Log($"[Bilingual Music] stage={music.CurrentMusicStage}, clip={diagnostic.clip?.name}, playing={diagnostic.isPlaying}, volume={diagnostic.volume:F3}, time={diagnostic.time:F2}, listenerPause={AudioListener.pause}, listenerVolume={AudioListener.volume:F2}.");
        Require(source != null && source.clip.name == "Parkour" && source.volume > 0, "Stage 1 music is not playing.");
        float before = source.time;
        music.SelectMusic(2);
        yield return Wait(0.3f);
        Require(Audible(music) == source && source.time > before && !music.IsTransitioning, "Stage 2 restarted or interrupted the track.");
        var intro = UnityEngine.Object.FindAnyObjectByType<LetterIntroController>();
        CheckText(intro, false);

        // Reuse the existing complete flow regression; it switches into the sandbox.
        var regression = (IEnumerator)typeof(PaperFlowCheck).GetMethod("Check",
            BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
        yield return regression;
        yield return Wait(2.8f);
        Require(UnityEngine.Object.FindAnyObjectByType<StageMusicPlayer>() == music, "Music did not persist across scene load.");
        source = Audible(music);
        Require(music.CurrentMusicStage == 3 && source != null && source.clip.name == "Sandbox", "Stage 3 music missing.");
        Require(overlap && !music.IsTransitioning, "Stage change did not crossfade.");
        Require(UnityEngine.Object.FindObjectsByType<AudioListener>().Length == 1, "Audio listeners duplicated/missing.");
        CheckText(UnityEngine.Object.FindAnyObjectByType<EndingLetterController>(), true);

        // Seek near the tail to verify overlapping loop playback without waiting minutes.
        AudioSource old = source;
        source.time = Mathf.Max(0, source.clip.length - 1.2f);
        yield return Wait(0.4f);
        Require(music.IsTransitioning, "Loop did not start a soft blend.");
        yield return Wait(1.6f);
        Require(Audible(music) != old && !music.IsTransitioning && Audible(music).time < 5,
            "Loop did not hand over to the second source.");
        Require(errors == 0, "Runtime Console errors occurred.");
    }
}
#endif
