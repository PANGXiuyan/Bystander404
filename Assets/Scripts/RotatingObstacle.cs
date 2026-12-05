using UnityEngine;

/// <summary>
/// Continuously rotates an obstacle around the configured local axis.
/// Used for the horizontal sweeper bar in Phase 2.
/// </summary>
public class RotatingObstacle : MonoBehaviour
{
    [Tooltip("Degrees per second of continuous rotation.")]
    [SerializeField] private float rotationSpeed = 45f;

    [Tooltip("Local axis to rotate around (defaults to the vertical Y axis).")]
    [SerializeField] private Vector3 rotationAxis = Vector3.up;

    private void Update()
    {
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime, Space.Self);
    }
}
