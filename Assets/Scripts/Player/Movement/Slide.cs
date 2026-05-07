using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Slide : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference slideAction;

    [Header("Slide Values")]
    public float slideCancelSpeed = 1.5f;
    public float slideSpeedRequired = 3f;
    public float slideCooldown = 2f;

    public MMF_Player startSlideFeedback;
    public MMF_Player endSlideFeedback;

    Rigidbody rb;
    private CameraFOVChanger cameraFOVChanger;
    private PlayerController playerController;
    private PlayerStatsHandler playerStatsHandler;
    private bool onCooldown;
    private bool pendingSlide;

    public float slideMaxSpeed = 12f;

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
        playerStatsHandler = GetComponent<PlayerStatsHandler>();
        cameraFOVChanger = GetComponent<CameraFOVChanger>();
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

        if (playerController.currentState == PlayerController.PlayerState.Sliding)
        {
            HandleSlideSteering();

            Vector3 horizontalVel2 = rb.linearVelocity;
            horizontalVel2.y = 0f;

            if (horizontalVel2.magnitude < slideCancelSpeed)
            {
                EndSlide();
            }
        }
    }

    private void HandleSlideSteering()
    {
        Vector3 velocity = rb.linearVelocity;

        Vector3 horizontalVel = velocity;
        horizontalVel.y = 0f;

        float speed = horizontalVel.magnitude;

        Vector3 targetDir = transform.forward;
        Vector3 currentDir = horizontalVel.normalized;

        Vector3 newDir = Vector3.Lerp(
            currentDir,
            targetDir,
            playerStatsHandler.FinalSlideSteer * Time.deltaTime
        ).normalized;

        Vector3 newHorizontal = newDir * Mathf.Min(speed, slideMaxSpeed);

        rb.linearVelocity = new Vector3(
            newHorizontal.x,
            velocity.y,
            newHorizontal.z
        );
    }

    private IEnumerator StartSlide()
    {
        yield return new WaitForFixedUpdate();
        startSlideFeedback.PlayFeedbacks();

        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;
        rb.linearVelocity += transform.forward * playerStatsHandler.FinalSlideForce;

        StartCoroutine(Cooldown());
        yield return new WaitForSeconds(0.1f);
        playerController.currentState = PlayerController.PlayerState.Sliding;
    }

    public void EndSlide()
    {
        pendingSlide = false;
        if (playerController.currentState == PlayerController.PlayerState.Sliding)
        {
            startSlideFeedback.StopFeedbacks();
            endSlideFeedback.PlayFeedbacks();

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
