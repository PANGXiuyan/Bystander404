using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Marks the end of the Phase 2 parkour. When the player enters the trigger,
/// a completion message is shown and logged.
/// </summary>
public class Phase2Goal : MonoBehaviour
{
    [SerializeField] private Text completedText;

    private void Awake()
    {
        // A kinematic Rigidbody makes OnTriggerEnter fire for the player's
        // CharacterController (same pattern as GateDoor).
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.isKinematic = true;
        rb.useGravity = false;

        Transform textTransform = transform.Find("Canvas/CompletedText");
        if (textTransform != null)
        {
            completedText = textTransform.GetComponent<Text>();
            if (completedText != null)
            {
                completedText.gameObject.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>() == null)
        {
            return;
        }

        Debug.Log("Phase 2 Completed");
        if (completedText != null)
        {
            completedText.gameObject.SetActive(true);
            completedText.text = "Phase 2 Completed";
        }
    }
}
