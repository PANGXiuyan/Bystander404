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
    [SerializeField] private float hurdle1BaseSpeed = 2.6f;
    [SerializeField] private float hurdle2BaseSpeed = 2.4f;
    [SerializeField] private float hurdle3BaseSpeed = 2.9f;
    [SerializeField] private float rotatingBarBaseSpeed = 60f;

    [Header("Difficulty")]
    [Tooltip("Speed multiplier added per point of HarassmentPressure.")]
    [SerializeField] private float speedPerPressure = 0.10f;

    [Header("Visual Scaling")]
    [Tooltip("Size multiplier added per point of HarassmentPressure.")]
    [SerializeField] private float visualSizePerPressure = 0.06f;
    [Tooltip("Upper bound for the visual size multiplier.")]
    [SerializeField] private float visualSizeMaxMultiplier = 1.30f;

    private Transform hurdle1Visual;
    private Transform hurdle2Visual;
    private Transform hurdle3Visual;
    private Vector3 hurdle1BaseScale = Vector3.one;
    private Vector3 hurdle2BaseScale = Vector3.one;
    private Vector3 hurdle3BaseScale = Vector3.one;
    private bool baseScalesCaptured = false;

    private bool applied = false;

    private void Awake()
    {
        hurdle1Visual = hurdle1 != null ? hurdle1.transform.Find("Visual") : null;
        hurdle2Visual = hurdle2 != null ? hurdle2.transform.Find("Visual") : null;
        hurdle3Visual = hurdle3 != null ? hurdle3.transform.Find("Visual") : null;

        if (hurdle1Visual == null)
        {
            Debug.LogWarning("[Phase2Difficulty] Hurdle_1 Visual reference is missing.");
        }
        if (hurdle2Visual == null)
        {
            Debug.LogWarning("[Phase2Difficulty] Hurdle_2 Visual reference is missing.");
        }
        if (hurdle3Visual == null)
        {
            Debug.LogWarning("[Phase2Difficulty] Hurdle_3 Visual reference is missing.");
        }

        CaptureBaseScales();
    }

    private void CaptureBaseScales()
    {
        if (baseScalesCaptured)
        {
            return;
        }

        hurdle1BaseScale = hurdle1Visual != null ? hurdle1Visual.localScale : Vector3.one;
        hurdle2BaseScale = hurdle2Visual != null ? hurdle2Visual.localScale : Vector3.one;
        hurdle3BaseScale = hurdle3Visual != null ? hurdle3Visual.localScale : Vector3.one;
        baseScalesCaptured = true;
    }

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

        SetHurdleSpeed(hurdle1, hurdle1BaseSpeed, multiplier, "Hurdle_1");
        SetHurdleSpeed(hurdle2, hurdle2BaseSpeed, multiplier, "Hurdle_2");
        SetHurdleSpeed(hurdle3, hurdle3BaseSpeed, multiplier, "Hurdle_3");

        if (rotatingBar != null)
        {
            rotatingBar.rotationSpeed = rotatingBarBaseSpeed * multiplier;
        }
        else
        {
            Debug.LogWarning("[Phase2Difficulty] RotatingBar reference is missing.");
        }

        float sizeMultiplier = Mathf.Min(1f + visualSizePerPressure * pressure, visualSizeMaxMultiplier);
        SetVisualScale(hurdle1Visual, hurdle1BaseScale, sizeMultiplier, "Hurdle_1");
        SetVisualScale(hurdle2Visual, hurdle2BaseScale, sizeMultiplier, "Hurdle_2");
        SetVisualScale(hurdle3Visual, hurdle3BaseScale, sizeMultiplier, "Hurdle_3");

        Debug.Log("[Phase2Difficulty] pressure=" + pressure +
            " speedMultiplier=" + multiplier.ToString("F2") +
            " sizeMultiplier=" + sizeMultiplier.ToString("F2"));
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

    private void SetVisualScale(Transform visual, Vector3 baseScale, float multiplier, string label)
    {
        if (visual == null)
        {
            Debug.LogWarning("[Phase2Difficulty] " + label + " Visual reference is missing.");
            return;
        }

        visual.localScale = baseScale * multiplier;
    }
}
