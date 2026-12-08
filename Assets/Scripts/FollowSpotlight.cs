using UnityEngine;

/// <summary>
/// Keeps a spotlight above and behind the player, aimed at the player's body,
/// creating a limited theatrical follow spot. Follows smoothly in LateUpdate.
/// </summary>
[RequireComponent(typeof(Light))]
public class FollowSpotlight : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("The player to follow. Auto-found as 'Player' if left empty.")]
    [SerializeField] private Transform target;

    [Header("Follow")]
    [Tooltip("Position relative to the target.")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 8f, -3f);

    [Tooltip("How quickly the light catches up to the target.")]
    [SerializeField] private float followSmooth = 10f;

    private void Awake()
    {
        if (target == null)
        {
            GameObject playerObject = GameObject.Find("Player");
            if (playerObject != null)
            {
                target = playerObject.transform;
            }
        }
    }

    private void OnEnable()
    {
        // Snap immediately to the target when enabled so the light starts in
        // the correct position instead of lingering at a stale location.
        SnapToTarget();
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

        transform.LookAt(target.position + Vector3.up * 1f);
    }

    private void SnapToTarget()
    {
        if (target == null)
        {
            return;
        }

        transform.position = target.position + offset;
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}
