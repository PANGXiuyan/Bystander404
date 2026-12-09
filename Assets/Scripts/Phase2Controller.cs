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

    [Header("Stage 2 Lanterns")]
    [SerializeField] private AudioClip lanternClick;
    [SerializeField, Range(0f, 1f)] private float lanternSfxVolume = 0.58f;
    [SerializeField] private bool lanternSfxMuted;
    [SerializeField] private UnityEngine.Audio.AudioMixerGroup lanternSfxOutput;
    [Tooltip("How far the sensing area extends outside the platform sides.")]
    [SerializeField, Min(0f)] private float lanternSidePadding = 0.25f;
    [Tooltip("Sensing distance along each platform from its entrance.")]
    [SerializeField, Min(0.3f)] private float lanternTriggerDepth = 2.7f;
    [Tooltip("Distance past the starting spawn before the first lamp can sense the player.")]
    [SerializeField, Min(0.1f)] private float startingLanternDelayDistance = 0.75f;

    internal AudioClip LanternClick => lanternClick;
    internal float LanternSfxVolume => lanternSfxVolume;
    internal bool LanternSfxMuted => lanternSfxMuted;
    internal UnityEngine.Audio.AudioMixerGroup LanternSfxOutput => lanternSfxOutput;
    internal float LanternSidePadding => lanternSidePadding;
    internal float LanternTriggerDepth => lanternTriggerDepth;
    internal float StartingLanternDelayDistance => startingLanternDelayDistance;
    internal Transform Phase2Start => phase2Start;

    private bool phase2Entered = false;
    private bool returnInProgress = false;
    private bool subscribed = false;
    private GameObject paperScenery;

    private void Start()
    {
        SubscribeToRoundFailure();

        if (startInPhase2)
        {
            EnterPhase2();
        }
    }

    private void OnDestroy()
    {
        UnsubscribeFromRoundFailure();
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

    private void SubscribeToRoundFailure()
    {
        if (subscribed || RoundManager.Instance == null)
        {
            return;
        }

        RoundManager.Instance.OnRoundFailed += HandleRoundFailed;
        subscribed = true;
    }

    private void UnsubscribeFromRoundFailure()
    {
        if (!subscribed || RoundManager.Instance == null)
        {
            return;
        }

        RoundManager.Instance.OnRoundFailed -= HandleRoundFailed;
        subscribed = false;
    }

    private void HandleRoundFailed(int failedRound)
    {
        if (returnInProgress)
        {
            return;
        }

        if (failedRound == 1)
        {
            ReturnToPhase1();
        }
        else
        {
            Debug.Log("[Phase2Controller] Round " + failedRound +
                " failed; entering Stage 3.");
            StageExit.GoToSandbox();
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

        // Keep manual movement disabled until the optional Stage 2 briefing completes.
        GameObject player = FindRoot("Player");
        PlayerController playerController = player != null ? player.GetComponent<PlayerController>() : null;
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        SetPhase1ObjectsActive(false);
        SetPhase2ObjectsActive(true);
        if (paperScenery == null)
        {
            paperScenery = new GameObject("Phase 2 Paper Scenery");
            paperScenery.transform.SetParent(transform, false);
            paperScenery.AddComponent<Phase2PaperScenery>();
        }
        paperScenery.SetActive(true);

        // Re-arm both Phase 2 checkpoints so a new round starts with them
        // triggerable again (their one-shot state was consumed last round).
        ResetPhase2Checkpoints();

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

        // Apply difficulty once, based on the accumulated HarassmentPressure.
        Phase2Difficulty difficulty = GetComponent<Phase2Difficulty>();
        if (difficulty != null)
        {
            difficulty.ApplyDifficulty();
        }
        StageBriefing.Show(2, () => {
            if (playerController != null && phase2Entered && !returnInProgress)
                playerController.enabled = true;
        });
    }

    private static void ResetPhase2Checkpoints()
    {
        string[] checkpointNames = { "Checkpoint_1", "Checkpoint_2" };
        foreach (string name in checkpointNames)
        {
            GameObject root = FindRoot(name);
            if (root == null)
            {
                continue;
            }

            CheckpointTrigger checkpoint = root.GetComponent<CheckpointTrigger>();
            if (checkpoint != null)
            {
                checkpoint.ResetCheckpoint();
            }
        }
    }

    /// <summary>
    /// Returns the player to Phase 1 after a failed first round: stops Phase 2
    /// control, resets all choices and pressure, restores the start screen, and
    /// moves the RoundManager to round 2 with a fresh fall counter.
    /// </summary>
    private void ReturnToPhase1()
    {
        if (returnInProgress)
        {
            return;
        }
        returnInProgress = true;

        GameObject player = FindRoot("Player");
        PlayerController playerController = player != null
            ? player.GetComponent<PlayerController>() : null;
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // Teleport the player to the Phase 1 start with the CharacterController
        // temporarily disabled so the move cannot collide or trigger.
        Transform phase1Start = FallRespawn.Instance != null
            ? FallRespawn.Instance.Phase1StartPoint : null;
        CharacterController controller = player != null
            ? player.GetComponent<CharacterController>() : null;
        if (controller != null)
        {
            controller.enabled = false;
        }
        if (player != null && phase1Start != null)
        {
            player.transform.position = phase1Start.position;
            player.transform.rotation = phase1Start.rotation;
        }
        if (playerController != null)
        {
            playerController.ResetVerticalVelocity();
        }
        Physics.SyncTransforms();
        if (controller != null)
        {
            controller.enabled = true;
        }

        // Switch object sets: Phase 2 off, Phase 1 on.
        SetPhase2ObjectsActive(false);
        if (paperScenery != null)
            paperScenery.SetActive(false);
        SetPhase1ObjectsActive(true);

        // Clear the previous round's choices and pressure.
        if (ChoiceRecorder.Instance != null)
        {
            ChoiceRecorder.Instance.ResetAll();
        }

        // Reset the Phase 1 runner (gates, index, state, started flag).
        GameObject phase1Runner = FindRoot("Phase1Runner");
        Phase1AutoRunner runner = phase1Runner != null
            ? phase1Runner.GetComponent<Phase1AutoRunner>() : null;
        if (runner != null)
        {
            runner.enabled = true;
            runner.Restart();
        }

        // Restore the start screen and clear the choice HUD.
        StartScreenController startScreen = phase1Runner != null
            ? phase1Runner.GetComponent<StartScreenController>() : null;
        if (startScreen != null)
        {
            startScreen.ResetForRestart();
        }
        Phase1ChoiceUI choiceUI = phase1Runner != null
            ? phase1Runner.GetComponent<Phase1ChoiceUI>() : null;
        if (choiceUI != null)
        {
            choiceUI.ResetForRestart();
        }

        // Return fall respawn to Phase 1 and clear Phase 2 fall state.
        if (FallRespawn.Instance != null)
        {
            FallRespawn.Instance.ResetToPhase1();
        }

        // Allow difficulty to be recalculated for the next round.
        Phase2Difficulty difficulty = GetComponent<Phase2Difficulty>();
        if (difficulty != null)
        {
            difficulty.ResetForNewRound();
        }

        // Move to round 2 with a fresh fall counter.
        if (RoundManager.Instance != null)
        {
            RoundManager.Instance.ResetRound(2);
        }

        // Allow Phase 2 to be entered again in round 2.
        phase2Entered = false;

        returnInProgress = false;
    }

    private static void SetPhase1ObjectsActive(bool active)
    {
        SetRootActive("Phase1Runner", active);
        SetRootActive("Phase1Runway", active);
        for (int i = 1; i <= 5; i++)
        {
            SetRootActive("Gate_" + i, active);
        }
        for (int i = 1; i <= 8; i++)
        {
            SetRootActive("Panel_" + i, active);
        }
    }

    private static void SetPhase2ObjectsActive(bool active)
    {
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
            SetRootActive(objectName, active);
        }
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
