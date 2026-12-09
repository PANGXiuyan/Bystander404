using UnityEngine;

/// <summary>
/// One pair of transparent choice doors.
/// Resolves once, records the choice, disables both doors, and advances the
/// respawn checkpoint to the position after this gate.
/// </summary>
public class ChoiceGate : MonoBehaviour
{
    [Header("Gate Identity")]
    [Tooltip("Index of this gate, starting from 1.")]
    public int gateIndex = 1;

    [Header("Left Door")]
    public string leftChoice = "Stay Silent";
    public float leftPressureDelta = 0f;

    [Header("Right Door")]
    public string rightChoice = "Repost";
    public float rightPressureDelta = 1f;

    [Header("References (auto-assigned if left empty)")]
    [SerializeField] private GateDoor leftDoor;
    [SerializeField] private GateDoor rightDoor;
    [Tooltip("Where the player respawns after completing this gate.")]
    [SerializeField] private Transform checkpoint;

    private bool resolved = false;
    private bool pendingSet = false;
    private bool pendingLeft = false;

    private void Awake()
    {
        // Auto-wire references from the hierarchy so the gate works without
        // manual Inspector assignment.
        if (checkpoint == null)
        {
            Transform cp = transform.Find("Checkpoint");
            if (cp != null)
            {
                checkpoint = cp;
            }
        }

        GateDoor[] doors = GetComponentsInChildren<GateDoor>();
        foreach (GateDoor door in doors)
        {
            if (door.transform.localPosition.x < 0f)
            {
                leftDoor = door;
            }
            else
            {
                rightDoor = door;
            }
        }
    }

    /// <summary>
    /// Locks the pending choice to the left door. The choice is only recorded
    /// once the player actually passes through that door.
    /// </summary>
    public void ChooseLeft()
    {
        if (!resolved && !pendingSet)
        {
            pendingSet = true;
            pendingLeft = true;
        }
    }

    /// <summary>
    /// Locks the pending choice to the right door. The choice is only recorded
    /// once the player actually passes through that door.
    /// </summary>
    public void ChooseRight()
    {
        if (!resolved && !pendingSet)
        {
            pendingSet = true;
            pendingLeft = false;
        }
    }

    /// <summary>
    /// Clears a pending choice that has not been completed (used after a fall).
    /// </summary>
    public void CancelPending()
    {
        if (!resolved)
        {
            pendingSet = false;
        }
    }

    /// <summary>
    /// Whether this gate has been passed and its choice recorded.
    /// </summary>
    public bool IsResolved
    {
        get { return resolved; }
    }

    /// <summary>
    /// Resets this gate so it can be re-used in a new round. Re-enables both
    /// doors and clears the resolved/pending state.
    /// </summary>
    public void Reset()
    {
        resolved = false;
        pendingSet = false;
        pendingLeft = false;

        if (leftDoor != null)
        {
            leftDoor.Enable();
        }
        if (rightDoor != null)
        {
            rightDoor.Enable();
        }
    }

    /// <summary>
    /// Called by a door's trigger when the player passes through it.
    /// Rejects the call when no choice is pending or the player crossed the
    /// wrong door, so pressure and checkpoint are only updated on a valid pass.
    /// </summary>
    public void Resolve(GateDoor door)
    {
        if (resolved || !pendingSet)
        {
            return;
        }

        bool crossedLeft = (door == leftDoor);
        if (crossedLeft != pendingLeft)
        {
            Debug.LogWarning("[ChoiceGate] Gate " + gateIndex +
                " rejected: the player crossed the unselected door.");
            return;
        }

        resolved = true;
        pendingSet = false;

        string label;
        float delta;
        if (crossedLeft)
        {
            label = leftChoice;
            delta = leftPressureDelta;
        }
        else
        {
            label = rightChoice;
            delta = rightPressureDelta;
        }

        if (ChoiceRecorder.Instance != null)
        {
            ChoiceRecorder.Instance.RecordChoice(gateIndex, label, delta);
        }

        // Disable both doors so this gate can never be completed again.
        if (leftDoor != null)
        {
            leftDoor.Disable();
        }
        if (rightDoor != null)
        {
            rightDoor.Disable();
        }

        // Immediately move the respawn point to after this gate.
        if (FallRespawn.Instance != null && checkpoint != null)
        {
            FallRespawn.Instance.SetCheckpoint(checkpoint);
        }
    }
}
