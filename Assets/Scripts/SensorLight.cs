using UnityEngine;

/// <summary>
/// Turns a sensor light on when the player enters a horizontal trigger distance
/// and off when the player leaves it. Plays a one-shot click sound on the
/// rising edge only when an AudioClip is assigned. Lighting only; no gameplay
/// or selection logic.
/// </summary>
[RequireComponent(typeof(Light))]
public class SensorLight : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("The player to track. Auto-found as 'Player' if left empty.")]
    [SerializeField] private Transform player;

    [Header("Detection")]
    [Tooltip("Horizontal (XZ) distance below which the light turns on.")]
    [SerializeField] private float triggerDistance = 6f;

    [Header("Audio (optional)")]
    [Tooltip("Click sound played when the light turns on. Optional; silent when empty.")]
    [SerializeField] private AudioClip clickClip;

    private Light pointLight;
    private AudioSource audioSource;
    private bool lastOn = false;

    private void Awake()
    {
        pointLight = GetComponent<Light>();
        audioSource = GetComponent<AudioSource>();

        if (player == null)
        {
            GameObject playerObject = GameObject.Find("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }
    }

    private void OnEnable()
    {
        // Start from a clean off state whenever the object is enabled, so
        // returning to Stage 1 or re-enabling a gate never leaves the light on.
        lastOn = false;
        if (pointLight != null)
        {
            pointLight.enabled = false;
        }
    }

    private void OnDisable()
    {
        // Avoid a stuck-on light when the object is deactivated (Stage 2).
        lastOn = false;
        if (pointLight != null)
        {
            pointLight.enabled = false;
        }
    }

    private void Update()
    {
        if (player == null || pointLight == null)
        {
            return;
        }

        // Horizontal distance only; ignore the height difference.
        Vector3 delta = player.position - transform.position;
        delta.y = 0f;
        bool near = delta.sqrMagnitude <= triggerDistance * triggerDistance;

        if (near == lastOn)
        {
            return;
        }

        lastOn = near;
        pointLight.enabled = near;

        if (near && audioSource != null && clickClip != null)
        {
            audioSource.PlayOneShot(clickClip);
        }
    }
}
