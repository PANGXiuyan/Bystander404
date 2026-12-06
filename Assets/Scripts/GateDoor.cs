using UnityEngine;

/// <summary>
/// A trigger placed behind one transparent door.
/// Detects the player passing through the door opening and reports it to the
/// parent ChoiceGate.
/// </summary>
[RequireComponent(typeof(Collider))]
public class GateDoor : MonoBehaviour
{
    [Tooltip("The gate pair this door belongs to (auto-assigned if left empty).")]
    [SerializeField] private ChoiceGate gate;

    private void Awake()
    {
        if (gate == null)
        {
            gate = GetComponentInParent<ChoiceGate>();
        }

        // A kinematic Rigidbody makes Unity send OnTriggerEnter to this trigger
        // when the player's CharacterController passes through it.
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only react to the player, which uses a CharacterController.
        if (other.GetComponent<CharacterController>() == null)
        {
            return;
        }

        if (gate != null)
        {
            gate.Resolve(this);
        }
    }

    /// <summary>
    /// Turns this door's trigger off after the gate has been resolved.
    /// </summary>
    public void Disable()
    {
        Collider trigger = GetComponent<Collider>();
        if (trigger != null)
        {
            trigger.enabled = false;
        }
    }

    /// <summary>
    /// Re-enables this door's trigger after the gate has been reset.
    /// </summary>
    public void Enable()
    {
        Collider trigger = GetComponent<Collider>();
        if (trigger != null)
        {
            trigger.enabled = true;
        }
    }
}
