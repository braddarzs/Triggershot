using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Move : MonoBehaviour
{
    public float moveSpeed = 6f;
    //public float sprintMultiplier = 1.7f;
    public float acceleration = 20f;

    public InputActionReference moveAction;
   // public InputActionReference sprintAction;
    Rigidbody rb;
    Vector2 moveInput;
    bool isSprinting; 

    private PlayerController playerController;
    [SerializeField] MovementSway movementSway;

    void Awake() => rb = GetComponent<Rigidbody>();

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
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
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        Vector3 inputDir = (forward * moveInput.y + right * moveInput.x).normalized;
        float speed = moveSpeed; // * (isSprinting ? sprintMultiplier : 1f);

        Vector3 targetVel = inputDir * speed;
        Vector3 currentXZ = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        Vector3 newXZ = Vector3.MoveTowards(currentXZ, targetVel, acceleration * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector3(newXZ.x, rb.linearVelocity.y, newXZ.z);
        rb.linearDamping = inputDir.magnitude > 0.1f ? 0f : 5f;
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }
}