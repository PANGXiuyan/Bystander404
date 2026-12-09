using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Drives the Phase 1 auto-runner. The player runs forward automatically, stops
/// before each choice gate, and after the player presses A (left) or D (right),
/// moves through the selected door and returns to the centre of the runway.
/// </summary>
public class Phase1AutoRunner : MonoBehaviour
{
    private enum State { Running, Choosing, MovingToDoor, ReturningToCenter, Complete }

    [Header("Movement")]
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float approachDistance = 4f;
    [SerializeField] private float stopDistance = 2.5f;
    [SerializeField] private float passDistance = 2.5f;
    [SerializeField] private float lateralSpeed = 3f;

    [Header("Gravity")]
    [SerializeField] private float gravity = -20f;

    [Header("Doors")]
    [Tooltip("Horizontal x of the left/right door centres.")]
    [SerializeField] private float doorX = 1.95f;

    [Header("Target")]
    [Tooltip("The player to move. If left empty, the 'Player' object is used.")]
    [SerializeField] private Transform player;

    private CharacterController controller;
    private Phase1ChoiceUI ui;
    private ChoiceGate[] gates;
    private int gateIndex;
    private State state = State.Running;
    private bool started = false;
    private float verticalVelocity;
    private float targetDoorX;

    private const float GroundedVerticalVelocity = -2f;
    private const float StopEpsilon = 0.02f;

    /// <summary>
    /// True once Phase 1 has been fully completed (all five gates passed).
    /// </summary>
    public bool IsPhase1Complete
    {
        get { return state == State.Complete; }
    }

    private void Awake()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.Find("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        if (player != null)
        {
            controller = player.GetComponent<CharacterController>();

            // Phase 1 takes over from the manual controller; Phase 2 re-enables it.
            PlayerController manual = player.GetComponent<PlayerController>();
            if (manual != null)
            {
                manual.enabled = false;
            }
        }

        ui = GetComponent<Phase1ChoiceUI>();

        // Collect the gates in forward order.
        ChoiceGate[] found = FindObjectsByType<ChoiceGate>();
        System.Array.Sort(found, (a, b) => a.transform.position.z.CompareTo(b.transform.position.z));
        gates = found;
    }

    private void Update()
    {
        if (!started)
        {
            return;
        }

        if (controller == null || gates == null || gates.Length == 0)
        {
            return;
        }

        float xSpeed = 0f;
        float zSpeed = 0f;

        switch (state)
        {
            case State.Running:
                UpdateRunning(ref xSpeed, ref zSpeed);
                break;
            case State.Choosing:
                UpdateChoosing();
                break;
            case State.MovingToDoor:
                UpdateMovingToDoor(ref xSpeed, ref zSpeed);
                break;
            case State.ReturningToCenter:
                UpdateReturningToCenter(ref xSpeed, ref zSpeed);
                break;
            case State.Complete:
                break;
        }

        ApplyGravity();
        controller.Move(new Vector3(xSpeed, verticalVelocity, zSpeed) * Time.deltaTime);
    }

    /// <summary>
    /// Starts Phase 1 auto-running. Called by the Start screen.
    /// </summary>
    public void StartRunning()
    {
        started = true;
    }

    /// <summary>
    /// Resets Phase 1 so the player starts again from the first gate. Clears the
    /// gate index, state, started flag, vertical velocity and any door selection
    /// made in the previous round. Does not change the gate content or pressure.
    /// </summary>
    public void Restart()
    {
        gateIndex = 0;
        state = State.Running;
        started = false;
        verticalVelocity = 0f;
        targetDoorX = 0f;

        if (gates != null)
        {
            foreach (ChoiceGate gate in gates)
            {
                if (gate != null)
                {
                    gate.Reset();
                }
            }
        }
    }

    private void UpdateRunning(ref float xSpeed, ref float zSpeed)
    {
        ChoiceGate gate = gates[gateIndex];
        float stopZ = gate.transform.position.z - stopDistance;
        float distToStop = stopZ - player.position.z;

        // Slow down as the player approaches the stop point, but keep a small
        // minimum speed so the player always reaches it before stopping.
        zSpeed = distToStop > approachDistance
            ? runSpeed
            : Mathf.Max(0.5f, runSpeed * Mathf.Clamp01(distToStop / approachDistance));

        if (player.position.z >= stopZ - StopEpsilon)
        {
            player.position = new Vector3(player.position.x, player.position.y, stopZ);
            gate.CancelPending();
            state = State.Choosing;
            if (ui != null)
            {
                ui.ShowOptions(gate.gateIndex, gate.leftChoice, gate.rightChoice);
            }
        }
    }

    private void UpdateChoosing()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        ChoiceGate gate = gates[gateIndex];

        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            gate.ChooseLeft();
            targetDoorX = -doorX;
            BeginDoorMove();
        }
        else if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            gate.ChooseRight();
            targetDoorX = doorX;
            BeginDoorMove();
        }
    }

    private void BeginDoorMove()
    {
        if (ui != null)
        {
            ui.HideOptions();
        }
        state = State.MovingToDoor;
    }

    private void UpdateMovingToDoor(ref float xSpeed, ref float zSpeed)
    {
        ChoiceGate gate = gates[gateIndex];

        // If the player was respawned back before the gate, retry this gate.
        if (player.position.z < gate.transform.position.z - stopDistance - 1f)
        {
            gate.CancelPending();
            state = State.Running;
            return;
        }

        if (Mathf.Abs(player.position.x - targetDoorX) > StopEpsilon)
        {
            xSpeed = GetLateralSpeed(targetDoorX);
            return;
        }

        // At the door centre: move forward through the door.
        zSpeed = runSpeed;

        if (player.position.z >= gate.transform.position.z + passDistance)
        {
            // The player has fully passed through the door.
            if (!gate.IsResolved)
            {
                Debug.LogError("[Phase1AutoRunner] Gate " + gate.gateIndex +
                    " was not resolved after passing through it.");
            }
            else if (ui != null)
            {
                ui.ShowRecorded();
            }
            state = State.ReturningToCenter;
        }
    }

    private void UpdateReturningToCenter(ref float xSpeed, ref float zSpeed)
    {
        if (Mathf.Abs(player.position.x) > StopEpsilon)
        {
            xSpeed = GetLateralSpeed(0f);
            return;
        }

        player.position = new Vector3(0f, player.position.y, player.position.z);
        gateIndex++;

        if (gateIndex >= gates.Length)
        {
            state = State.Complete;
            if (ui != null)
            {
                ui.ShowComplete();
            }
        }
        else
        {
            state = State.Running;
        }
    }

    private float GetLateralSpeed(float targetX)
    {
        float remaining = targetX - player.position.x;
        float frameTime = Mathf.Max(Time.deltaTime, 0.0001f);
        return Mathf.Clamp(remaining / frameTime, -lateralSpeed, lateralSpeed);
    }

    private void ApplyGravity()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = GroundedVerticalVelocity;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
    }
}
