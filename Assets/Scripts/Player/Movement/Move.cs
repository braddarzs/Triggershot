using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Move : MonoBehaviour
{
    //public float sprintMultiplier = 1.7f;
    public float acceleration = 20f;
    public float deceleration = 6f;

    public InputActionReference moveAction;
   // public InputActionReference sprintAction;
    Rigidbody rb;
    Vector2 moveInput;
    bool isSprinting; 

    private PlayerController playerController;
    public PlayerStatsHandler playerStatsHandler;
    [SerializeField] MovementSway movementSway;

    void Awake() => rb = GetComponent<Rigidbody>();

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
        playerStatsHandler = GetComponent<PlayerStatsHandler>();
    }

    private void OnEnable()
    {
        moveAction.action.performed += OnMove;
       // sprintAction.action.performed += OnSprint;
        moveAction.action.canceled += OnMove;
       // sprintAction.action.canceled += OnSprint;
        moveAction.action.Enable();
       // sprintAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.performed -= OnMove;
       // sprintAction.action.performed -= OnSprint;
        moveAction.action.canceled -= OnMove;
        //sprintAction.action.canceled -= OnSprint;
        moveAction.action.Disable();
      //  sprintAction.action.Disable();
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
        movementSway.SetMovementInput(moveInput);
    }

    public void OnSprint(InputAction.CallbackContext ctx)
        => isSprinting = ctx.ReadValueAsButton();

    private void FixedUpdate()
    {
        if (playerController.currentState == PlayerController.PlayerState.Sliding) return;

        Vector3 forwardDirection = transform.forward;
        Vector3 rightDirection = transform.right;
        Vector3 inputDirection = (forwardDirection * moveInput.y + rightDirection * moveInput.x).normalized;

        Vector3 currentVelocity = rb.linearVelocity;
        currentVelocity = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
        Vector3 desiredVelocity = inputDirection * playerStatsHandler.FinalMoveSpeed;
        Vector3 delta = desiredVelocity - currentVelocity;

        float currentAcceleration = inputDirection.magnitude > 0.01f ? acceleration : acceleration * 0.4f;
        Vector3 accelerationStep = Vector3.ClampMagnitude(delta,acceleration * Time.fixedDeltaTime);

        rb.linearVelocity += new Vector3(accelerationStep.x, 0f, accelerationStep.z);
        rb.linearDamping = 0f;
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }
}