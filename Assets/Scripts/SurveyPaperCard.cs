using UnityEngine;
using UnityEngine.UI;

/// <summary>Builds a read-only survey card using a locally bundled QR texture.</summary>
internal static class SurveyPaperCard
{
    internal static RectTransform Create(Transform parent, bool beforePlay)
    {
        string resource = beforePlay ? "PreSurvey" : "PostSurvey";
        Texture2D texture = Resources.Load<Texture2D>("FlowUI/Surveys/" + resource);
        if (texture == null)
        {
            Debug.LogError("Survey QR texture missing: " + resource);
            return null;
        }

        var card = PaperFlowUI.Image(resource + "Card", parent, new Vector2(360, 480),
            new Color(0.98f, 0.94f, 0.84f), true);
        card.raycastTarget = false;
        string heading = beforePlay ? "游戏前问卷" : "游戏后问卷";
        string englishHeading = beforePlay ? "PRE-GAME SURVEY" : "POST-GAME SURVEY";
        AddLine(card.transform, "Heading", heading, 205, 48, 25);
        AddLine(card.transform, "EnglishHeading", englishHeading, 165, 32, 17);

        var code = PaperFlowUI.Rect("SurveyQR", card.transform, new Vector2(252, 252))
            .gameObject.AddComponent<RawImage>();
        code.texture = texture;
        code.color = Color.white;
        code.raycastTarget = false;
        code.rectTransform.anchoredPosition = new Vector2(0, 16);

        AddLine(card.transform, "Instructions", beforePlay
            ? "请先扫码填答，提交后点击「开始」。" : "请扫描上方二维码填写问卷。", -144, 48, 19);
        AddLine(card.transform, "EnglishInstructions", beforePlay
            ? "Scan and submit before pressing Start." : "Scan the code above to open the survey.", -196, 50, 16);
        return card.rectTransform;
    }

    private static void AddLine(Transform parent, string name, string copy, float y, int height, int size)
    {
        Text label = PaperFlowUI.Text(name, parent, copy, new Vector2(332, height), size);
        label.rectTransform.anchoredPosition = new Vector2(0, y);
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = 13;
        label.resizeTextMaxSize = size;
    }
}
