using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Jump : MonoBehaviour
{
    public float jumpForce = 6.5f;

    Rigidbody rb;
    bool jumpQueued;
    public InputActionReference jumpAction;

    void Awake() => rb = GetComponent<Rigidbody>();

    private void OnEnable()
    {
        jumpAction.action.performed += OnJump;
        jumpAction.action.Enable();
    }

    private void OnDisable()
    {
        jumpAction.action.performed -= OnJump;
        jumpAction.action.Disable();
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && IsGrounded())
            jumpQueued = true;
    }

    private void Update()
    {
        if (jumpQueued)
        {
            Vector3 v = rb.linearVelocity;
            v.y = 0f;
            rb.linearVelocity = v;
            rb.linearVelocity += Vector3.up * jumpForce;
            jumpQueued = false;
        }
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }
}