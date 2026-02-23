using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Dash : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference moveAction;
    public InputActionReference dashAction;

    [Header("Dash Values")]

    [SerializeField] SO_MovementEventsChannel movementEventsChannel;
    public MMF_Player dashFeedback;

    private PlayerController playerController;
    private PlayerStatsHandler playerStatsHandler;
    private CameraFOVChanger cameraFOVChanger;
    private OverlayEffect overlayEffect;
    Rigidbody rb;
    Vector2 moveInput;
    private bool onCooldown;

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
        playerStatsHandler = GetComponent<PlayerStatsHandler>();
        cameraFOVChanger = GetComponent<CameraFOVChanger>();
        overlayEffect = GetComponent<OverlayEffect>();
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

        movementEventsChannel.OnDash?.Invoke(playerStatsHandler.FinalDashCooldown);
        dashFeedback.PlayFeedbacks();
        Vector3 localDir = (transform.right * moveInput.x) + (transform.forward * moveInput.y);
        Vector3 dashDir = localDir.normalized;
        rb.linearVelocity += dashDir * playerStatsHandler.FinalDashStrength;
        StartCoroutine(DashCooldown());

    }

    private IEnumerator DashCooldown()
    {
        onCooldown = true;
        yield return new WaitForSeconds(playerStatsHandler.FinalDashCooldown);
        onCooldown = false;
    }
}
