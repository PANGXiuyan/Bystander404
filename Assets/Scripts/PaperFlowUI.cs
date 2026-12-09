using UnityEngine;
using UnityEngine.UI;

/// <summary>Small legacy-UI construction helpers shared by letters and stage briefings.</summary>
public static class PaperFlowUI
{
    private static Font font;
    public static RectTransform Rect(string name, Transform parent, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.sizeDelta = size;
        return rect;
    }

    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    public static Canvas PrepareCanvas(GameObject root, int order)
    {
        Stretch((RectTransform)root.transform);
        var canvas = root.GetComponent<Canvas>();
        if (canvas == null) canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = order;
        if (root.transform.parent == null)
        {
            var scaler = root.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
        }
        if (root.GetComponent<GraphicRaycaster>() == null) root.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    public static Image Image(string name, Transform parent, Vector2 size, Color color, bool paper = false)
    {
        var rect = Rect(name, parent, size);
        var image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        if (paper)
        {
            var texture = Resources.Load<Texture2D>("Phase1Paper/CasePaperFace");
            if (texture != null)
            {
                var art = Rect("PaperTexture", rect, size).gameObject.AddComponent<RawImage>();
                Stretch(art.rectTransform);
                art.texture = texture;
                art.color = new Color(1, 1, 1, 0.22f);
                art.raycastTarget = false;
            }
            var shadow = rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.12f, 0.08f, 0.06f, 0.3f);
            shadow.effectDistance = new Vector2(0, -8);
        }
        return image;
    }

    public static Text Text(string name, Transform parent, string content, Vector2 size, int fontSize)
    {
        if (font == null) font = Resources.Load<Font>("Phase1Paper/SourceHanSansCN-Regular");
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var text = Rect(name, parent, size).gameObject.AddComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = fontSize;
        text.color = new Color(0.22f, 0.17f, 0.14f);
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        return text;
    }

    public static Button Button(string name, Transform parent, string caption, Vector2 size)
    {
        var face = Image(name, parent, size, new Color(0.82f, 0.67f, 0.52f));
        var button = face.gameObject.AddComponent<Button>();
        button.targetGraphic = face;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        var text = Text("Caption", face.transform, caption, size - new Vector2(20, 10), 28);
        Stretch(text.rectTransform);
        return button;
    }
}
