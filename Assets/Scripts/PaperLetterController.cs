using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Click-once letter sequence shared by the opening and ending letters.</summary>
[RequireComponent(typeof(RectTransform))]
public abstract class PaperLetterController : MonoBehaviour
{
    public enum LetterState { Hidden, Envelope, Letter, Done }
    public LetterState State { get; private set; }
    public bool IsAnimating { get; private set; }
    protected abstract string Prefix { get; }
    protected abstract string Body { get; }
    protected abstract string EnglishBody { get; }
    [SerializeField] private AudioClip envelopeOpenClip;
    [SerializeField, Range(0f, 1f)] private float envelopeOpenVolume = 0.34f;
    private AudioSource paperAudio;
#if UNITY_EDITOR
    public int OpenSoundPlayCount { get; private set; }
#endif
    private Canvas ownCanvas;
    private CanvasGroup group;
    private GraphicRaycaster raycaster;
    private RectTransform envelope;
    private RectTransform letter;
    private Text body;
    private Button read;
    private Action completed;
    private Coroutine animation;
    private bool shuttingDown;

    protected virtual void Awake()
    {
        Build();
        ResetForRestart();
    }

    private void Build()
    {
        if (ownCanvas != null) return;
        paperAudio = gameObject.AddComponent<AudioSource>();
        paperAudio.playOnAwake = false;
        paperAudio.loop = false;
        paperAudio.spatialBlend = 0f;
        ownCanvas = PaperFlowUI.PrepareCanvas(gameObject, 2100);
        raycaster = GetComponent<GraphicRaycaster>();
        group = gameObject.AddComponent<CanvasGroup>();
        var shade = PaperFlowUI.Image("LetterShade", transform, Vector2.zero, new Color(0, 0, 0, 0.38f));
        PaperFlowUI.Stretch(shade.rectTransform);
        var face = PaperFlowUI.Image(Prefix + "Envelope", transform, new Vector2(760, 390),
            new Color(0.94f, 0.86f, 0.70f), true);
        envelope = face.rectTransform;
        var open = face.gameObject.AddComponent<Button>();
        open.targetGraphic = face;
        open.navigation = new Navigation { mode = Navigation.Mode.None };
        open.onClick.AddListener(OpenEnvelope);
        for (int i = 0; i < 2; i++)
        {
            var seam = PaperFlowUI.Image("Fold", envelope, new Vector2(405, 3),
                new Color(0.62f, 0.48f, 0.34f, 0.6f));
            seam.raycastTarget = false;
            seam.rectTransform.anchoredPosition = new Vector2(i == 0 ? -177 : 177, 61);
            seam.rectTransform.localRotation = Quaternion.Euler(0, 0, i == 0 ? -25 : 25);
        }
        var seal = PaperFlowUI.Image("Seal", envelope, new Vector2(52, 52), new Color(0.65f, 0.38f, 0.37f));
        seal.raycastTarget = false;
        seal.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
        PaperFlowUI.Text("OpenHint", envelope, "点击打开\n<size=18>CLICK TO OPEN</size>", new Vector2(500, 120), 30)
            .rectTransform.anchoredPosition = new Vector2(0, -105);
        var paper = PaperFlowUI.Image(Prefix + "LetterPanel", transform, new Vector2(1120, 780),
            new Color(0.98f, 0.94f, 0.83f), true);
        letter = paper.rectTransform;
        var title = PaperFlowUI.Text(Prefix + "LetterTitle", letter,
            Prefix == "" ? "给旁观者的一封信\n<size=20>A LETTER TO THE BYSTANDER</size>" :
            "一封留给你的信\n<size=20>A LETTER FOR YOU</size>", new Vector2(960, 120), 34);
        title.rectTransform.anchoredPosition = new Vector2(0, 310);
        body = PaperFlowUI.Text(Prefix + "LetterBody", letter, BilingualBody(), new Vector2(960, 480), 30);
        body.alignment = TextAnchor.UpperLeft;
        body.lineSpacing = 1.08f;
        body.supportRichText = true;
        body.rectTransform.anchoredPosition = new Vector2(0, -15);
        read = PaperFlowUI.Button(Prefix + "ReadButton", letter,
            Prefix == "" ? "继续\n<size=18>CONTINUE</size>" : "合上信封\n<size=18>CLOSE</size>",
            new Vector2(280, 100));
        ((RectTransform)read.transform).anchoredPosition = new Vector2(0, -325);
        read.onClick.AddListener(ReadLetter);
        LayoutLetter(letter, body);
    }

