using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace Bystander404.Sandbox
{
    /// <summary>Builds the standalone sandbox UI when this scene enters Play Mode.</summary>
    public static class SandboxSceneBuilder
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterSceneLoads()
        {
            // Reset the subscription when entering Play with domain reload disabled.
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "Phase3Sandbox") CreateScene();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void CreateScene()
        {
            if (SceneManager.GetActiveScene().name != "Phase3Sandbox") return;
            Cursor.visible = true; Cursor.lockState = CursorLockMode.None;
            // Both the initial-scene callback and sceneLoaded may run on direct startup.
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
                if (root.GetComponent<SandboxController>() != null) return;

            TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (font == null)
            {
                Debug.LogError("Sandbox requires TMP Essential Resources (LiberationSans SDF).");
                return;
            }

            var canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var board = Panel("Board_Backing", canvasObject.transform, new Color(0.73f, 0.61f, 0.46f));
            Stretch(board);
            Texture2D backing = Resources.Load<Texture2D>("SandboxUI/KraftSandboxBoard");
            if (backing != null)
            {
                var backingArt = new GameObject("Kraft board art", typeof(RectTransform), typeof(RawImage))
                    .GetComponent<RawImage>();
                backingArt.transform.SetParent(board, false);
                Stretch(backingArt.rectTransform);
                backingArt.texture = backing;
                backingArt.raycastTarget = false;
            }
            var tray = Panel("Tray", board, backing != null ? Color.clear : new Color(0.91f, 0.85f, 0.72f));
            tray.anchorMin = Vector2.zero;
            tray.anchorMax = new Vector2(0.109f, 1);
            tray.pivot = new Vector2(0, 0.5f);
            tray.sizeDelta = Vector2.zero;
            var layer = new GameObject("Placed_Layer", typeof(RectTransform)).GetComponent<RectTransform>();
            layer.SetParent(board, false);
            Stretch(layer);
            layer.pivot = Vector2.zero;

            var controller = canvasObject.AddComponent<SandboxController>();
            controller.Initialize(board, tray, font);

            var art = canvasObject.AddComponent<SandboxArtLibrary>();
            for (int i = 0; i < SandboxArtLibrary.ItemFiles.Length; i++)
            {
                var item = Panel(SandboxArtLibrary.ItemFiles[i], tray, Color.white);
                var image = item.GetComponent<Image>();
                image.sprite = art.LoadItem(i);
                image.preserveAspect = true;
                item.anchorMin = item.anchorMax = new Vector2(0.526f, 0.926f - i * 0.0774f);
                item.sizeDelta = new Vector2(108, 65);
                item.anchoredPosition = Vector2.zero;
                var shade = item.gameObject.AddComponent<Shadow>();
                shade.effectColor = new Color32(34, 24, 37, 125);
                shade.effectDistance = new Vector2(2, -4);
                item.gameObject.AddComponent<SandboxDragItem>().Configure(layer, controller);
            }

            var events = new GameObject("EventSystem", typeof(EventSystem),
                typeof(InputSystemUIInputModule));
            events.GetComponent<EventSystem>().sendNavigationEvents = false;
            events.AddComponent<SandboxMouseInput>();
            EndingLetterController.Prepare(canvasObject.transform);
            StageBriefing.Show(3, null);
        }

        public static RectTransform Panel(string name, Transform parent, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<RectTransform>();
        }

        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
        }
    }
}
