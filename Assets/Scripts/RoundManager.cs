using System;
using System.Reflection;
using UnityEngine;

/// <summary>
/// Tracks the current Phase 2 round and how many times the player has fallen in
/// this round. On the third fall in a non-testing round, normal checkpoint
/// respawning is blocked and a failure notification is raised (the actual
/// failure transition is implemented in later milestones).
/// </summary>
public class RoundManager : MonoBehaviour
{
    public static RoundManager Instance { get; private set; }

    [Tooltip("Current Phase 2 round, starting from 1.")]
    [SerializeField] private int currentRound = 1;

    private int fallsThisRound = 0;
    private bool failureNotified = false;
    private bool? testingMode = null;

    /// <summary>
    /// Raised once when the current round has failed, with the failed round
    /// number as its argument. Listeners are notified synchronously.
    /// </summary>
    public event Action<int> OnRoundFailed;

    private void Awake()
    {
        Instance = this;
    }

    public int CurrentRound
    {
        get { return currentRound; }
    }

    public int FallsThisRound
    {
        get { return fallsThisRound; }
    }

    /// <summary>
    /// True once the current round has failed and not yet been reset.
    /// </summary>
    public bool RoundFailed { get; private set; }

    /// <summary>
    /// Starts a new round with a fresh fall counter.
    /// </summary>
    public void ResetRound(int round)
    {
        currentRound = round;
        fallsThisRound = 0;
        failureNotified = false;
        RoundFailed = false;
    }

    /// <summary>
    /// Records one fall. Returns true when the normal checkpoint respawn should
    /// happen, and false when the third fall has occurred and respawn must be
    /// blocked.
    /// </summary>
    public bool RecordFall(bool inPhase2)
    {
        // Phase 1 or independent Phase 2 testing: always respawn and never count.
        if (!inPhase2 || IsTestingMode())
        {
            return true;
        }

        if (failureNotified)
        {
            return false; // keep blocked after failure.
        }

        fallsThisRound++;
        if (fallsThisRound < 3)
        {
            return true;
        }

        failureNotified = true;
        NotifyFailure();
        return false;
    }

    private void NotifyFailure()
    {
        // Capture the failed round before the event fires. Listeners may
        // synchronously call ResetRound, which changes currentRound.
        int failedRound = currentRound;
        RoundFailed = true;

        Debug.Log("[RoundManager] Round " + failedRound + " failed after " +
            fallsThisRound + " falls.");

        if (OnRoundFailed != null)
        {
            OnRoundFailed(failedRound);
        }
    }

    private bool IsTestingMode()
    {
        if (testingMode == null)
        {
            testingMode = ReadTestingMode();
        }
        return testingMode.Value;
    }

    private bool ReadTestingMode()
    {
        Phase2Controller controller = FindAnyObjectByType<Phase2Controller>();
        if (controller == null)
        {
            return false;
        }

        FieldInfo field = typeof(Phase2Controller).GetField(
            "startInPhase2", BindingFlags.NonPublic | BindingFlags.Instance);
        return field != null && (bool)field.GetValue(controller);
    }
}
