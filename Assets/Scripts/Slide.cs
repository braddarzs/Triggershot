using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Slide : MonoBehaviour
{
    [SerializeField] float slideForce = 10f;
    [SerializeField] float slideCancelSpeed = 1.5f;
    [SerializeField] float slideSpeedRequired = 3f;
    [SerializeField] float slideCooldown = 2f;
    Rigidbody rb;
    public InputActionReference slideAction;
    private PlayerController playerController;
    private bool onCooldown;

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
    }

    void Awake() => rb = GetComponent<Rigidbody>();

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
        if (!playerController.grounded || playerController.currentState == PlayerController.PlayerState.Sliding || onCooldown) return;

        Vector3 horizontalVel = rb.linearVelocity;
        horizontalVel.y = 0f;

        if (horizontalVel.magnitude >= slideSpeedRequired)
        {
            StartCoroutine(SlideRoutine());
        }
    }
    private void EndSlide()
    {
        if(playerController.currentState == PlayerController.PlayerState.Sliding)
        {
            playerController.currentState = PlayerController.PlayerState.Idle;
        }
    }


    private void Update()
    {
        if (playerController.currentState != PlayerController.PlayerState.Sliding) return;

        Vector3 horizontalVel = rb.linearVelocity;
        horizontalVel.y = 0f;

        if (horizontalVel.magnitude < slideCancelSpeed)
        {
            EndSlide();
        }
    }

    private IEnumerator SlideRoutine()
    {
        yield return new WaitForFixedUpdate();

        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;
        rb.linearVelocity += transform.forward * slideForce;

        StartCoroutine(Cooldown());
        yield return new WaitForSeconds(0.1f);
        playerController.currentState = PlayerController.PlayerState.Sliding;
    }

    private IEnumerator Cooldown()
    {
        onCooldown = true;
        yield return new WaitForSeconds(slideCooldown);
        onCooldown = false;
    }
}
