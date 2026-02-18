using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_PlayerBuff", menuName = "Scriptable Objects/SO_PlayerBuff")]
public class SO_PlayerBuff : SO_Buff, IStats
{

    [Header("Jump stats")]

    public StatModifier<float> verticalJumpForce;
    public StatModifier<float> horizontalJumpForce;
    public StatModifier<float> verticalJumpSlideForce;
    public StatModifier<float> horizontalJumpSlideForce;

    [Header("Slide stats")]

    public StatModifier<float> slideForce;
    public StatModifier<float> slideSteerStrength;
    public StatModifier<float> slideMaxSpeed;

    [Header("Dash stats")]

    public StatModifier<float> dashCooldown;
    public StatModifier<float> dashStrength;

    [Header("Move stats")]

    public StatModifier<float> moveSpeed;

    [Header("Health stats")]

    public StatModifier<float> maxHealth;

    [Header("Knockback stats")]

    public StatModifier<float> smallKnockbackForce;
    public StatModifier<float> bigKnockbackForce;
}
