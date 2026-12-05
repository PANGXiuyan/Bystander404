using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Sets up the Phase 2 parkour area for independent testing. It disables the
/// Phase 1 auto-runner and objects, enables the Phase 2 platforms and obstacles,
/// returns control to the player, and points fall respawn at the Phase 2 start.
/// The HarassmentPressure value is only logged for now.
/// </summary>
public class Phase2Controller : MonoBehaviour
{
    [Tooltip("Start directly in Phase 2 for testing (Phase 1 is skipped).")]
    [SerializeField] private bool startInPhase2 = false;

    [Tooltip("Phase 2 start / respawn position (auto-found if left empty).")]
    [SerializeField] private Transform phase2Start;

    private bool phase2Entered = false;

    private void Start()
    {
        if (startInPhase2)
        {
            EnterPhase2();
        }
    }

    private void Update()
    {
        if (startInPhase2 || phase2Entered)
        {
            return;
        }

        GameObject phase1Runner = FindRoot("Phase1Runner");
        if (phase1Runner == null)
        {
            return;
        }

        Phase1AutoRunner runner = phase1Runner.GetComponent<Phase1AutoRunner>();
        if (runner != null && runner.IsPhase1Complete)
        {
            EnterPhase2();
        }
    }

    private void EnterPhase2()
    {
        if (phase2Entered)
        {
            return;
        }
        phase2Entered = true;

        if (phase2Start == null)
        {
            GameObject startObject = FindRoot("Phase2Start");
            if (startObject != null)
            {
                phase2Start = startObject.transform;
            }
        }

        // Stop the auto-runner before switching control. Start runs after Awake,
        // so this happens after Phase1AutoRunner has disabled the PlayerController.
        GameObject phase1Runner = FindRoot("Phase1Runner");
        if (phase1Runner != null)
        {
            Phase1AutoRunner runner = phase1Runner.GetComponent<Phase1AutoRunner>();
            if (runner != null)
            {
                runner.enabled = false;
            }
        }

        // Give manual control back to the player.
        GameObject player = FindRoot("Player");
        PlayerController playerController = player != null ? player.GetComponent<PlayerController>() : null;
        if (playerController != null)
        {
            playerController.enabled = true;
        }

        // Disable Phase 1 objects.
        SetRootActive("Phase1Runner", false);
        SetRootActive("Phase1Runway", false);
        for (int i = 1; i <= 5; i++)
        {
            SetRootActive("Gate_" + i, false);
        }
        for (int i = 1; i <= 8; i++)
        {
            SetRootActive("Panel_" + i, false);
        }

        // Enable Phase 2 platforms and obstacles.
        string[] phase2Objects =
        {
            "Platform_Start", "Platform_2", "Platform_8", "Platform_3",
            "Platform_4", "Platform_5", "Platform_End", "Platform_9",
            "Platform_10", "Platform_11", "Platform_12", "Platform_7",
            "Checkpoint_1", "Checkpoint_2", "Phase2HUD",
            "Hurdle_1", "Hurdle_2", "Hurdle_3", "TallBlock", "RotatingBar"
        };
        foreach (string objectName in phase2Objects)
        {
            SetRootActive(objectName, true);
        }

        // Move the player to the Phase 2 start and update fall respawn.
        if (player != null && phase2Start != null)
        {
            player.transform.position = phase2Start.position;
            Physics.SyncTransforms();

            if (FallRespawn.Instance != null)
            {
                FallRespawn.Instance.InitializeCheckpoint(phase2Start, 0);
            }
        }

        // Report the accumulated pressure (no difficulty change yet).
        float pressure = ChoiceRecorder.Instance != null
            ? ChoiceRecorder.Instance.GetHarassmentPressure()
            : 0f;
        Debug.Log("[Phase2] HarassmentPressure = " + pressure);
    }

    private static GameObject FindRoot(string name)
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name == name)
            {
                return root;
            }
        }
        return null;
    }

    private static void SetRootActive(string name, bool active)
    {
        GameObject root = FindRoot(name);
        if (root != null)
        {
            root.SetActive(active);
        }
    }
}
