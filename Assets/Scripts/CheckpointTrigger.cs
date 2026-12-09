using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A checkpoint that activates when the player genuinely reaches it.
/// Advances FallRespawn to this checkpoint only if its order is higher than the
/// current one, so earlier checkpoints can never overwrite later ones.
/// </summary>
public class CheckpointTrigger : MonoBehaviour
{
    [Header("Checkpoint")]
    [Tooltip("Order of this checkpoint. Higher order means further along the route.")]
    public int order = 1;

    [Tooltip("Where the player respawns (auto-found as child 'RespawnPoint').")]
    [SerializeField] private Transform respawnPoint;

    [Header("Activation")]
    [Tooltip("Only activate while the player is grounded (avoids airborne activation).")]
    [SerializeField] private bool requireGrounded = true;

    [Header("Feedback (optional)")]
    [SerializeField] private Text feedbackText;

    private bool activated = false;
    private Collider triggerCollider;

    private void Awake()
    {
        triggerCollider = GetComponent<Collider>();

        // A kinematic Rigidbody makes OnTriggerEnter fire for the CharacterController.
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.isKinematic = true;
        rb.useGravity = false;

        if (respawnPoint == null)
        {
            Transform child = transform.Find("RespawnPoint");
            if (child != null)
            {
                respawnPoint = child;
            }
        }

        if (feedbackText == null)
        {
            GameObject textObject = GameObject.Find("CheckpointText");
            if (textObject != null)
            {
                feedbackText = textObject.GetComponent<Text>();
            }
        }

        if (triggerCollider == null || !triggerCollider.isTrigger)
        {
            Debug.LogError("[CheckpointTrigger] Missing trigger collider on " + name + ".");
        }
        if (respawnPoint == null)
        {
            Debug.LogError("[CheckpointTrigger] Missing RespawnPoint on " + name + ".");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        TryActivate(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryActivate(other);
    }

    private void TryActivate(Collider other)
    {
        if (activated)
        {
            return;
        }

        CharacterController controller = other.GetComponent<CharacterController>();
        if (controller == null)
        {
            return;
        }

        if (requireGrounded && !controller.isGrounded)
        {
            return;
        }

        if (FallRespawn.Instance == null || respawnPoint == null)
        {
            return;
        }

        if (FallRespawn.Instance.TryAdvanceCheckpoint(respawnPoint, order))
        {
            activated = true;

            // One-shot: stop future triggers.
            if (triggerCollider != null)
            {
                triggerCollider.enabled = false;
            }

            Debug.Log("[CheckpointTrigger] Checkpoint " + order + " activated.");
            ShowFeedback();
        }
    }

    private void ShowFeedback()
    {
        if (feedbackText == null)
        {
            return;
        }

        feedbackText.text = "已到达检查点，跌落后将从这里重新出发。\nCheckpoint reached. After a fall, you’ll restart here.";
        feedbackText.gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(HideFeedbackAfterDelay());
    }

    /// <summary>
    /// Re-arms this checkpoint for a new round: clears the one-shot activated
    /// flag and re-enables the trigger collider so it can fire again.
    /// </summary>
    public void ResetCheckpoint()
    {
        activated = false;

        if (triggerCollider != null)
        {
            triggerCollider.enabled = true;
        }
    }

    private IEnumerator HideFeedbackAfterDelay()
    {
        yield return new WaitForSeconds(1.5f);
        if (feedbackText != null)
        {
            feedbackText.gameObject.SetActive(false);
        }
    }
}
