using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One optional legacy-UI briefing prefab reused by all three stages, once per play session.</summary>
public class StageBriefing : MonoBehaviour
{
    [SerializeField] private bool showBriefings = true;
    [SerializeField] private AudioClip paperOpenClip;
    [SerializeField, Range(0f, 1f)] private float paperOpenVolume = 0.30f;
    private AudioSource paperAudio;
#if UNITY_EDITOR
    public int PaperSoundPlayCount { get; private set; }
#endif
    [SerializeField] private string[] titles = { "阶段一 · 旁观者的选择", "阶段二 · 跑酷", "阶段三 · 数字沙盘" };
    [SerializeField, TextArea(3, 6)] private string[] instructions = {
        "沿跑道自动前进。\n遇到选择门，按 A 或 D 选择。\n选择完成后将继续前进。",
        "使用 WASD 移动，空格跳跃。\n沿平台前进，避开障碍。\n到达检查点后可从那里重新出发。",
        "用鼠标把左侧物件拖到画板。\n双击物件，选择或更换标签。\nUndo 撤销；Done 完成并锁定拼贴。"
    };
    [SerializeField] private string[] englishTitles = {
        "STAGE 1 · THE BYSTANDER'S CHOICES", "STAGE 2 · PARKOUR", "STAGE 3 · DIGITAL SANDBOX"
    };
    [SerializeField, TextArea(3, 6)] private string[] englishInstructions = {
        "You move forward automatically along the track.\nAt each choice gate, press A or D to choose.\nYou will continue moving after making your choice.",
        "Use WASD to move and Space to jump.\nFollow the platforms and avoid obstacles.\nReach a checkpoint to restart from there after a fall.",
        "Use the mouse to drag items from the left tray onto the board.\nDouble-click an item to choose or replace its label.\nUndo reverses your last action; Done finishes and locks the collage."
    };
    private static readonly HashSet<int> shown = new HashSet<int>();
    private static StageBriefing instance;
    private Canvas canvas;
    private CanvasGroup group;
    private GraphicRaycaster raycaster;
    private RectTransform card;
    private Text title;
    private Text body;
    private Button start;
    private Action completed;
    private Coroutine animation;
    private bool ready;
    private bool previousCursor;
    private CursorLockMode previousLock;
    public bool IsVisible => completed != null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession() { shown.Clear(); instance = null; }

    public static void Show(int stage, Action onFinished)
    {
        if (stage < 1 || stage > 3 || shown.Contains(stage)) { onFinished?.Invoke(); return; }
        if (instance == null)
        {
            GameObject prefab = Resources.Load<GameObject>("FlowUI/StageBriefingPanel");
            if (prefab == null || !prefab.activeSelf) { onFinished?.Invoke(); return; }
            instance = Instantiate(prefab).GetComponent<StageBriefing>();
            if (instance == null) { onFinished?.Invoke(); return; }
            instance.name = "StageBriefingPanel";
        }
        if (!instance.isActiveAndEnabled || !instance.showBriefings) { onFinished?.Invoke(); return; }
        // The stage transitions are sequential; never overwrite a pending continuation.
        if (instance.completed != null) return;
        shown.Add(stage);
        instance.Begin(stage, onFinished);
    }

    private void Awake()
    {
        paperAudio = gameObject.AddComponent<AudioSource>();
        paperAudio.playOnAwake = false;
        paperAudio.loop = false;
        paperAudio.spatialBlend = 0f;
        canvas = PaperFlowUI.PrepareCanvas(gameObject, 2200);
        raycaster = GetComponent<GraphicRaycaster>();
        group = gameObject.AddComponent<CanvasGroup>();
        var mask = PaperFlowUI.Image("BriefingMask", transform, Vector2.zero, new Color(0, 0, 0, 0.42f));
        PaperFlowUI.Stretch(mask.rectTransform);
        card = PaperFlowUI.Image("PaperCard", transform, new Vector2(1120, 780),
            new Color(0.98f, 0.94f, 0.83f), true).rectTransform;
        title = PaperFlowUI.Text("Title", card, "", new Vector2(960, 120), 36);
        title.supportRichText = true;
        title.rectTransform.anchoredPosition = new Vector2(0, 310);
        body = PaperFlowUI.Text("Instructions", card, "", new Vector2(960, 440), 28);
        body.alignment = TextAnchor.MiddleLeft;
        body.lineSpacing = 1.08f;
        body.supportRichText = true;
        body.rectTransform.anchoredPosition = new Vector2(0, -5);
        start = PaperFlowUI.Button("BeginButton", card, "开始\n<size=18>BEGIN</size>", new Vector2(240, 100));
        ((RectTransform)start.transform).anchoredPosition = new Vector2(360, -315);
        start.onClick.AddListener(Continue);
        Hide();
    }

    private void Begin(int stage, Action callback)
    {
        previousCursor = Cursor.visible;
        previousLock = Cursor.lockState;
        Cursor.visible = true; Cursor.lockState = CursorLockMode.None;
        completed = callback ?? (() => { });
        title.text = titles[stage - 1] + "\n<size=22><color=#75685C>" + englishTitles[stage - 1] + "</color></size>";
        body.text = BilingualInstructions(stage - 1);
        canvas.enabled = raycaster.enabled = true;
        group.blocksRaycasts = true;
        ready = false;
        start.interactable = false;
        if (paperOpenClip != null && paperOpenVolume > 0f)
        {
            paperAudio.PlayOneShot(paperOpenClip, paperOpenVolume);
#if UNITY_EDITOR
            PaperSoundPlayCount++;
#endif
        }
        animation = StartCoroutine(Fade(true));
    }

    private string BilingualInstructions(int index)
    {
        string[] chinese = instructions[index].Replace("\r", "").Split('\n');
        string[] english = englishInstructions[index].Replace("\r", "").Split('\n');
        var copy = new System.Text.StringBuilder();
        for (int i = 0; i < Mathf.Max(chinese.Length, english.Length); i++)
        {
            if (i > 0) copy.Append("\n\n");
            if (i < chinese.Length) copy.Append("<size=28>").Append(chinese[i]).Append("</size>");
            if (i < english.Length)
                copy.Append("\n<size=22><color=#75685C>").Append(english[i]).Append("</color></size>");
        }
        return copy.ToString();
    }

    public void Continue()
    {
        if (!ready || completed == null) return;
        ready = false;
        start.interactable = false;
        animation = StartCoroutine(Fade(false));
    }

    private IEnumerator Fade(bool entering)
    {
        float elapsed = 0, duration = entering ? 0.18f : 0.12f;
        while (elapsed < duration)
        {
            float t = Mathf.SmoothStep(0, 1, Mathf.Clamp01(elapsed / duration));
            group.alpha = entering ? t : 1 - t;
            card.anchoredPosition = new Vector2(0, entering ? Mathf.Lerp(-18, 0, t) : 0);
            yield return null;
            elapsed += Time.unscaledDeltaTime;
        }
        animation = null;
        if (entering) { group.alpha = 1; ready = true; start.interactable = true; }
        else Complete();
    }

    private void Complete()
    {
        Hide();
        Cursor.visible = previousCursor;
        Cursor.lockState = previousLock;
        Action callback = completed;
        completed = null;
        callback?.Invoke();
    }

    private void Hide()
    {
        ready = false;
        group.alpha = 0;
        group.blocksRaycasts = false;
        canvas.enabled = raycaster.enabled = false;
    }

    private void OnDisable()
    {
        if (paperAudio != null) paperAudio.Stop();
        if (animation != null) StopCoroutine(animation);
        animation = null;
        if (group != null && completed != null) Complete();
    }
}
