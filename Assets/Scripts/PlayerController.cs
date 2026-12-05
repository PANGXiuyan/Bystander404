using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Basic third-person player movement using a CharacterController.
/// Handles four-directional movement on the ground and jumping.
/// Reads keyboard input directly through the new Input System.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Horizontal movement speed in units per second.")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Jump")]
    [Tooltip("Upward speed applied when the player jumps.")]
    [SerializeField] private float jumpForce = 6f;

    [Header("Gravity")]
    [Tooltip("Downward acceleration applied every frame.")]
    [SerializeField] private float gravity = -20f;

    // Small downward velocity used to keep the player on the ground.
    private const float GroundedVerticalVelocity = -2f;

    private CharacterController controller;
    private Vector3 verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        // Do nothing when no keyboard is connected.
        if (Keyboard.current == null)
        {
            return;
        }

        Vector3 moveDirection = ReadMovementInput();
        ApplyGravity();
        HandleJump();

        // Combine horizontal movement with the current vertical velocity.
        Vector3 motion = moveDirection * moveSpeed;
        motion.y = verticalVelocity.y;
        controller.Move(motion * Time.deltaTime);
    }

    /// <summary>
    /// Builds a horizontal movement direction from the WASD keys.
    /// </summary>
    private Vector3 ReadMovementInput()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.dKey.isPressed) horizontal += 1f;
        if (Keyboard.current.aKey.isPressed) horizontal -= 1f;
        if (Keyboard.current.wKey.isPressed) vertical += 1f;
        if (Keyboard.current.sKey.isPressed) vertical -= 1f;

        Vector3 direction = new Vector3(horizontal, 0f, vertical);

        // Keep diagonal movement at the same speed as straight movement.
        if (direction.magnitude > 1f)
        {
            direction.Normalize();
        }

        return direction;
    }

    /// <summary>
    /// Applies gravity while grounded or in the air.
    /// </summary>
    private void ApplyGravity()
    {
        if (controller.isGrounded && verticalVelocity.y < 0f)
        {
            // Stick to the ground instead of accumulating downward speed.
            verticalVelocity.y = GroundedVerticalVelocity;
        }
        else
        {
            verticalVelocity.y += gravity * Time.deltaTime;
        }
    }

    /// <summary>
    /// Starts a jump when the player is grounded and Space is pressed this frame.
    /// </summary>
    private void HandleJump()
    {
        if (controller.isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            verticalVelocity.y = jumpForce;
        }
    }

    /// <summary>
    /// Resets the accumulated vertical velocity to zero.
    /// Called when the player respawns so they do not keep falling after being moved.
    /// </summary>
    public void ResetVerticalVelocity()
    {
        verticalVelocity = Vector3.zero;
    }
}
