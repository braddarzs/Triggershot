using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Slide : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference slideAction;

    [Header("Slide Values")]
    [SerializeField] float slideForce = 10f;
    [SerializeField] float slideCancelSpeed = 1.5f;
    [SerializeField] float slideSpeedRequired = 3f;
    [SerializeField] float slideCooldown = 2f;

    [Header("Visual")]
    [SerializeField] GameObject slideOverlay;

    Rigidbody rb;
    private CameraFOVChanger cameraFOVChanger;
    private OverlayEffect overlayEffect;
    private PlayerController playerController;
    private bool onCooldown;
    private bool pendingSlide;
    private GameObject currentSlideOverlay;

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
        cameraFOVChanger = GetComponent<CameraFOVChanger>();
        overlayEffect = GetComponent<OverlayEffect>();
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        slideAction.action.started += StartSlide;
        slideAction.action.canceled += ctx => EndSlide();
        slideAction.action.Enable();
    }

    private void OnDisable()
    {
        slideAction.action.started -= StartSlide;
        slideAction.action.canceled -= ctx => EndSlide();
        slideAction.action.Disable();
    }

    private void StartSlide(InputAction.CallbackContext ctx)
    {
        if (playerController.currentState == PlayerController.PlayerState.Sliding || playerController.currentState == PlayerController.PlayerState.Dashing ||  onCooldown)
            return;

        Vector3 horizontalVel = rb.linearVelocity;
        horizontalVel.y = 0f;

        if (playerController.grounded && horizontalVel.magnitude >= slideSpeedRequired)
        {
            StartCoroutine(StartSlide());
        }
        else if (!playerController.grounded)
        {
            pendingSlide = true;
        }
    }

    private void Update()
    {
        if (pendingSlide && playerController.grounded)
        {
            Vector3 horizontalVel = rb.linearVelocity;
            horizontalVel.y = 0f;

            if (horizontalVel.magnitude >= slideSpeedRequired)
            {
                pendingSlide = false;
                StartCoroutine(StartSlide());
            }
        }

        if (playerController.currentState != PlayerController.PlayerState.Sliding) return;

        Vector3 horizontalVel2 = rb.linearVelocity;
        horizontalVel2.y = 0f;

        if (horizontalVel2.magnitude < slideCancelSpeed)
        {
            EndSlide();
        }
    }

    private IEnumerator StartSlide()
    {
        yield return new WaitForFixedUpdate();

        cameraFOVChanger.BeginFOVPulse(105f, 0.3f);
        currentSlideOverlay = overlayEffect.BeginOverlayPulse(slideOverlay, 0.3f);

        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;
        rb.linearVelocity += transform.forward * slideForce;

        StartCoroutine(Cooldown());
        yield return new WaitForSeconds(0.1f);
        playerController.currentState = PlayerController.PlayerState.Sliding;
    }

    private void EndSlide()
    {
        pendingSlide = false;
        if (playerController.currentState == PlayerController.PlayerState.Sliding)
        {
            cameraFOVChanger.EndFOVPulse(0.3f);
            overlayEffect.EndOverlayPulse(currentSlideOverlay, 0.3f);

            playerController.currentState = PlayerController.PlayerState.Idle;
        }
    }

    private IEnumerator Cooldown()
    {
        onCooldown = true;
        yield return new WaitForSeconds(slideCooldown);
        onCooldown = false;
    }
}
