using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Bystander404.Sandbox
{
    /// <summary>Owns the label popup, in-memory undo history and editing state.</summary>
    public class SandboxController : MonoBehaviour
    {
        public static readonly string[] Labels = { "I saw it", "Not about me", "Did nothing",
            "Over the line", "Stayed quiet", "Me too", "Just online", "Someone should",
            "I reposted", "Hard to say" };

        private struct Change
        {
            public SandboxDragItem Item;
            public SandboxItemState Before;
        }

        private readonly Stack<Change> history = new Stack<Change>();
        private readonly List<Button> labelButtons = new List<Button>();
        private TMP_FontAsset font;
        private RectTransform board;
        private RectTransform popup;
        private CanvasGroup popupGroup;
        private SandboxDragItem selected;
        private Button undo;
        private Button done;
        private Sprite actionPaper;
        private SandboxPlacementAudio placementAudio;
        private RectTransform tray;
        private Coroutine entrance;
        public bool IsLocked { get; private set; }
        public int UndoCount => history.Count;

        public void Initialize(RectTransform backing, RectTransform itemTray, TMP_FontAsset labelFont)
        {
            board = backing;
            tray = itemTray;
            font = labelFont;
            placementAudio = FindAnyObjectByType<SandboxPlacementAudio>();
            Texture2D paper = Resources.Load<Texture2D>("Phase1Paper/CasePaperFace");
            if (paper != null)
                actionPaper = Sprite.Create(paper, new Rect(0, 0, paper.width, paper.height),
                    new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            popup = SandboxSceneBuilder.Panel("Label_Popup", board, new Color(0.94f, 0.89f, 0.79f));
            popup.anchorMin = popup.anchorMax = Vector2.zero;
            popup.pivot = new Vector2(0.5f, 0);
            popup.sizeDelta = new Vector2(872, 112);
            popupGroup = popup.gameObject.AddComponent<CanvasGroup>();
            for (int i = 0; i < Labels.Length; i++)
            {
                int index = i;
                Button button = MakeButton("Label_" + i, popup, Labels[i], new Vector2(168, 52));
                RectTransform rect = (RectTransform)button.transform;
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
                rect.anchoredPosition = new Vector2(i % 5 * 176, -(i / 5) * 60);
                button.onClick.AddListener(() => ChooseLabel(index));
                labelButtons.Add(button);
            }
            popup.gameObject.SetActive(false);
            undo = MakeButton("Btn_Undo", board, "撤销 · Undo", new Vector2(172, 69));
            DressAction(undo);
            var undoRect = (RectTransform)undo.transform;
            undoRect.anchorMin = undoRect.anchorMax = undoRect.pivot = Vector2.one;
            undoRect.anchoredPosition = new Vector2(-48, -48);
            undo.onClick.AddListener(UndoLast);
            undo.interactable = false;
            done = MakeButton("Btn_Done", board, "完成 · Done", new Vector2(242, 82));
            DressAction(done);
            var doneRect = (RectTransform)done.transform;
            doneRect.anchorMin = doneRect.anchorMax = doneRect.pivot = new Vector2(1, 0);
            doneRect.anchoredPosition = new Vector2(-48, 48);
            done.onClick.AddListener(FinishEditing);
        }

        /// <summary>Freezes this collage in place without saving, leaving or showing another page.</summary>
        public void FinishEditing()
        {
            if (IsLocked) return;
            IsLocked = true;
            ClosePopup();
            history.Clear();
            tray.gameObject.SetActive(false);
            undo.gameObject.SetActive(false);
            done.gameObject.SetActive(false);
            foreach (var item in GetComponentsInChildren<SandboxDragItem>(true))
                item.Rect.localScale = Vector3.one;
            GetComponent<GraphicRaycaster>().enabled = false;
            EndingLetterController.PlayFor(transform);
        }

        internal bool IsPlacementPoint(Vector2 screenPoint)
        {
            return RectTransformUtility.RectangleContainsScreenPoint(board, screenPoint)
                && !RectTransformUtility.RectangleContainsScreenPoint(tray, screenPoint);
        }

        internal void PlayPlacement()
        {
            if (placementAudio != null) placementAudio.PlayPlacement();
        }

        public void Record(SandboxDragItem item, SandboxItemState before)
        {
            if (IsLocked) return;
            history.Push(new Change { Item = item, Before = before });
            undo.interactable = true;
        }

        public void UndoLast()
        {
            if (IsLocked || history.Count == 0) return;
            ClosePopup();
            Change change = history.Pop();
            change.Item.RestoreState(change.Before);
            undo.interactable = history.Count > 0;
        }

        public void OpenPopup(SandboxDragItem item)
        {
            if (IsLocked || !item.IsPlaced) return;
            ClosePopup();
            selected = item;
            // Convert item centre into board coordinates measured from the bottom left.
            Vector2 centre = (Vector2)board.InverseTransformPoint(item.Rect.position) - board.rect.min;
            float x = Mathf.Clamp(centre.x, 436, Mathf.Max(436, board.rect.width - 436));
            float y = Mathf.Clamp(centre.y + item.Rect.rect.height / 2 + 16,
                0, Mathf.Max(0, board.rect.height - 112));
            popup.anchoredPosition = new Vector2(x, y);
            for (int i = 0; i < labelButtons.Count; i++)
                labelButtons[i].GetComponent<Image>().color = item.Label == Labels[i]
                    ? new Color(0.80f, 0.66f, 0.69f) : new Color(0.98f, 0.95f, 0.87f);
            popup.SetAsLastSibling();
            popup.gameObject.SetActive(true);
            entrance = StartCoroutine(FadeIn());
        }

        private IEnumerator FadeIn()
        {
            popupGroup.alpha = 0;
            popupGroup.blocksRaycasts = false;
            float elapsed = 0;
            while (elapsed < 0.18f)
            {
                elapsed += Time.unscaledDeltaTime;
                popupGroup.alpha = Mathf.Clamp01(elapsed / 0.18f);
                yield return null;
            }
            popupGroup.alpha = 1;
            popupGroup.blocksRaycasts = true;
            entrance = null;
        }

        public void ClosePopup()
        {
            if (entrance != null) StopCoroutine(entrance);
            entrance = null;
            selected = null;
            if (popup != null) popup.gameObject.SetActive(false);
        }

        public void ChooseLabel(int index)
        {
            if (IsLocked || selected == null || index < 0 || index >= Labels.Length) return;
            SandboxDragItem item = selected;
            Record(item, item.CaptureState());
            // Clicking the highlighted current label removes it; other cards replace it.
            item.SetLabel(item.Label == Labels[index] ? null : Labels[index]);
            ClosePopup();
        }

        public void RenderLabel(SandboxDragItem item, string value)
        {
            Transform previous = item.transform.Find("Attached_Label");
            if (previous != null)
            {
                previous.gameObject.SetActive(false);
                previous.SetParent(null, false);
                Destroy(previous.gameObject);
            }
            if (string.IsNullOrEmpty(value)) return;
            var label = SandboxSceneBuilder.Panel("Attached_Label", item.transform,
                new Color(0.98f, 0.95f, 0.87f));
            label.anchorMin = label.anchorMax = new Vector2(1, 0);
            label.pivot = new Vector2(0, 1);
            label.anchoredPosition = new Vector2(12, -12);
            label.sizeDelta = new Vector2(168, 52);
            label.GetComponent<Image>().raycastTarget = false;
            MakeText(label, value);
        }

        private void DressAction(Button button)
        {
            if (actionPaper == null) return;
            Image face = button.GetComponent<Image>();
            face.sprite = actionPaper;
            face.color = Color.white;
            var shadow = button.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color32(62, 36, 44, 125);
            shadow.effectDistance = new Vector2(2, -4);
        }

        private void OnDestroy()
        {
            if (actionPaper != null) Destroy(actionPaper);
        }

        private Button MakeButton(string name, Transform parent, string text, Vector2 size)
        {
            var rect = SandboxSceneBuilder.Panel(name, parent, new Color(0.98f, 0.95f, 0.87f));
            rect.sizeDelta = size;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = rect.GetComponent<Image>();
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            if (name == "Btn_Undo" || name == "Btn_Done")
            {
                var caption = PaperFlowUI.Text("Text", rect, text, size, 22);
                PaperFlowUI.Stretch(caption.rectTransform);
            }
            else
            {
                MakeText(rect, text);
            }
            return button;
        }

        private void MakeText(RectTransform parent, string value)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            SandboxSceneBuilder.Stretch(rect);
            rect.offsetMin = new Vector2(6, 4);
            rect.offsetMax = new Vector2(-6, -4);
            var text = go.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.text = value;
            text.fontSize = 22;
            text.enableAutoSizing = true;
            text.fontSizeMin = 18;
            text.fontSizeMax = 22;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.color = new Color(0.18f, 0.16f, 0.14f);
            text.raycastTarget = false;
        }
    }
}
