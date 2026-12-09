#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Bystander404.Sandbox;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Editor-only setup and Play Mode checks for the three new UI flows.</summary>
public static class PaperFlowCheck
{
    private const string Key = "Bystander404.PaperFlow.Check";
    private static readonly Stack<IEnumerator> steps = new Stack<IEnumerator>();
    private static double deadline;
    private static bool failed;
    private static int runtimeErrors;
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    [MenuItem("Tools/Bystander 404/Setup Paper Flows")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play first.");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/FlowUI"))
            AssetDatabase.CreateFolder("Assets/Resources", "FlowUI");
        SavePrefab<LetterIntroController>("LetterIntro", "LetterIntroRoot");
        SavePrefab<EndingLetterController>("EndingLetter", "EndingLetterRoot");
        SavePrefab<StageBriefing>("StageBriefingPanel", "StageBriefingPanel");
        AssetDatabase.SaveAssets();
        Debug.Log("[Paper Flow] Setup ready; edit text on prefabs in Assets/Resources/FlowUI.");
    }

    private static void SavePrefab<T>(string assetName, string rootName) where T : Component
    {
        string path = "Assets/Resources/FlowUI/" + assetName + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return;
        var root = new GameObject(rootName, typeof(RectTransform), typeof(T));
        PrefabUtility.SaveAsPrefabAsset(root, path);
        UnityEngine.Object.DestroyImmediate(root);
    }

    [MenuItem("Tools/Bystander 404/Verify Paper Flows in Play Mode")]
    public static void Launch()
    {
        Setup();
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        SessionState.SetBool(Key, true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    private static void Register()
    {
        EditorApplication.playModeStateChanged -= OnPlay;
        EditorApplication.playModeStateChanged += OnPlay;
    }

    private static void OnPlay(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Key, false))
        {
            SessionState.EraseBool(Key);
            failed = false;
            runtimeErrors = 0;
            Application.logMessageReceived += OnLog;
            deadline = EditorApplication.timeSinceStartup + 120;
            steps.Clear();
            steps.Push(Check());
            EditorApplication.update += Tick;
        }
    }

    private static void OnLog(string message, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) runtimeErrors++;
    }

    private static void Tick()
    {
        try
        {
            if (EditorApplication.timeSinceStartup > deadline) throw new TimeoutException("Paper flow check timed out.");
            if (steps.Count == 0) { Finish(); return; }
            IEnumerator top = steps.Peek();
            if (!top.MoveNext()) steps.Pop();
            else if (top.Current is IEnumerator nested) steps.Push(nested);
        }
        catch (Exception error) { failed = true; Debug.LogException(error); Finish(); }
    }

    private static void Finish()
    {
        EditorApplication.update -= Tick;
        Application.logMessageReceived -= OnLog;
        if (!failed) Debug.Log("[Paper Flow] PASS: intro order, repeat-click guards, restart, all briefings, ending lock and dismissal.");
        EditorApplication.ExitPlaymode();
        if (Application.isBatchMode)
            EditorApplication.delayCall += () => EditorApplication.Exit(failed ? 1 : 0);
    }

    private static IEnumerator Wait(float seconds)
    {
        float until = Time.unscaledTime + seconds;
        while (Time.unscaledTime < until) yield return null;
    }

    private static void Assert(bool result, string message)
    {
        if (!result) throw new InvalidOperationException("[Paper Flow] " + message);
    }

    private static void Click(Transform root, string name)
    {
        Transform child = root.Find(name);
        Assert(child != null, "Missing " + name);
        Button button = child.GetComponent<Button>();
        Assert(button != null && button.interactable, name + " is not ready.");
        button.onClick.Invoke();
    }

    private static StageBriefing Briefing() => UnityEngine.Object.FindAnyObjectByType<StageBriefing>();

    private static void AssertBilingualBriefing(int stage)
    {
        var briefing = Briefing();
        Assert(briefing.PaperSoundPlayCount == (stage == 2 ? 2 : 1),
            "Briefing paper sound missing or played more than once.");
        int soundsBeforeDuplicate = briefing.PaperSoundPlayCount;
        StageBriefing.Show(stage, null);
        Assert(briefing.PaperSoundPlayCount == soundsBeforeDuplicate,
            "Duplicate briefing request played another paper sound.");
        Debug.Log($"[Paper Audio] Stage {stage} briefing: one paper sound; duplicate request ignored.");
        Text title = briefing.transform.Find("PaperCard/Title").GetComponent<Text>();
        Text body = briefing.transform.Find("PaperCard/Instructions").GetComponent<Text>();
        Text button = briefing.transform.Find("PaperCard/BeginButton/Caption").GetComponent<Text>();
        Assert(title.text.Contains("阶段") && title.text.Contains("STAGE " + stage), "Briefing title is not bilingual.");
        string[] english = { "press A or D", "WASD", "Double-click" };
        Assert(body.text.Contains(english[stage - 1]) && body.text.Contains("<size=28>"), "Briefing instructions missing a language.");
        Assert(button.text.Contains("开始") && button.text.Contains("BEGIN"), "Briefing button is not bilingual.");
        Canvas.ForceUpdateCanvases();
        foreach (Text text in briefing.GetComponentsInChildren<Text>(true))
        {
            Debug.Log($"[Briefing] Stage {stage} / {text.name}: {text.preferredHeight:F1} / {text.rectTransform.rect.height:F1}px.");
            Assert(text.preferredHeight <= text.rectTransform.rect.height + 1, "Briefing text clipped: " + text.name);
        }
    }

    private static void AssertEnglishGateLabels()
    {
        var gates = UnityEngine.Object.FindObjectsByType<ChoiceGate>();
        Assert(gates.Length == 5, "Expected five original choice gates.");
        foreach (var gate in gates)
        {
            string[] names = { "LeftLabel", "RightLabel" };
            string[] choices = { gate.leftChoice, gate.rightChoice };
            for (int i = 0; i < names.Length; i++)
            {
                TextMesh text = gate.transform.Find(names[i]).GetComponent<TextMesh>();
                Assert(text.gameObject.activeInHierarchy && text.text == choices[i], "Original English gate label is missing.");
                foreach (char character in text.text) Assert(character < 128, "Gate option contains non-English characters.");
                Assert(!gate.transform.Find(names[i] + "_Artwork").gameObject.activeSelf, "Bilingual gate artwork still shown.");
                Vector3 size = text.GetComponent<Renderer>().bounds.size;
                Assert(size.x <= 2.3f && size.y <= 0.7f, "English option exceeds the gate sign area.");
                Debug.Log($"[Briefing] Gate {gate.gateIndex} / {names[i]}: {text.text}; size {size.x:F2} x {size.y:F2}.");
            }
        }
    }
    private static bool RunnerStarted(Phase1AutoRunner runner) => (bool)typeof(Phase1AutoRunner)
        .GetField("started", Private).GetValue(runner);

    private static void AssertMask(Transform target)
    {
        Vector2 position = RectTransformUtility.WorldToScreenPoint(null, target.position);
        var pointer = new PointerEventData(EventSystem.current) { position = position };
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);
        Assert(hits.Count > 0 && hits[0].gameObject.GetComponentInParent<StageBriefing>() != null,
            "Briefing does not block underlying interaction.");
    }

    private static IEnumerator Check()
    {
        yield return Wait(0.3f);
        var start = UnityEngine.Object.FindAnyObjectByType<StartScreenController>();
        var runner = UnityEngine.Object.FindAnyObjectByType<Phase1AutoRunner>();
        var player = GameObject.Find("Player");
        Assert(start != null && runner != null, "SampleScene start components missing.");
        AssertEnglishGateLabels();
        start.OnStartClicked();
        start.OnStartClicked();
        yield return Wait(0.23f);
        var intro = UnityEngine.Object.FindAnyObjectByType<LetterIntroController>();
        Assert(intro.State == PaperLetterController.LetterState.Envelope, "Envelope was not shown.");
        Assert(!RunnerStarted(runner), "Runner started before the letter.");
        Vector3 stopped = player.transform.position;
        yield return Wait(0.25f);
        Assert(Vector3.Distance(stopped, player.transform.position) < 0.02f, "Player moved behind letter.");
        Assert(intro.OpenSoundPlayCount == 0 && !intro.GetComponent<AudioSource>().isPlaying,
            "Envelope sound played before opening.");
        Click(intro.transform, "Envelope");
        intro.OpenEnvelope();
        Assert(intro.OpenSoundPlayCount == 1 && intro.GetComponent<AudioSource>().isPlaying,
            "Opening must play one paper sound despite repeated clicks.");
        Debug.Log("[Paper Audio] Opening letter: one sound for one opening; repeated click ignored.");
        yield return Wait(0.35f);
        Assert(intro.State == PaperLetterController.LetterState.Letter, "Letter did not unfold.");
        Assert(!RunnerStarted(runner), "Runner started while letter is open.");
        Click(intro.transform, "LetterPanel/ReadButton");
        intro.ReadLetter();
        yield return Wait(0.4f);
        Assert(!RunnerStarted(runner) && Briefing().IsVisible, "Stage 1 briefing order.");
        AssertBilingualBriefing(1);
        Briefing().Continue();
        Briefing().Continue();
        yield return Wait(0.2f);
        Assert(RunnerStarted(runner) && !Briefing().IsVisible, "Stage 1 did not continue.");
        Assert(!intro.GetComponent<GraphicRaycaster>().enabled, "Intro left a raycaster.");
        Debug.Log("[Paper Flow] Stage 1 PASS.");

        var optionalBriefing = Briefing();
        optionalBriefing.enabled = false;
        bool bypassed = false;
        StageBriefing.Show(2, () => bypassed = true);
        Assert(bypassed && !optionalBriefing.GetComponent<GraphicRaycaster>().enabled,
            "Disabled briefing blocked continuation.");
        optionalBriefing.enabled = true;

        var phase2 = UnityEngine.Object.FindAnyObjectByType<Phase2Controller>();
        typeof(Phase2Controller).GetMethod("EnterPhase2", Private).Invoke(phase2, null);
        yield return Wait(0.25f);
        var movement = player.GetComponent<PlayerController>();
        Assert(!movement.enabled && Briefing().IsVisible, "Stage 2 movement not blocked.");
        AssertBilingualBriefing(2);
        Briefing().Continue();
        yield return Wait(0.2f);
        Assert(movement.enabled, "Stage 2 movement not restored.");
        bool repeated = false;
        StageBriefing.Show(2, () => repeated = true);
        Assert(repeated && !Briefing().IsVisible, "Stage 2 briefing repeated.");
        typeof(Phase2Controller).GetMethod("ReturnToPhase1", Private).Invoke(phase2, null);
        yield return Wait(0.1f);
        Assert(intro.State == PaperLetterController.LetterState.Hidden, "Restart did not reset intro.");
        start.OnStartClicked();
        yield return Wait(0.22f);
        Click(intro.transform, "Envelope");
        Assert(intro.OpenSoundPlayCount == 2 && intro.GetComponent<AudioSource>().isPlaying,
            "Restarted letter did not play its paper sound again.");
        Debug.Log("[Paper Audio] Restarted opening letter: paper sound played again.");
        yield return Wait(0.35f);
        Click(intro.transform, "LetterPanel/ReadButton");
        yield return Wait(0.2f);
        Assert(RunnerStarted(runner) && !Briefing().IsVisible, "Round restart repeated the briefing.");
        Assert(Briefing().PaperSoundPlayCount == 2, "Round restart replayed a hidden briefing sound.");
        Debug.Log("[Paper Flow] Stage 2 / restart PASS.");

        runner.Restart();
        start.ResetForRestart();
        intro.enabled = false;
        start.OnStartClicked();
        Assert(RunnerStarted(runner), "Disabled intro blocked continuation.");
        intro.enabled = true;

        EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/Phase3Sandbox.unity",
            new LoadSceneParameters(LoadSceneMode.Single));
        yield return Wait(0.5f);
        var sandbox = UnityEngine.Object.FindAnyObjectByType<SandboxController>();
        var item = UnityEngine.Object.FindAnyObjectByType<SandboxDragItem>();
        Assert(sandbox != null && Briefing().IsVisible, "Stage 3 briefing not shown after construction.");
        AssertBilingualBriefing(3);
        AssertMask(item.transform);
        Briefing().Continue();
        yield return Wait(0.2f);
        Assert(!Briefing().GetComponent<GraphicRaycaster>().enabled, "Briefing mask remained.");
        var layer = GameObject.Find("Placed_Layer").transform;
        item.transform.SetParent(layer, false);
        item.Rect.anchoredPosition = new Vector2(500, 500);
        sandbox.FinishEditing();
        sandbox.FinishEditing();
        yield return Wait(0.23f);
        var ending = UnityEngine.Object.FindAnyObjectByType<EndingLetterController>();
        Assert(sandbox.IsLocked && ending.State == PaperLetterController.LetterState.Envelope,
            "Ending must start after the sandbox is locked.");
        Assert(!sandbox.GetComponent<GraphicRaycaster>().enabled && ending.GetComponent<GraphicRaycaster>().enabled,
            "Ending cannot be clicked after sandbox raycaster was disabled.");
        Vector3 position = item.Rect.localPosition;
        item.OnBeginDrag(new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left });
        item.OnDrag(new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left,
            position = new Vector2(900, 900) });
        Assert(item.Rect.localPosition == position, "Locked item moved behind ending.");
        Click(ending.transform, "EndingEnvelope");
        ending.OpenEnvelope();
        Assert(ending.OpenSoundPlayCount == 1 && ending.GetComponent<AudioSource>().isPlaying,
            "Ending letter must play one opening sound despite repeated clicks.");
        Debug.Log("[Paper Audio] Ending letter: one sound for one opening; repeated click ignored.");
        yield return Wait(0.35f);
        Assert(ending.transform.Find("EndingLetterPanel/EndingLetterBody").GetComponent<Text>().text.Contains("填写这份游戏后问卷"),
            "Ending survey invitation missing.");
        Click(ending.transform, "EndingLetterPanel/EndingReadButton");
        ending.ReadLetter();
        yield return Wait(0.2f);
        Assert(ending.State == PaperLetterController.LetterState.Done &&
            !ending.GetComponent<GraphicRaycaster>().enabled && sandbox.IsLocked, "Ending dismissal/lock.");
        ending.Play(null);
        yield return Wait(0.2f);
        Assert(ending.State == PaperLetterController.LetterState.Done, "Ending replayed after Done.");
        Assert(Time.timeScale == 1, "Flow changed time scale.");
        Assert(runtimeErrors == 0, "Runtime Console errors occurred.");
        Debug.Log("[Paper Flow] Stage 3 / ending PASS.");
    }
}
#endif
