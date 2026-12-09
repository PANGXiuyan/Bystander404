using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

internal sealed class Phase1CaseCards : MonoBehaviour
{
    private static readonly Color Rim = new Color32(59, 42, 71, 255);
    private static readonly Color Paper = new Color32(249, 232, 201, 255);
    private static readonly Color Ink = new Color32(58, 42, 34, 255);
    private static readonly Color Kraft = new Color32(153, 108, 76, 255);
    private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

    private static readonly int[] PostIds = { 1, 2, 4, 6, 8 };
    private static readonly string[] Chinese =
    {
        "用户A：这条消息是真的吗？",
        "用户B 转发了这条内容",
        "有人贴出了别人的隐私截图",
        "转发 1.2k · 评论 800",
        "你会怎么做？"
    };
    private static readonly string[] English =
    {
        "User A: Is this message true?",
        "User B reposted this",
        "Someone shared a private screenshot",
        "1.2k reposts · 800 comments",
        "What would you do?"
    };

    private readonly Dictionary<int, GameObject> expanded = new Dictionary<int, GameObject>();
    private Phase1ChoiceUI choiceUI;
    private GameObject visible;
    private int previousGate;
    private Font font;
    private Texture2D paperFace;

    internal void Build(GameObject[] roots)
    {
        font = Resources.Load<Font>("Phase1Paper/SourceHanSansCN-Regular");
        if (font == null) return;
        paperFace = Resources.Load<Texture2D>("Phase1Paper/CasePaperFace");
        choiceUI = FindAnyObjectByType<Phase1ChoiceUI>();
        var originalPosts = new Dictionary<int, GameObject>();
        foreach (GameObject root in roots)
        {
            if (root.name.StartsWith("Panel_", System.StringComparison.Ordinal)
                && int.TryParse(root.name.Substring(6), out int postId))
                originalPosts.Add(postId, root);
        }

        Canvas overlay = NewCanvas("Expanded case cards", transform);
        overlay.renderMode = RenderMode.ScreenSpaceOverlay;
        overlay.sortingOrder = 12;
        var scaler = overlay.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        foreach (GameObject root in roots)
        {
            if (!root.TryGetComponent(out ChoiceGate gate)) continue;
            int index = gate.gateIndex - 1;
            if (index < 0 || index >= PostIds.Length ||
                !originalPosts.TryGetValue(PostIds[index], out GameObject post)) continue;

            Texture artwork = FindArtwork(post);
            if (artwork == null) continue;
            bool right = index % 2 == 0;
            Canvas world = NewCanvas("Gate-side case sign", gate.transform);
            world.renderMode = RenderMode.WorldSpace;
            RectTransform worldRect = (RectTransform)world.transform;
            worldRect.sizeDelta = new Vector2(390f, 490f);
            worldRect.localPosition = new Vector3(right ? 4.77f : -4.77f, 0.98f, -4.45f);
            worldRect.localScale = Vector3.one * 0.00345f;
            CreateCard(worldRect, index, artwork);

            RectTransform area = Layer(overlay.transform, "Reading area", right
                ? new Rect(0.745f, 0.57f, 0.205f, 0.38f)
                : new Rect(0.05f, 0.57f, 0.205f, 0.38f));
            CreateCard(area, index, artwork);
            area.gameObject.SetActive(false);
            expanded.Add(gate.gateIndex, area.gameObject);
        }

        if (expanded.Count == PostIds.Length)
        {
            foreach (GameObject post in originalPosts.Values)
                foreach (Renderer renderer in post.GetComponentsInChildren<Renderer>(true))
                    renderer.enabled = false;
        }
    }

    private static Texture FindArtwork(GameObject post)
    {
        foreach (MeshRenderer renderer in post.GetComponentsInChildren<MeshRenderer>(true))
        {
            Material material = renderer.sharedMaterial;
            if (material != null && material.HasProperty(BaseMap))
            {
                Texture texture = material.GetTexture(BaseMap);
                if (texture != null && texture.name == post.name)
                    return texture;
            }
        }
        return null;
    }

    private void LateUpdate()
    {
        int gate = choiceUI != null ? choiceUI.VisibleGate : 0;
        if (gate == previousGate) return;
        if (visible != null) visible.SetActive(false);
        expanded.TryGetValue(gate, out visible);
        if (visible != null) visible.SetActive(true);
        previousGate = gate;
    }

    private void OnDisable()
    {
        if (visible != null) visible.SetActive(false);
        previousGate = 0;
    }

    private void CreateCard(RectTransform parent, int index, Texture artwork)
    {
        Fill(parent, "Paperboard shadow", new Rect(0.012f, -0.012f, 1f, 1f), new Color32(25, 18, 35, 155));
        Fill(parent, "Kraft paperboard edge", new Rect(0, 0, 1, 1), Kraft);
        Fill(parent, "Deep purple frame", new Rect(0.015f, 0.014f, 0.97f, 0.972f), Rim);
        Rect paperArea = new Rect(0.047f, 0.04f, 0.906f, 0.92f);
        if (paperFace == null)
        {
            Fill(parent, "Ivory paper", paperArea, Paper);
        }
        else
        {
            RawImage face = Layer(parent, "Ivory paper and folded corner", paperArea)
                .gameObject.AddComponent<RawImage>();
            face.texture = paperFace;
            face.raycastTarget = false;
        }
        Fill(parent, "Illustration frame", new Rect(0.074f, 0.35f, 0.852f, 0.43f), Rim);
        RawImage illustration = Layer(parent, "Case illustration", new Rect(0.084f, 0.36f, 0.832f, 0.41f))
            .gameObject.AddComponent<RawImage>();
        illustration.texture = artwork;
        illustration.uvRect = new Rect(0.052f, 0.386f, 0.896f, 0.483f);
        illustration.raycastTarget = false;
        Label(parent, "Case heading", new Rect(0.075f, 0.8f, 0.85f, 0.13f), $"CASE {index + 1:00}", 28, FontStyle.Bold);
        Label(parent, "Original bilingual caption", new Rect(0.081f, 0.08f, 0.838f, 0.23f),
            Chinese[index] + "\n" + English[index], 22, FontStyle.Normal);
    }

    private void Label(Transform parent, string name, Rect area, string content, int size, FontStyle style)
    {
        Text text = Layer(parent, name, area).gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.fontStyle = style;
        text.color = Ink;
        text.alignment = TextAnchor.MiddleLeft;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 13;
        text.resizeTextMaxSize = size;
        text.text = content;
        text.raycastTarget = false;
    }

    private static Canvas NewCanvas(string name, Transform parent)
    {
        var canvas = new GameObject(name, typeof(RectTransform), typeof(Canvas)).GetComponent<Canvas>();
        canvas.transform.SetParent(parent, false);
        return canvas;
    }

    private static void Fill(Transform parent, string name, Rect area, Color color)
    {
        Image image = Layer(parent, name, area).gameObject.AddComponent<Image>();
        image.raycastTarget = false;
        image.color = color;
    }

    private static RectTransform Layer(Transform parent, string name, Rect area)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = area.min;
        rect.anchorMax = area.max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }
}
