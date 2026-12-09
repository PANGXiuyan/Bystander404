#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

namespace Bystander404.Sandbox
{
    /// <summary>Optional editor-only acceptance check using mouse events in real Play Mode.</summary>
    public static class SandboxPlayModeCheck
    {
        private const string Key = "Bystander404.Sandbox.Acceptance";
        private static readonly Stack<IEnumerator> routines = new Stack<IEnumerator>();
        private static Mouse testMouse;
        private static Vector2 pointer;
        private static string milestone;
        private static bool exiting;
        private static InputSettings.BackgroundBehavior originalBackground;
        private static InputSettings.EditorInputBehaviorInPlayMode originalEditorInput;
        private static bool changedInputSettings;
        private static Mouse[] pausedMice;

        [InitializeOnLoadMethod]
        private static void Register()
        {
            EditorApplication.playModeStateChanged -= OnPlayState;
            EditorApplication.playModeStateChanged += OnPlayState;
        }

        [MenuItem("Tools/Sandbox/Verify M2 in Play Mode")]
        public static void StartM2() => Start("M2");

        [MenuItem("Tools/Sandbox/Verify M3 in Play Mode")]
        public static void StartM3() => Start("M3");

        private static void Start(string stage)
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
            if (EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Save or discard scene changes before running acceptance.");
            if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset") == null)
            {
                string package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(TMP_Text).Assembly).resolvedPath;
                UnityEditor.AssetPackage.Package.Import(package + "/Package Resources/TMP Essential Resources.unitypackage", false);
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }
            EditorSceneManager.OpenScene("Assets/Scenes/Phase3Sandbox.unity");
            Debug.Log("[Sandbox acceptance] Opened " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            SessionState.SetString(Key, stage);
            EditorApplication.EnterPlaymode();
        }

        private static void OnPlayState(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                milestone = SessionState.GetString(Key, "");
                if (string.IsNullOrEmpty(milestone)) return;
                SessionState.EraseString(Key);
                exiting = false;
                routines.Clear();
                routines.Push(Check());
                EditorApplication.update += Tick;
            }
            if (state == PlayModeStateChange.ExitingPlayMode)
            {
                EditorApplication.update -= Tick;
                routines.Clear();
            }
        }

        private static void Tick()
        {
            try
            {
                if (routines.Count == 0) return;
                IEnumerator current = routines.Peek();
                if (!current.MoveNext())
                {
                    routines.Pop();
                    if (routines.Count == 0) Finish(true);
                }
                else if (current.Current is IEnumerator nested) routines.Push(nested);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Finish(false);
            }
        }

        private static IEnumerator Frames(int count = 4)
        {
            // Editor updates can outpace game frames; wait for distinct game frames.
            int end = Time.frameCount + count;
            while (Time.frameCount < end) yield return null;
        }

        private static IEnumerator MouseAt(Vector2 position, bool pressed)
        {
            pointer = position;
            InputSystem.QueueStateEvent(testMouse,
                new MouseState { position = pointer }.WithButton(MouseButton.Left, pressed));
            yield return Frames();
        }

        private static Vector2 ScreenPoint(RectTransform rect) =>
            RectTransformUtility.WorldToScreenPoint(null, rect.position);

        private static IEnumerator Click(RectTransform rect)
        {
            Vector2 point = ScreenPoint(rect);
            yield return MouseAt(point, false);
            yield return MouseAt(point, true);
            yield return MouseAt(point, false);
        }

        private static IEnumerator DoubleClick(SandboxDragItem item)
        {
            // Four updates per state can exceed the click interval on a slow editor.
            Vector2 point = ScreenPoint(item.Rect);
            yield return MouseAt(point, false);
            InputSystem.QueueStateEvent(testMouse, new MouseState { position = point }.WithButton(MouseButton.Left));
            yield return Frames(1);
            InputSystem.QueueStateEvent(testMouse, new MouseState { position = point });
            yield return Frames(1);
            InputSystem.QueueStateEvent(testMouse, new MouseState { position = point }.WithButton(MouseButton.Left));
            yield return Frames(1);
            InputSystem.QueueStateEvent(testMouse, new MouseState { position = point });
            yield return Frames();
            float end = Time.unscaledTime + 0.22f;
            while (Time.unscaledTime < end) yield return null;
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException("Sandbox acceptance: " + message);
        }

