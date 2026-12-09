using UnityEngine;
using UnityEngine.EventSystems;

namespace Bystander404.Sandbox
{
    /// <summary>Moves one placeholder with the mouse in reference-resolution canvas units.</summary>
    public class SandboxDragItem : MonoBehaviour, IPointerDownHandler, IPointerUpHandler,
        IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        [SerializeField] private RectTransform placedLayer;
        private RectTransform rect;
        private Vector2 pointerOffset;
        private SandboxController controller;
        private SandboxItemState beforeDrag;
        private bool dragging;
        public string Label { get; private set; }
        public bool IsPlaced => transform.parent == placedLayer;
        public RectTransform Rect => rect;

        private void Awake()
        {
            rect = (RectTransform)transform;
        }

        public void Configure(RectTransform layer, SandboxController sandbox)
        {
            placedLayer = layer;
            controller = sandbox;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (controller.IsLocked || eventData.button != PointerEventData.InputButton.Left) return;
            rect.localScale = Vector3.one * 1.05f;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                rect.localScale = Vector3.one;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (controller.IsLocked || eventData.button != PointerEventData.InputButton.Left) return;
            controller.ClosePopup();
            beforeDrag = CaptureState();
            dragging = true;
            rect.SetParent(placedLayer, true);
            rect.SetAsLastSibling();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                placedLayer, eventData.pressPosition, null, out Vector2 pointer);
            pointerOffset = (Vector2)rect.localPosition - pointer;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!dragging || controller.IsLocked || eventData.button != PointerEventData.InputButton.Left) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                placedLayer, eventData.position, null, out Vector2 pointer);
            rect.localPosition = pointer + pointerOffset;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!dragging || eventData.button != PointerEventData.InputButton.Left) return;
            dragging = false;
            rect.localScale = Vector3.one;
            if (controller.IsLocked || !controller.IsPlacementPoint(eventData.position) ||
                !controller.IsPlacementPoint(RectTransformUtility.WorldToScreenPoint(null, rect.position)))
            {
                RestoreState(beforeDrag);
                return;
            }

            Vector2 position = rect.localPosition;
            Vector2 nearest = new Vector2(Mathf.Round(position.x / 64f) * 64f,
                Mathf.Round(position.y / 64f) * 64f);
            // Distance is measured in 1920x1080 reference pixels, not display pixels.
            if (Vector2.Distance(position, nearest) < 8f &&
                controller.IsPlacementPoint(RectTransformUtility.WorldToScreenPoint(null, placedLayer.TransformPoint(nearest))))
                rect.localPosition = nearest;

            bool moved = beforeDrag.Parent != rect.parent ||
                Vector2.Distance(beforeDrag.Position, rect.anchoredPosition) > 0.01f;
            if (moved || beforeDrag.Sibling != rect.GetSiblingIndex())
                controller.Record(this, beforeDrag);
            if (moved)
                controller.PlayPlacement();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (focused || !dragging) return;
            dragging = false;
            RestoreState(beforeDrag);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!controller.IsLocked && IsPlaced &&
                eventData.button == PointerEventData.InputButton.Left && eventData.clickCount == 2)
                controller.OpenPopup(this);
        }

        public SandboxItemState CaptureState()
        {
            return new SandboxItemState { Parent = rect.parent, Position = rect.anchoredPosition,
                Sibling = rect.GetSiblingIndex(), Label = Label };
        }

        public void RestoreState(SandboxItemState state)
        {
            rect.SetParent(state.Parent, false);
            rect.anchoredPosition = state.Position;
            rect.SetSiblingIndex(state.Sibling);
            rect.localScale = Vector3.one;
            SetLabel(state.Label);
        }

        public void SetLabel(string value)
        {
            Label = value;
            controller.RenderLabel(this, value);
        }
    }

    /// <summary>Previous item state for one reversible mouse action.</summary>
    public struct SandboxItemState
    {
        public Transform Parent;
        public Vector2 Position;
        public int Sibling;
        public string Label;
    }
}
