using UnityEngine;
public enum StatModType
{
    Additive,
    Multiplicative,
    Set
}

[System.Serializable]
public class StatModifier<T>
{
    public T value;
    public StatModType type;
    public bool toChange = false;
}

[CreateAssetMenu(fileName = "SO_WeaponBuff", menuName = "Scriptable Objects/SO_WeaponBuff")]
public class SO_WeaponBuff : SO_Buff
{

    [Header("Bullet stats")]
    public StatModifier<float> critMultiplier;
    public StatModifier<float> critChance;
    public StatModifier<float> baseDamage;
    public StatModifier<float> projectileSpeed;
    public StatModifier<float> bulletLifetime;
    public StatModifier<float> bulletGravity;

    [Header("Gun stats")]
    public StatModifier<float> bulletsPerShot;
    public StatModifier<Vector2> spread;
    public StatModifier<Vector2> scopedSpread;
    public StatModifier<Vector2> recoil;
    public StatModifier<Vector2> scopedRecoil;
    public StatModifier<float> magazineSize;
    public StatModifier<float> reloadTime;
    public StatModifier<float> shotCooldown;

    [Header("Upgrade stats")]

    public StatModifier<float> explosionRange;
    public StatModifier<float> explosionDamage;

    public StatModifier<float> pierceMax;
    public StatModifier<float> splitMax;
    public StatModifier<float> splitAngle;

}
