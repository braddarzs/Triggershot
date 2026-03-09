using NUnit.Framework;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public bool isPassive;

    public enum PlayerState
    {
        Idle,
        Jumping,
        Sliding,
        Dashing
    }

    public bool grounded = false;
    public PlayerState currentState = PlayerState.Idle;

    private Vector3 sphereCenter;
    private float radius;
    [SerializeField] LayerMask groundMask;
    private CapsuleCollider capsule;

    [Header("References")]
    public Transform cameraTransform;
    Rigidbody rb;

    void Awake()
    {
        capsule = GetComponent<CapsuleCollider>();
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        //GameManager.Instance.playerController = this;
    }

    private void Update()
    {
        grounded = IsGrounded();

    }

    public bool IsGrounded()
    {
        radius = capsule.radius * 0.65f;
        float checkDistance = 0.03f;

        float bottom = (capsule.height / 2f) - radius;

        sphereCenter = transform.position + Vector3.down * (bottom + checkDistance);

        return Physics.CheckSphere(
            sphereCenter,
            radius,
            groundMask,
            QueryTriggerInteraction.Ignore
        );
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(sphereCenter, radius);
    }
}
