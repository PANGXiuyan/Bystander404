using UnityEngine;

/// <summary>
/// Temporary fall detection for the parkour prototype.
/// When the player falls below a Y threshold, the player is moved back to a
/// respawn point and their vertical velocity is reset.
/// This simple behavior will be replaced by the confirmed checkpoint system later.
/// </summary>
public class FallRespawn : MonoBehaviour
{
    /// <summary>
    /// The single FallRespawn in the scene, used by ChoiceGate to advance the
    /// respawn checkpoint.
    /// </summary>
    public static FallRespawn Instance { get; private set; }

    [Header("Fall Detection")]
    [Tooltip("Y position below which the player is considered to have fallen.")]
    [SerializeField] private float fallYThreshold = -5f;

    [Header("Respawn")]
    [Tooltip("The Transform the player is moved to after falling.")]
    [SerializeField] private Transform respawnPoint;

    [Header("Target")]
    [Tooltip("The player to watch. If left empty, the 'Player' object is used automatically.")]
    [SerializeField] private Transform player;

    private PlayerController playerController;
    private int checkpointOrder = 0;

    private void Awake()
    {
        Instance = this;

        // If no player is assigned, find the Player object by name.
        if (player == null)
        {
            GameObject playerObject = GameObject.Find("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        // If no respawn point is assigned, find the RespawnPoint object by name.
        if (respawnPoint == null)
        {
            GameObject respawnObject = GameObject.Find("RespawnPoint");
            if (respawnObject != null)
            {
                respawnPoint = respawnObject.transform;
            }
        }

        if (player != null)
        {
            playerController = player.GetComponent<PlayerController>();
        }
    }

    private void Update()
    {
        if (player == null || respawnPoint == null)
        {
            return;
        }

        if (player.position.y < fallYThreshold)
        {
            player.position = respawnPoint.position;
            Physics.SyncTransforms();

            // Stop any leftover downward speed so the player does not keep falling
            // right after being moved back to the respawn point.
            if (playerController != null)
            {
                playerController.ResetVerticalVelocity();
            }
        }
    }

    /// <summary>
    /// Changes the respawn position to a new checkpoint (for example, after the
    /// player passes a choice gate).
    /// </summary>
    public void SetCheckpoint(Transform checkpoint)
    {
        if (checkpoint != null)
        {
            respawnPoint = checkpoint;
        }
    }

    /// <summary>
    /// Sets the initial respawn point and resets the checkpoint order.
    /// Used when Phase 2 starts so earlier checkpoints can later advance it.
    /// </summary>
    public void InitializeCheckpoint(Transform checkpoint, int order)
    {
        if (checkpoint != null)
        {
            respawnPoint = checkpoint;
            checkpointOrder = order;
        }
    }

    /// <summary>
    /// Advances the respawn point only when the given order is higher than the
    /// current one. This guarantees an earlier checkpoint can never overwrite a
    /// later one. Returns true when the checkpoint was advanced.
    /// </summary>
    public bool TryAdvanceCheckpoint(Transform checkpoint, int order)
    {
        if (checkpoint == null || order <= checkpointOrder)
        {
            return false;
        }

        respawnPoint = checkpoint;
        checkpointOrder = order;
        return true;
    }
}
