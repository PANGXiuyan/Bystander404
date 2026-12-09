using UnityEngine;

/// <summary>
/// Drives the visual Animator of the player character from the CharacterController.
/// Keeps the run cycle in step with the actual ground speed and plays the jump clip
/// while the player is airborne, so Stage 1 auto-running and Stage 2 manual parkour
/// both show the same movement animation.
/// </summary>
[RequireComponent(typeof(CharacterController))]
[DefaultExecutionOrder(100)]
public class PlayerVisualAnimator : MonoBehaviour
{
    private const string SpeedMultiplierParameter = "SpeedMul";
    private const string GroundedParameter = "Grounded";
    private const string JumpParameter = "Jump";

    [Header("Animator")]
    [Tooltip("Animator that owns the Run / Jump states. Found in the children when left empty.")]
    [SerializeField] private Animator animator;

    [Header("Run cycle")]
    [Tooltip("Ground speed in units per second that plays the run cycle at its authored speed.")]
    [SerializeField] private float referenceSpeed = 4f;

    [Tooltip("Slowest run playback rate, used when the player creeps forward.")]
    [SerializeField] private float minSpeedMultiplier = 0.35f;

    [Tooltip("Fastest run playback rate, used when the player sprints.")]
    [SerializeField] private float maxSpeedMultiplier = 1.9f;

    [Tooltip("Ground speed below this value freezes the run cycle instead of playing it.")]
    [SerializeField] private float idleSpeedThreshold = 0.05f;

    [Header("Jump")]
    [Tooltip("Upward velocity that counts as the start of a jump.")]
    [SerializeField] private float jumpVelocityThreshold = 0.5f;

    private CharacterController controller;
    private Vector3 previousPosition;
    private bool wasGrounded;
    private bool jumpTriggered;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        previousPosition = transform.position;
        wasGrounded = true;
    }

    private void Update()
    {
        if (animator == null || !animator.isActiveAndEnabled)
        {
            return;
        }

        float groundSpeed = MeasureGroundSpeed();
        bool grounded = controller.isGrounded;

        UpdateRun(groundSpeed);
        UpdateJump(grounded);

        wasGrounded = grounded;
    }

    /// <summary>
    /// Horizontal speed in units per second, measured from the transform movement so it
    /// also works while Phase 1 moves the player instead of the manual controller.
    /// </summary>
    private float MeasureGroundSpeed()
    {
        Vector3 delta = transform.position - previousPosition;
        previousPosition = transform.position;
        delta.y = 0f;

        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0f)
        {
            return 0f;
        }

        return delta.magnitude / deltaTime;
    }

    private void UpdateRun(float groundSpeed)
    {
        if (groundSpeed < idleSpeedThreshold)
        {
            // Standing still: hold the current run pose instead of cycling the legs.
            animator.SetFloat(SpeedMultiplierParameter, 0f);
            return;
        }

        float multiplier = Mathf.Clamp(groundSpeed / Mathf.Max(referenceSpeed, 0.01f),
            minSpeedMultiplier, maxSpeedMultiplier);
        animator.SetFloat(SpeedMultiplierParameter, multiplier);
    }

    private void UpdateJump(bool grounded)
    {
        animator.SetBool(GroundedParameter, grounded);

        bool leavingGround = wasGrounded && !grounded && controller.velocity.y > jumpVelocityThreshold;
        bool risingInAir = !grounded && !jumpTriggered && controller.velocity.y > jumpVelocityThreshold;

        if ((leavingGround || risingInAir) && !jumpTriggered)
        {
            animator.SetTrigger(JumpParameter);
            jumpTriggered = true;
        }

        if (grounded)
        {
            jumpTriggered = false;
        }
    }
}
