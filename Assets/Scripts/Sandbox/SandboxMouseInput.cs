using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace Bystander404.Sandbox
{
    /// <summary>Enables only mouse position and the left mouse button for this scene.</summary>
    [RequireComponent(typeof(InputSystemUIInputModule))]
    public class SandboxMouseInput : MonoBehaviour
    {
        private InputAction point;
        private InputAction click;
        private InputActionReference pointReference;
        private InputActionReference clickReference;
        private InputActionAsset actions;

        private void Awake()
        {
            Cursor.visible = true; Cursor.lockState = CursorLockMode.None;
            var module = GetComponent<InputSystemUIInputModule>();
            module.UnassignActions();
            actions = ScriptableObject.CreateInstance<InputActionAsset>();
            var map = new InputActionMap("SandboxMouse");
            actions.AddActionMap(map);
            point = map.AddAction("MousePosition", InputActionType.PassThrough,
                "<Mouse>/position", expectedControlLayout: "Vector2");
            click = map.AddAction("MouseClick", InputActionType.PassThrough,
                "<Mouse>/leftButton", expectedControlLayout: "Button");
            pointReference = InputActionReference.Create(point);
            clickReference = InputActionReference.Create(click);
            module.point = pointReference;
            module.leftClick = clickReference;
            point.Enable();
            click.Enable();
        }

        private void OnDestroy()
        {
            if (actions != null) actions.Disable();
            if (pointReference != null) Destroy(pointReference);
            if (clickReference != null) Destroy(clickReference);
            if (actions != null) Destroy(actions);
        }
    }
}
