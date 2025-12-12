using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static PlayerController;

public class WallJump : MonoBehaviour
{
    public float wallJumpHorizontalForce = 6.5f;
    public float wallJumpVerticalForce = 6.5f;
    public float wallJumpInputForce = 5f;
    public float wallJumpCheckRadius = 1f;

    public float wallJumpCooldown = 0.5f;
    private bool onCooldown = false;

    public LayerMask wallJumpMask;

    Vector2 moveDirection;

    Rigidbody rb;
    public InputActionReference jumpAction;
    public InputActionReference moveAction;
    private PlayerController playerController;

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
    }

    void Awake() => rb = GetComponent<Rigidbody>();

    private void OnEnable()
    {
        moveAction.action.performed += OnMove;
        moveAction.action.canceled += OnMove;

        jumpAction.action.performed += OnWallJump;
        jumpAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.performed -= OnMove;
        moveAction.action.canceled -= OnMove;

        jumpAction.action.performed -= OnWallJump;
        jumpAction.action.Disable();
    }
    public void OnMove(InputAction.CallbackContext ctx)
       => moveDirection = ctx.ReadValue<Vector2>();

    private void OnWallJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && !playerController.grounded && playerController.currentState == PlayerState.Jumping)
        {
            HandleWallJump();
        }
    }

    private void HandleWallJump()
    {
        if (onCooldown) return;

        Vector3 wallNormal = GetNearestWallNormal();
        if (wallNormal == Vector3.zero) return;
        wallNormal = wallNormal.normalized;

        if (moveDirection == Vector2.zero) return;

        StartCoroutine(WallJumpCooldown());

        Vector3 moveInputDirection = (transform.forward * moveDirection.y + transform.right * moveDirection.x).normalized;
        moveInputDirection.y = 0f;

        Vector3 inputAlongWall = Vector3.ProjectOnPlane(moveInputDirection, wallNormal);

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        Vector3 wallJumpDirection = wallNormal * wallJumpHorizontalForce + Vector3.up * wallJumpVerticalForce + moveInputDirection * wallJumpInputForce;

        rb.linearVelocity += wallJumpDirection;


    }

    private IEnumerator WallJumpCooldown()
    {
        onCooldown = true;
        yield return new WaitForSeconds(wallJumpCooldown);
        onCooldown = false;
    }

    private Vector3 GetNearestWallNormal()
    {
        Vector3 center = transform.position;

        Collider[] hits = Physics.OverlapSphere(center, wallJumpCheckRadius,wallJumpMask);

        foreach (Collider hit in hits)
        {
            Vector3 closest = hit.ClosestPoint(center);
            float distance = Vector3.Distance(center, closest);

            Vector3 normal = (center - closest).normalized;

            if (Vector3.Dot(normal, Vector3.up) < 0.3f)
            {
                return normal;
            }
        }

        return Vector3.zero;
    }


}
