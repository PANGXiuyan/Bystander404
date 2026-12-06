using UnityEngine;

/// <summary>
/// Shows the Phase 1 start screen and starts the auto-runner when the player
/// clicks Start. The start screen is hidden and the auto-runner is started only
/// once.
/// </summary>
public class StartScreenController : MonoBehaviour
{
    [SerializeField] private Phase1AutoRunner phase1AutoRunner;
    [SerializeField] private GameObject startScreenRoot;

    private bool started = false;

    /// <summary>
    /// Called by the Start button. Starts Phase 1 exactly once.
    /// </summary>
    public void OnStartClicked()
    {
        if (started)
        {
            return;
        }
        started = true;

        if (startScreenRoot != null)
        {
            startScreenRoot.SetActive(false);
        }
        if (phase1AutoRunner != null)
        {
            phase1AutoRunner.StartRunning();
        }
    }

    /// <summary>
    /// Shows the start screen again and allows Phase 1 to be restarted.
    /// </summary>
    public void ResetForRestart()
    {
        started = false;

        if (startScreenRoot != null)
        {
            startScreenRoot.SetActive(true);
        }
    }
}
