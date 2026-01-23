using UnityEngine;

public class MovementSway : MonoBehaviour
{
    [Header("Camera Sway")]
    public float moveSwayAmount = 0.05f;
    public float moveSwaySmooth = 4f;

    [Header("Weapon Sway")]
    public float lookSwayAmount = 0.02f;
    public float lookSwaySmooth = 6f;
    public float cameraToWeaponSwayScale = 1.0f;

    [Header("Clamp Limits")]
    public Vector3 maxCameraOffset = new Vector3(0.1f, 0.1f, 0.05f);
    public Vector3 maxWeaponOffset = new Vector3(0.1f, 0.1f, 0.05f);

    [Header("References")]
    public Transform cameraTransform;
    public Transform weaponTransform;
    public GameObject weaponAnchor;

    private Vector3 cameraBasePos;
    private Vector3 weaponBasePos;
    private Vector3 targetOffsetCamera;
    private Vector3 currentOffsetCamera;
    private Vector3 targetOffsetWeapon;
    private Vector3 currentOffsetWeapon;
    private Vector2 lookInput;
    private Vector3 movementInput;

    void Start()
    {
        cameraBasePos = cameraTransform.localPosition;
        weaponBasePos = weaponTransform.localPosition;

        currentOffsetCamera = Vector3.zero;
        targetOffsetCamera = Vector3.zero;

        currentOffsetWeapon = Vector3.zero;
        targetOffsetWeapon = Vector3.zero;
    }

    public void SetMovementInput(Vector3 input) => movementInput = input;

    public void SetLookInput(Vector2 input) => lookInput = input;

    void LateUpdate()
    {
        if (weaponAnchor != null)
            weaponTransform = weaponAnchor.transform.GetChild(0);

        Vector3 moveOffset = new Vector3(movementInput.x * moveSwayAmount, -movementInput.y * moveSwayAmount, 0f);
        Vector3 lookOffset = new Vector3(-lookInput.y * lookSwayAmount, -lookInput.x * lookSwayAmount, 0f);

        targetOffsetCamera = moveOffset;
        targetOffsetCamera.x = Mathf.Clamp(targetOffsetCamera.x, -maxCameraOffset.x, maxCameraOffset.x);
        targetOffsetCamera.y = Mathf.Clamp(targetOffsetCamera.y, -maxCameraOffset.y, maxCameraOffset.y);
        targetOffsetCamera.z = Mathf.Clamp(targetOffsetCamera.z, -maxCameraOffset.z, maxCameraOffset.z);

        currentOffsetCamera = Vector3.Lerp(currentOffsetCamera, targetOffsetCamera, Time.deltaTime * moveSwaySmooth);
        cameraTransform.localPosition = cameraBasePos + currentOffsetCamera;



        targetOffsetWeapon = lookOffset + (currentOffsetCamera * cameraToWeaponSwayScale);
        targetOffsetWeapon.x = Mathf.Clamp(targetOffsetWeapon.x, -maxWeaponOffset.x, maxWeaponOffset.x);
        targetOffsetWeapon.y = Mathf.Clamp(targetOffsetWeapon.y, -maxWeaponOffset.y, maxWeaponOffset.y);
        targetOffsetWeapon.z = Mathf.Clamp(targetOffsetWeapon.z, -maxWeaponOffset.z, maxWeaponOffset.z);

        currentOffsetWeapon = Vector3.Lerp(currentOffsetWeapon, targetOffsetWeapon, Time.deltaTime * lookSwaySmooth);
        weaponTransform.localPosition = weaponBasePos + currentOffsetWeapon;
    }
}
