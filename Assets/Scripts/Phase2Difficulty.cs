using UnityEngine;

/// <summary>
/// Applies HarassmentPressure-based difficulty to the Phase 2 obstacles once,
/// when Phase 2 starts. Obstacle speeds are set from stored base speeds so the
/// difficulty never compounds.
/// </summary>
public class Phase2Difficulty : MonoBehaviour
{
    [Header("Obstacle References")]
    [SerializeField] private MovingObstacle hurdle1;
    [SerializeField] private MovingObstacle hurdle2;
    [SerializeField] private MovingObstacle hurdle3;
    [SerializeField] private RotatingObstacle rotatingBar;

    [Header("Base Speeds (must match the obstacle Inspector values)")]
    [SerializeField] private float hurdle1BaseSpeed = 2.0f;
    [SerializeField] private float hurdle2BaseSpeed = 1.8f;
    [SerializeField] private float hurdle3BaseSpeed = 2.2f;
    [SerializeField] private float rotatingBarBaseSpeed = 45f;

    [Header("Difficulty")]
    [Tooltip("Speed multiplier added per point of HarassmentPressure.")]
    [SerializeField] private float speedPerPressure = 0.10f;

    [Tooltip("Separate speed multiplier for Hurdle_3 (shorter, faster sweep).")]
    [SerializeField] private float hurdle3SpeedPerPressure = 0.08f;

    private bool applied = false;

    /// <summary>
    /// Applies the difficulty once based on the accumulated HarassmentPressure.
    /// </summary>
    public void ApplyDifficulty()
    {
        if (applied)
        {
            return;
        }
        applied = true;

        float pressure = ChoiceRecorder.Instance != null
            ? ChoiceRecorder.Instance.GetHarassmentPressure()
            : 0f;
        float multiplier = 1f + speedPerPressure * pressure;
        float hurdle3Multiplier = 1f + hurdle3SpeedPerPressure * pressure;

        SetHurdleSpeed(hurdle1, hurdle1BaseSpeed, multiplier, "Hurdle_1");
        SetHurdleSpeed(hurdle2, hurdle2BaseSpeed, multiplier, "Hurdle_2");
        SetHurdleSpeed(hurdle3, hurdle3BaseSpeed, hurdle3Multiplier, "Hurdle_3");

        if (rotatingBar != null)
        {
            rotatingBar.rotationSpeed = rotatingBarBaseSpeed * multiplier;
        }
        else
        {
            Debug.LogWarning("[Phase2Difficulty] RotatingBar reference is missing.");
        }

        Debug.Log("[Phase2Difficulty] pressure=" + pressure + " multiplier=" + multiplier.ToString("F2"));
    }

    /// <summary>
    /// Allows difficulty to be applied again for a new round, using the
    /// re-accumulated HarassmentPressure and the unchanged base speeds.
    /// </summary>
    public void ResetForNewRound()
    {
        applied = false;
    }

    private void SetHurdleSpeed(MovingObstacle hurdle, float baseSpeed, float multiplier, string label)
    {
        if (hurdle != null)
        {
            hurdle.speed = baseSpeed * multiplier;
        }
        else
        {
            Debug.LogWarning("[Phase2Difficulty] " + label + " reference is missing.");
        }
    }
}