        private static IEnumerator Check()
        {
            yield return Frames(8);
            Debug.Log("[Sandbox acceptance] Playing " + Application.isPlaying + " scene " +
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            originalBackground = InputSystem.settings.backgroundBehavior;
            originalEditorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            changedInputSettings = true;
            // Keep the existing settings instance: swapping ScriptableObjects breaks the
            // Input System's saved editor state when domain reload is disabled.
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            // Native pointer motion must not replace the test pointer between frames.
            pausedMice = InputSystem.devices.OfType<Mouse>().Where(mouse => mouse.enabled).ToArray();
            foreach (Mouse mouse in pausedMice) InputSystem.DisableDevice(mouse);
            testMouse = InputSystem.AddDevice<Mouse>();
            var controller = UnityEngine.Object.FindAnyObjectByType<SandboxController>();
            Require(controller != null, "controller not created");
            var items = UnityEngine.Object.FindObjectsByType<SandboxDragItem>()
                .OrderBy(item => Array.IndexOf(SandboxArtLibrary.ItemFiles, item.name)).ToArray();
            Require(items.Length == 12, "expected twelve items");
            foreach (var item in items)
            {
                var image = item.GetComponent<Image>();
                Require(image.sprite != null && image.sprite.name == item.name, "missing supplied art");
                Require(image.preserveAspect && image.color == Color.white, "art must preserve colour and aspect");
            }
            var placement = UnityEngine.Object.FindAnyObjectByType<SandboxPlacementAudio>();
            Require(placement != null && placement.GetComponent<AudioSource>().spatialBlend == 0f,
                "placement uses the dedicated 2D source");
            var layer = (RectTransform)GameObject.Find("Placed_Layer").transform;
            for (int i = 0; i < items.Length; i++)
            {
                SandboxDragItem item = items[i];
                Vector2 start = ScreenPoint(item.Rect);
                Vector2 target = new Vector2(384 + i % 4 * 320, 832 - i / 4 * 256);
                Vector2 end = RectTransformUtility.WorldToScreenPoint(null, layer.TransformPoint(target + new Vector2(3, 2)));
                yield return MouseAt(start, false);
                yield return MouseAt(start, true);
                Require(Mathf.Abs(item.Rect.localScale.x - 1.05f) < 0.001f, "press scale");
                yield return MouseAt(Vector2.Lerp(start, end, 0.5f), true);
                yield return MouseAt(end, true);
                Require(placement.PlayCount == i, "dragging must stay silent");
                yield return MouseAt(end, false);
                Require(placement.PlayCount == i + 1, "each snapped placement must play just once");
                Require(item.IsPlaced, item.name + " did not leave tray");
                Require(Vector2.Distance(item.Rect.localPosition, target) < 0.1f, item.name + " did not snap");
                Require(item.Rect.localScale == Vector3.one, "release scale");
            }
            Require(controller.UndoCount == 12, "each placement should record once");
            for (int i = 0; i < 5; i++)
            {
                yield return DoubleClick(items[i]);
                var popup = GameObject.Find("Label_Popup");
                Require(popup != null, "double click did not open popup");
                yield return Click((RectTransform)popup.transform.Find("Label_" + i));
                Require(items[i].Label == SandboxController.Labels[i], "label attachment");
            }
            for (int i = 4; i >= 2; i--)
            {
                yield return Click((RectTransform)GameObject.Find("Btn_Undo").transform);
                Require(string.IsNullOrEmpty(items[i].Label), "undo label removal");
                Require(items[0].Label == SandboxController.Labels[0], "undo touched another item");
            }
            Require(controller.UndoCount == 14, "undo stack after three undos");
            // Verify replacement, removal, and undo of each label action.
            yield return DoubleClick(items[0]);
            yield return Click((RectTransform)GameObject.Find("Label_Popup").transform.Find("Label_9"));
            Require(items[0].Label == "Hard to say", "replace label");
            yield return DoubleClick(items[0]);
            yield return Click((RectTransform)GameObject.Find("Label_Popup").transform.Find("Label_9"));
            Require(string.IsNullOrEmpty(items[0].Label), "remove label");
            yield return Click((RectTransform)GameObject.Find("Btn_Undo").transform);
            Require(items[0].Label == "Hard to say", "undo removal");
            yield return Click((RectTransform)GameObject.Find("Btn_Undo").transform);
            Require(items[0].Label == "I saw it", "undo replacement");
            Require(placement.PlayCount == 12, "label editing and undo must stay silent");
            if (milestone == "M3") yield return CheckDone(controller, items, placement);
            Debug.Log("[Sandbox acceptance] " + milestone + " PASS: actual Play Mode mouse/UI checks completed.");
        }

        private static IEnumerator CheckDone(SandboxController controller, SandboxDragItem[] items, SandboxPlacementAudio placement)
        {
            Vector2 original = items[0].Rect.localPosition;
            Vector2 start = ScreenPoint(items[0].Rect);
            var layer = (RectTransform)items[0].transform.parent;
            yield return Click(items[0].Rect);
            yield return MouseAt(start, true);
            yield return MouseAt(start + new Vector2(38, 0), true);
            yield return MouseAt(start, true);
            yield return MouseAt(start, false);
            Require(placement.PlayCount == 12, "click and drag back to original point must stay silent");
            Vector2 invalid = new Vector2(-30, start.y);
            yield return MouseAt(start, true);
            yield return MouseAt(invalid, true);
            yield return MouseAt(invalid, false);
            Require(placement.PlayCount == 12 && Vector2.Distance(items[0].Rect.localPosition, original) < 0.1f,
                "drop outside must restore the item silently");
            // Cross the UI's screen-pixel drag threshold, then stop 12 reference pixels
            // beyond the next grid point (a short 12px move may only count as a click).
            Vector2 unsnapped = original + new Vector2(76, 0);
            Vector2 destination = RectTransformUtility.WorldToScreenPoint(null, layer.TransformPoint(unsnapped));
            yield return MouseAt(start, false);
            yield return MouseAt(start, true);
            yield return MouseAt(destination, true);
            yield return MouseAt(destination, false);
            Require(Vector2.Distance(items[0].Rect.localPosition, unsnapped) < 0.1f,
                "release outside eight pixels must not snap");
            Require(placement.PlayCount == 13, "moving to a new unsnapped position must play once");
            yield return Click((RectTransform)GameObject.Find("Btn_Undo").transform);
            Require(Vector2.Distance(items[0].Rect.localPosition, original) < 0.1f, "undo movement");
            Require(items[0].Label == "I saw it", "moving/undo must preserve label");
            Require(placement.PlayCount == 13, "undo movement must stay silent");
            var attached = (RectTransform)items[0].transform.Find("Attached_Label");
            Require(attached.anchoredPosition == new Vector2(12, -12), "label corner offset");

            yield return DoubleClick(items[0]);
            var popup = GameObject.Find("Label_Popup");
            var tray = GameObject.Find("Tray");
            var undo = GameObject.Find("Btn_Undo");
            var done = GameObject.Find("Btn_Done");
            var positions = items.Select(item => item.Rect.localPosition).ToArray();
            var labels = items.Select(item => item.Label).ToArray();
            yield return Click((RectTransform)done.transform);
            Require(controller.IsLocked && !tray.activeSelf && !undo.activeSelf && !done.activeSelf,
                "Done must hide tray and both buttons and lock editing");
            Require(!popup.activeSelf, "Done must close label popup");
            start = ScreenPoint(items[0].Rect);
            yield return MouseAt(start, false);
            yield return MouseAt(start, true);
            yield return MouseAt(start + new Vector2(100, 100), true);
            yield return MouseAt(start + new Vector2(100, 100), false);
            yield return DoubleClick(items[0]);
            controller.UndoLast();
            yield return Frames(30);
            Require(!popup.activeSelf, "locked collage must not reopen popup");
            for (int i = 0; i < items.Length; i++)
            {
                Require(items[i].gameObject.activeInHierarchy, "placed collage must stay visible");
                Require(items[i].Rect.localPosition == positions[i], "layout moved after Done");
                Require(items[i].Label == labels[i], "label changed after Done");
                Require(items[i].Rect.localScale == Vector3.one, "locked item scaled");
            }
        }

        private static void Finish(bool passed)
        {
            if (exiting) return;
            exiting = true;
            EditorApplication.update -= Tick;
            if (testMouse != null) InputSystem.RemoveDevice(testMouse);
            if (pausedMice != null)
                foreach (Mouse mouse in pausedMice)
                    if (mouse.added) InputSystem.EnableDevice(mouse);
            pausedMice = null;
            if (changedInputSettings)
            {
                InputSystem.settings.backgroundBehavior = originalBackground;
                InputSystem.settings.editorInputBehaviorInPlayMode = originalEditorInput;
                changedInputSettings = false;
            }
            if (!passed) Debug.LogError("[Sandbox acceptance] " + milestone + " FAIL");
            EditorApplication.ExitPlaymode();
            if (Application.isBatchMode)
            {
                EditorApplication.delayCall += () => EditorApplication.Exit(passed ? 0 : 1);
            }
        }
    }
}
#endif
