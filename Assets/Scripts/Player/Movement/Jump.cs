using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static PlayerController;

[RequireComponent(typeof(Rigidbody))]
public class Jump : MonoBehaviour
{
    public float jumpForce = 6.5f;

    Rigidbody rb;
    bool jumpQueued;
    public InputActionReference jumpAction;
    private PlayerController playerController;
    private bool jumpStarting;

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
    }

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
        if (ctx.performed && playerController.grounded && playerController.currentState == PlayerState.Idle )
            jumpQueued = true;
    }

    private void Update()
    {
        if (jumpQueued)
        {
            if(playerController.currentState == PlayerState.Idle)
            {
                StartCoroutine(JumpRoutine());
            }
        }

        if (playerController.currentState == PlayerState.Jumping && playerController.grounded && !jumpStarting)
        {
            playerController.currentState =  PlayerState.Idle;
        }
    }

    private IEnumerator JumpRoutine()
    {
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;
        rb.linearVelocity += Vector3.up * jumpForce;
        jumpQueued = false;

        jumpStarting = true;
        playerController.currentState = PlayerState.Jumping;
        yield return new WaitForSeconds(0.3f);
        jumpStarting = false;
    }
}