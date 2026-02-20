using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_PlayerStats", menuName = "Scriptable Objects/SO_PlayerStats")]
public class SO_PlayerStats : SO_Stats
{

    [Header("Jump stats")]

    public float verticalJumpForce;
    public float horizontalJumpForce;
    public float verticalJumpSlideForce;
    public float horizontalJumpSlideForce;

    [Header("Slide stats")]

    public float slideForce;
    public float slideSteerStrength;
    public float slideMaxSpeed;

    [Header("Dash stats")]

    public float dashCooldown;
    public float dashStrength;

    [Header("Move stats")]

    public float moveSpeed;

    [Header("Health stats")]

    public float maxHealth;

    [Header("Knockback stats")]

    public float smallKnockbackForce;
    public float bigKnockbackForce;
}
