using UnityEngine;

/// <summary>
/// Simple third-person camera that stays behind and above a target.
/// Follows the target's position with smooth damping and always looks at it.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("The object this camera follows. If left empty, the 'Player' object is used automatically.")]
    [SerializeField] private Transform target;

    [Header("Follow")]
    [Tooltip("Camera position relative to the target.")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -8f);

    [Tooltip("How quickly the camera catches up to the target. Higher values follow faster.")]
    [SerializeField] private float followSmooth = 8f;

    private void Awake()
    {
        // If no target is assigned in the Inspector, find the Player object by name.
        if (target == null)
        {
            GameObject player = GameObject.Find("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSmooth * Time.deltaTime);

        transform.LookAt(target);
    }
}
