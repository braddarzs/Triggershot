using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunHandler : MonoBehaviour
{
    public SO_GunStats gunStats;
    public InputActionReference fireAction;
    public InputActionReference reloadAction;
    public InputActionReference AimAction;
    public GameObject gun;
    public GameObject bulletOrigin;
    public GameObject bulletPrefab;
    [SerializeField] Camera mainCamera;
    [SerializeField] GameObject bloodParticles;
    [SerializeField] AudioClip missBulletSound;
    [SerializeField] AudioClip hitBulletSound;

    private bool isShotCooldown = false;
    private int shotsInMagazine = 0;

    public int damage;
    public float projectileSpeed;
    public int bulletsPerShot;
    public Vector2 spread;
    public int magazineSize;
    public float reloadTime;
    public float shotCooldown;
    public bool automatic;

    private Coroutine autoFireRoutine;

    public enum GunState { Aiming, Idle, Reloading, Holstered }
    public GunState state = GunState.Idle;

    private void Awake()
    {
        mainCamera = Camera.main;

        damage = gunStats.damage;
        projectileSpeed = gunStats.projectileSpeed;
        bulletsPerShot = gunStats.bulletsPerShot;
        spread = gunStats.Spread;
        magazineSize = gunStats.magazineSize;
        reloadTime = gunStats.reloadTime;
        shotCooldown = gunStats.shotCooldown;
        automatic = gunStats.automatic;

        shotsInMagazine = magazineSize;
        Events.PlayerEvents.UpdateBullets?.Invoke(shotsInMagazine);
    }

    private void OnEnable()
    {
        if (automatic)
        {
            fireAction.action.started += StartAutoFire;
            fireAction.action.canceled += StopAutoFire;
        }
        else
        {
            fireAction.action.performed += OnFire;
        }
        fireAction.action.Enable();

        reloadAction.action.performed += OnReload;
        reloadAction.action.Enable();

        AimAction.action.started += OnAimStart;
        AimAction.action.canceled += OnAimStop;

        Events.PlayerEvents.GetMagazineSize += GetMagSize;

    }

    private void OnDisable()
    {
        if (automatic)
        {
            fireAction.action.started -= StartAutoFire;
            fireAction.action.canceled -= StopAutoFire;
        }
        else
        {
            fireAction.action.performed -= OnFire;
        }
        fireAction.action.Disable();

        reloadAction.action.performed -= OnReload;
        reloadAction.action.Disable();

        AimAction.action.started -= OnAimStart;
        AimAction.action.canceled -= OnAimStop;

        Events.PlayerEvents.GetMagazineSize -= GetMagSize;
    }

    private void OnAimStart(InputAction.CallbackContext ctx) => Aim(ctx, true);
    private void OnAimStop(InputAction.CallbackContext ctx) => Aim(ctx, false);

    private int GetMagSize() => magazineSize;


    private void Start()
    {
        reloadAction.action.Enable();
        fireAction.action.Enable();
    }

    private void OnFire(InputAction.CallbackContext ctx)
    {
        if (shotsInMagazine <= 0 && !isShotCooldown && state != GunState.Reloading)
        {
            Events.SoundEvents.PlaySound?.Invoke(gunStats.blankSound, gameObject,gameObject.transform.position, true, 1f, 1f, 1f);
            StartCoroutine(ShotCooldown());
        }

        if (!isShotCooldown && shotsInMagazine > 0 && state != GunState.Reloading)
            Shoot();
    }

    private void OnReload(InputAction.CallbackContext ctx)
    {
        if (shotsInMagazine >= magazineSize || state != GunState.Idle) return;
        StartCoroutine(Reload());
    }

    private void Aim(InputAction.CallbackContext ctx, bool aimState)
    {
        if (state != GunState.Idle && aimState == true || state == GunState.Holstered) return;

        if (!aimState)
        {
            Camera.main.fieldOfView = 90;
            state = GunState.Idle;
        }
        else
        {
            state = GunState.Aiming;
            Camera.main.fieldOfView = 60;
        }
    }

    private void StartAutoFire(InputAction.CallbackContext ctx)
    {
        if (state == GunState.Holstered) return;
        autoFireRoutine = StartCoroutine(AutoFire());
    }

    private void StopAutoFire(InputAction.CallbackContext ctx)
    {
        if (state == GunState.Holstered) return;
        if (autoFireRoutine != null)
            StopCoroutine(autoFireRoutine);
    }

    private IEnumerator AutoFire()
    {
        while (state != GunState.Holstered)
        {
            if (!isShotCooldown && shotsInMagazine > 0 && state != GunState.Reloading)
            {
                Shoot();
            }
            else if (!isShotCooldown && shotsInMagazine <= 0 && state != GunState.Reloading)
            {
                //Events.SoundEvents.PlaySound?.Invoke(gunStats.blankSound, gameObject, true, 1f, 1f, 1f);
            }
            yield return new WaitForSeconds(0.01f);
        }
    }

    private void Shoot()
    {
        if (state == GunState.Holstered) return;
        StartCoroutine(ShotCooldown());

        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        Ray ray = mainCamera.ScreenPointToRay(screenCenter);
        Vector3 targetPoint;
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity))
            targetPoint = hit.point;
        else
            targetPoint = ray.GetPoint(1000f);

        GameObject bullet = Instantiate(bulletPrefab, bulletOrigin.transform.position, Quaternion.identity);
        Vector3 shootDirection = (ray.GetPoint(1000f) - bulletOrigin.transform.position).normalized;
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.linearVelocity = shootDirection * projectileSpeed;
        Events.SoundEvents.PlaySound?.Invoke(gunStats.shotSound, gameObject, gameObject.transform.position, false, .4f, 1f, 1f);

        if (hit.transform)
        {
            HealthComponent health = hit.transform.GetComponent<HealthComponent>();
            if (health)
            {
                Events.ParticleEvents.SpawnParticle?.Invoke(bloodParticles, hit.transform.gameObject, targetPoint, true, 2f);
                Events.SoundEvents.PlaySound.Invoke(hitBulletSound, hit.transform.gameObject,targetPoint, true, 1f, 0.8f, 1f);
                health.ChangeHealth(-damage);
            }
            else
            {
                Events.SoundEvents.PlaySound.Invoke(missBulletSound, hit.transform.gameObject,targetPoint, true, 1f, 0.8f, 1f);
            }
            shotsInMagazine--;
            Events.PlayerEvents.UpdateBullets?.Invoke(shotsInMagazine);
        }
    }

    private IEnumerator ShotCooldown()
    {
        isShotCooldown = true;
        yield return new WaitForSeconds(shotCooldown);
        isShotCooldown = false;
    }

    private IEnumerator Reload()
    {
        if (state == GunState.Holstered) yield break;
        state = GunState.Reloading;
        Events.SoundEvents.PlaySound?.Invoke(gunStats.reloadSound, gameObject,gameObject.transform.position, true, 1f, 1f, 1f);
        yield return new WaitForSeconds(reloadTime);
        shotsInMagazine = magazineSize;
        Events.PlayerEvents.UpdateBullets?.Invoke(shotsInMagazine);
        state = GunState.Idle;
    }
}
