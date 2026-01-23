using UnityEngine;
using UnityEngine.InputSystem;

public class Look : MonoBehaviour
{
    public Transform cameraTransform;
    public float sensitivity = 2f;

    float yaw;
    float pitch;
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

    private void Update()
    {
        //if (playerController.currentState == PlayerController.PlayerState.Sliding) return;

        yaw += lookInput.x * sensitivity;
        pitch -= lookInput.y * sensitivity;
        pitch = Mathf.Clamp(pitch, -80f, 80f);

        transform.rotation = Quaternion.Euler(0, yaw, 0);
        if (cameraTransform)
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0, 0);
    }
}