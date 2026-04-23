using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class Look : MonoBehaviour
{
    public Transform cameraTransform;
    public float sensitivity = 2f;


    float mousePitch;
    float mouseYaw;

    float recoilPitchTarget;
    float recoilYawTarget;
    float recoilPitchCurrent;
    float recoilYawCurrent;

    [SerializeField] float recoilFollowSpeed = 35f;
[   SerializeField] float recoilReturnSpeed = 20f;
    public bool isFiring;

    Vector2 lookInput;
    public InputActionReference lookAction;
    private PlayerController playerController;
    [SerializeField] MovementSway movementSway;

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        lookAction.action.performed += OnLook;
        lookAction.action.canceled += OnLook;
        lookAction.action.Enable();
    }

    private void OnDisable()
    {
        lookAction.action.performed -= OnLook;
        lookAction.action.canceled -= OnLook;
        lookAction.action.Disable();
    }

    public void OnLook(InputAction.CallbackContext ctx)
    {
        lookInput = ctx.ReadValue<Vector2>();
        movementSway.SetLookInput(lookInput);

    }

    public void AddRecoil(float pitchKick, float yawKick)
    {
        recoilPitchTarget += pitchKick;
        recoilYawTarget += yawKick;

        //recoilPitchTarget = Mathf.Clamp(recoilPitchTarget, -80f, 80f);
       // recoilYawTarget = Mathf.Clamp(recoilYawTarget, -30f, 30f);
    }

    private void LateUpdate()
    {
        float followSpeed = isFiring ? recoilFollowSpeed : recoilReturnSpeed;

        recoilPitchCurrent = Mathf.Lerp(
            recoilPitchCurrent,
            isFiring ? recoilPitchTarget : 0f,
            followSpeed * Time.unscaledDeltaTime
        );

        recoilYawCurrent = Mathf.Lerp(
            recoilYawCurrent,
            isFiring ? recoilYawTarget : 0f,
            followSpeed * Time.unscaledDeltaTime
        );

        if (!isFiring)
        {
            recoilPitchTarget = Mathf.Lerp(recoilPitchTarget, 0f, recoilReturnSpeed * Time.unscaledDeltaTime);
            recoilYawTarget = Mathf.Lerp(recoilYawTarget, 0f, recoilReturnSpeed * Time.unscaledDeltaTime);
        }
    }

    private void Update()
    {
        sensitivity = ES3.Load<float>("Sensitivity", 1f);
        

        mouseYaw += lookInput.x * sensitivity;
        mousePitch -= lookInput.y * sensitivity;

        mousePitch = Mathf.Clamp(mousePitch, -80f, 80f);

        float finalYaw = mouseYaw + recoilYawCurrent;
        transform.rotation = Quaternion.Euler(0f, finalYaw, 0f);

        if (!cameraTransform) return;

        float finalPitch = mousePitch + recoilPitchCurrent;
        finalPitch = Mathf.Clamp(finalPitch, -80f, 80f);
        cameraTransform.localRotation = Quaternion.Euler(finalPitch, 0f, 0f);

        cameraTransform.localRotation = Quaternion.Euler(finalPitch, 0f, 0f);

        if (!isFiring)
        {
            ResetRecoilWithoutMovingCamera();
        }
    }

    public void ResetRecoilWithoutMovingCamera()
    {
        mousePitch += recoilPitchCurrent;
        mouseYaw += recoilYawCurrent;

        mousePitch = Mathf.Clamp(mousePitch, -80f, 80f);

        recoilPitchCurrent = 0f;
        recoilYawCurrent = 0f;
        recoilPitchTarget = 0f;
        recoilYawTarget = 0f;
    }

}