using UnityEngine;

[CreateAssetMenu(fileName = "SO_GunStats", menuName = "Scriptable Objects/SO_GunStats")]
public class SO_GunStats : ScriptableObject
{
    [Header("Firing")]
    [Tooltip("How many bullets are fired per shot (e.g. shotgun pellets)")]
    [Min(1)] public int bulletsPerShot = 1;

    [Tooltip("Time between shots")]
    [Min(0f)] public float shotCooldown = 0.2f;

    [Tooltip("Can the weapon be held down to fire continuously")]
    public bool automatic;

    [Space(10)]
    [Header("Spread")]
    [Tooltip("Hip-fire spread (X = vertical, Y = horizontal)")]
    public Vector2 spread = Vector2.zero;

    [Tooltip("Spread when aiming down sights")]
    public Vector2 scopedSpread = Vector2.zero;

    [Space(10)]
    [Header("Recoil")]
    [Tooltip("Hip-fire recoil (X = vertical, Y = horizontal)")]
    public Vector2 recoil = Vector2.zero;

    [Tooltip("Recoil when aiming down sights")]
    public Vector2 scopedRecoil = Vector2.zero;

    [Space(10)]
    [Header("Magazine")]
    [Tooltip("Bullets per magazine")]
    [Min(1)] public int magazineSize = 30;

    [Tooltip("Time taken to reload")]
    [Min(0f)] public float reloadTime = 1f;

    [Space(10)]
    [Header("Audio")]
    public AudioClip shotSound;
    public AudioClip reloadSound;
    public AudioClip blankSound;
}
