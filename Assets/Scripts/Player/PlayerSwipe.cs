using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerSwipe : MonoBehaviour
{
    private const float LaneWidth = 3.4f;

    [SerializeField] private float laneChangeSpeed = 6f;
    [SerializeField] private float jumpForce = 6f;
    [SerializeField, Range(0.01f, 0.2f)] private float swipeThresholdRatio = 0.06f;
    [SerializeField] private GameObject visualPivot;

    private Rigidbody body;
    private InputAction pressAction;
    private Pointer activePointer;
    private Vector2 startPosition;
    private int targetLane;
    private bool gestureHandled;
    private bool isGround;
    private bool jumpRequested;
    private AudioManager audioManager;
    private GameManager gameManager;
    private Quaternion initialRotation;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        targetLane = Mathf.Clamp(Mathf.RoundToInt(body.position.x / LaneWidth), -1, 1);

        pressAction = new InputAction(
            type: InputActionType.Button,
            binding: "<Pointer>/press");

        pressAction.started += OnPress;
        pressAction.canceled += OnRelease;
        audioManager = FindAnyObjectByType<AudioManager>();
        gameManager = FindAnyObjectByType<GameManager>();
        initialRotation = visualPivot.transform.localRotation;
    }

    private void OnEnable() => pressAction.Enable();

    private void OnDisable()
    {
        activePointer = null;
        gestureHandled = true;
        jumpRequested = false;
        pressAction.Disable();
    }

    private void OnDestroy() => pressAction.Dispose();

    private void OnPress(InputAction.CallbackContext context)
    {
        if (activePointer != null) return;

        activePointer = context.control.device as Pointer;
        if (activePointer == null) return;

        startPosition = activePointer.position.ReadValue();
        gestureHandled = false;
    }

    private void OnRelease(InputAction.CallbackContext context)
    {
        if (activePointer == null || context.control.device != activePointer) return;

        if (!gestureHandled && gameManager.CurrentGameState != GameState.Play)
            TryHandleSwipe(activePointer.position.ReadValue() - startPosition);

        activePointer = null;
    }

    private void Update()
    {
        if(gameManager.CurrentGameState != GameState.Play) return;
        if (activePointer != null && !gestureHandled)
            TryHandleSwipe(activePointer.position.ReadValue() - startPosition);
    }

    private void FixedUpdate()
    {
        if (gameManager.CurrentGameState != GameState.Play) return;
        MoveToTargetLane();
        TryPerformJump();
    }

    private void TryHandleSwipe(Vector2 delta)
    {
        float threshold = Mathf.Min(Screen.width, Screen.height) * swipeThresholdRatio;
        float horizontal = Mathf.Abs(delta.x);
        float vertical = Mathf.Abs(delta.y);

        if (Mathf.Max(horizontal, vertical) < threshold) return;

        if (horizontal >= vertical)
            HandleLaneSwipe(delta.x);
        else if (delta.y > 0f)
            HandleJumpSwipe();

        gestureHandled = true;
    }

    private void HandleLaneSwipe(float swipeX)
    {
        audioManager.PlayMoveSfx();
        targetLane = Mathf.Clamp(targetLane + (int)Mathf.Sign(swipeX), -1, 1);
    }

    private void MoveToTargetLane()
    {
        Vector3 velocity = body.linearVelocity;
        float targetX = targetLane * LaneWidth;
        float distanceX = targetX - body.position.x;

        velocity.x = Mathf.Clamp(
            distanceX / Time.fixedDeltaTime,
            -laneChangeSpeed,
            laneChangeSpeed);

        body.linearVelocity = velocity;
    }

    private void HandleJumpSwipe()
    {
        if (isGround) jumpRequested = true;
    }

    private void TryPerformJump()
    {
        if (!jumpRequested) return;

        jumpRequested = false;
        if (!isGround) return;

        isGround = false;
        body.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        visualPivot.transform.localRotation = Quaternion.Euler(-22, 0, 0);
        audioManager.PlayJumpSfx();
    }

    public void SetGrounded(bool grounded)
    {
        isGround = grounded;
        if (grounded)
        {
            visualPivot.transform.localRotation = initialRotation;
        }
    }
}