    /// <summary>Allows a letter variant to add content inside the opened paper.</summary>
    protected virtual void LayoutLetter(RectTransform paper, Text letterBody) { }

    public void Play(Action onFinished)
    {
        if (!isActiveAndEnabled) { onFinished?.Invoke(); return; }
        if (State != LetterState.Hidden || IsAnimating) return;
        Build();
        completed = onFinished;
        body.text = BilingualBody();
        ownCanvas.enabled = raycaster.enabled = true;
        group.blocksRaycasts = true;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        animation = StartCoroutine(Enter());
    }

    private string BilingualBody()
    {
        string[] chinese = Body.Replace("\r", "").Split(new[] { "\n\n" }, StringSplitOptions.None);
        string[] english = EnglishBody.Replace("\r", "").Split(new[] { "\n\n" }, StringSplitOptions.None);
        var result = new System.Text.StringBuilder();
        for (int i = 0; i < Mathf.Max(chinese.Length, english.Length); i++)
        {
            if (i > 0) result.Append("\n\n");
            if (i < chinese.Length) result.Append("<size=30>").Append(chinese[i]).Append("</size>");
            if (i < english.Length && !string.IsNullOrWhiteSpace(english[i]))
            {
                result.Append("\n<size=23><color=#75685C>").Append(english[i]).Append("</color></size>");
            }
        }
        return result.ToString();
    }

    private IEnumerator Enter()
    {
        IsAnimating = true;
        envelope.gameObject.SetActive(true);
        letter.gameObject.SetActive(false);
        yield return Tween(0.18f, t => {
            group.alpha = t;
            envelope.anchoredPosition = new Vector2(0, Mathf.Lerp(-24, 0, t));
        });
        State = LetterState.Envelope;
        IsAnimating = false;
        animation = null;
    }

    public void OpenEnvelope()
    {
        if (State != LetterState.Envelope || IsAnimating) return;
        IsAnimating = true;
        if (envelopeOpenClip != null && envelopeOpenVolume > 0f)
        {
            paperAudio.PlayOneShot(envelopeOpenClip, envelopeOpenVolume);
#if UNITY_EDITOR
            OpenSoundPlayCount++;
#endif
        }
        animation = StartCoroutine(Unfold());
    }

    private IEnumerator Unfold()
    {
        yield return Tween(0.15f, t => envelope.localScale = new Vector3(1, Mathf.Lerp(1, 0.06f, t), 1));
        envelope.gameObject.SetActive(false);
        letter.gameObject.SetActive(true);
        read.interactable = false;
        yield return Tween(0.15f, t => letter.localScale = new Vector3(Mathf.Lerp(0.9f, 1, t),
            Mathf.Lerp(0.06f, 1, t), 1));
        read.interactable = true;
        State = LetterState.Letter;
        IsAnimating = false;
        animation = null;
    }

    public void ReadLetter()
    {
        if (State != LetterState.Letter || IsAnimating) return;
        IsAnimating = true;
        read.interactable = false;
        animation = StartCoroutine(Exit());
    }

    private IEnumerator Exit()
    {
        yield return Tween(0.12f, t => {
            group.alpha = 1 - t;
            letter.localScale = new Vector3(1, Mathf.Lerp(1, 0.06f, t), 1);
        });
        State = LetterState.Done;
        IsAnimating = false;
        animation = null;
        Hide();
        Action callback = completed;
        completed = null;
        callback?.Invoke();
    }

    public void ResetForRestart()
    {
        if (animation != null) StopCoroutine(animation);
        animation = null;
        completed = null;
        State = LetterState.Hidden;
        IsAnimating = false;
        if (paperAudio != null) paperAudio.Stop();
        if (ownCanvas == null) return;
        envelope.localScale = letter.localScale = Vector3.one;
        envelope.gameObject.SetActive(false);
        letter.gameObject.SetActive(false);
        Hide();
    }

    private void Hide()
    {
        group.alpha = 0;
        group.blocksRaycasts = false;
        ownCanvas.enabled = raycaster.enabled = false;
    }

    protected virtual void OnDisable()
    {
        Action callback = completed;
        ResetForRestart();
        if (!shuttingDown && Application.isPlaying) callback?.Invoke();
    }

    protected virtual void OnApplicationQuit() => shuttingDown = true;

    private static IEnumerator Tween(float duration, Action<float> apply)
    {
        float elapsed = 0;
        apply(0);
        while (elapsed < duration)
        {
            yield return null;
            elapsed += Time.unscaledDeltaTime;
            apply(Mathf.SmoothStep(0, 1, Mathf.Clamp01(elapsed / duration)));
        }
        apply(1);
    }
}
