using UnityEngine;

/// <summary>
/// Moves an obstacle back and forth along one world axis using a deterministic
/// PingPong cycle. The movement restarts from the configured phase whenever the
/// obstacle is enabled.
/// </summary>
public class MovingObstacle : MonoBehaviour
{
    public enum Axis { X, Z }

    [Header("Movement")]
    [Tooltip("World axis the obstacle moves along.")]
    public Axis axis = Axis.X;

    [Tooltip("Minimum position along the movement axis.")]
    public float min = -2f;

    [Tooltip("Maximum position along the movement axis.")]
    public float max = 2f;

    [Tooltip("Travel speed in units per second along the movement axis.")]
    public float speed = 1.5f;

    [Tooltip("Initial phase from 0 (min) to 1 (max). 0.5 starts at the midpoint.")]
    [Range(0f, 1f)]
    public float phaseOffset = 0.5f;

    private float startTime;

    private void OnEnable()
    {
        // Restart the cycle whenever the obstacle is enabled.
        startTime = Time.time;
    }

    private void Update()
    {
        float length = max - min;
        float localTime = Time.time - startTime;
        float cycleDistance = Mathf.PingPong(localTime * speed + phaseOffset * length, length);
        float axisValue = min + cycleDistance;

        Vector3 position = transform.position;
        if (axis == Axis.X)
        {
            position.x = axisValue;
        }
        else
        {
            position.z = axisValue;
        }
        transform.position = position;
    }
}
