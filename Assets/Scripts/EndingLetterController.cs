using UnityEngine;
using UnityEngine.UI;

/// <summary>Editable ending letter played only after the collage has been locked.</summary>
public class EndingLetterController : PaperLetterController
{
    [SerializeField, TextArea(6, 16)] private string endingText = "谢谢你陪我们走完《键盘的回声》。\n\n如果方便，想请你填写这份游戏后问卷，和我们聊聊刚才的体验。谢谢你愿意花时间，让我们听见你的声音。";
    protected override string Prefix => "Ending";
    protected override string Body => endingText;
    [SerializeField, TextArea(6, 16)] private string endingEnglishText = "Thank you for playing Echoes of the Keyboard with us.\n\nIf you have a moment, we’d love to hear what playing felt like for you. Please share your thoughts in the post-game survey. Thank you for your time.";
    protected override string EnglishBody => endingEnglishText;

    protected override void LayoutLetter(RectTransform paper, Text letterBody)
    {
        RectTransform survey = SurveyPaperCard.Create(paper, false);
        if (survey == null) return;

        letterBody.rectTransform.sizeDelta = new Vector2(540, 450);
        letterBody.rectTransform.anchoredPosition = new Vector2(-208, -6);
        survey.anchoredPosition = new Vector2(304, -6);
    }

    public static void Prepare(Transform sandboxCanvas)
    {
        if (sandboxCanvas.Find("EndingLetterRoot") != null) return;
        GameObject prefab = Resources.Load<GameObject>("FlowUI/EndingLetter");
        if (prefab == null || !prefab.activeSelf) return;
        var root = Instantiate(prefab, sandboxCanvas, false);
        root.name = "EndingLetterRoot";
    }

    public static void PlayFor(Transform sandboxCanvas)
    {
        Prepare(sandboxCanvas);
        var root = sandboxCanvas.Find("EndingLetterRoot");
        var letter = root != null ? root.GetComponent<EndingLetterController>() : null;
        if (letter != null) letter.Play(null);
    }
}
