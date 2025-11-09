using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Dash : MonoBehaviour
{

    public InputActionReference moveAction;
    public InputActionReference dashAction;
    private PlayerController playerController;
    private CameraFOVChanger cameraFOVChanger;
    Rigidbody rb;
    Vector2 moveInput;
    [SerializeField] float dashCooldown;
    private bool onCooldown;

    [SerializeField] float dashStrength = 1.0f;
    private void Start()
    {
        playerController = GetComponent<PlayerController>();
        cameraFOVChanger = GetComponent<CameraFOVChanger>();
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        moveAction.action.performed += OnMove;
        moveAction.action.canceled += OnMove;
        dashAction.action.performed += OnDash;
        dashAction.action.canceled += OnDash;
        moveAction.action.Enable();
        dashAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.performed -= OnMove;
        moveAction.action.canceled -= OnMove;

        dashAction.action.performed -= OnDash;
        dashAction.action.canceled -= OnDash;
        moveAction.action.Disable();
        dashAction.action.Disable();
    }

    public void OnMove(InputAction.CallbackContext ctx)
         => moveInput = ctx.ReadValue<Vector2>();


    private void OnDash(InputAction.CallbackContext ctx)
    {
        if (onCooldown || playerController.currentState == PlayerController.PlayerState.Sliding) return;

        cameraFOVChanger.WholeFOVPulse(75f, 0.2f,0.1f,0.2f);
        Vector3 localDir = (transform.right * moveInput.x) + (transform.forward * moveInput.y);
        Vector3 dashDir = localDir.normalized;
        rb.linearVelocity += dashDir * dashStrength;
        StartCoroutine(DashCooldown());

    }

    private IEnumerator DashCooldown()
    {
        onCooldown = true;
        yield return new WaitForSeconds(dashCooldown);
        onCooldown = false;
    }
}
