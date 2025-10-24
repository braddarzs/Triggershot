using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunHandler : MonoBehaviour
{
    [Header("Gun Settings")]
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

    [Header("Gun Runtime Stats")]
    private bool isShotCooldown = false;
    public int shotsInMagazine = 0;

    [HideInInspector]
    public int damage;
    [HideInInspector]
    public float projectileSpeed;
    [HideInInspector]
    public int bulletsPerShot;
    [HideInInspector]
    public Vector2 spread;
    [HideInInspector]
    public int magazineSize;
    [HideInInspector]
    public float reloadTime;
    [HideInInspector]
    public float shotCooldown;
    [HideInInspector]
    public bool automatic;
    [HideInInspector]
    public bool useGravity = false;
    [HideInInspector]
    public float bulletGravity = 9.81f;

    private Coroutine autoFireRoutine;

    public enum GunState { Aiming, Idle, Reloading, Holstered }
    public GunState state = GunState.Idle;

    [Header("Bullet Simulation Settings")]
    [SerializeField] private float bulletLifetime = 5f;
    [SerializeField] private LayerMask hitMask = ~0;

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
        useGravity = gunStats.useGravity;
        bulletGravity = gunStats.gravityScale;
        shotsInMagazine = magazineSize;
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
    }

    private void OnAimStart(InputAction.CallbackContext ctx) => Aim(ctx, true);
    private void OnAimStop(InputAction.CallbackContext ctx) => Aim(ctx, false);

    private void Start()
    {
        reloadAction.action.Enable();
        fireAction.action.Enable();
    }

    private void OnFire(InputAction.CallbackContext ctx)
    {
        if (shotsInMagazine <= 0 && !isShotCooldown && state != GunState.Reloading)
        {
            Events.SoundEvents.PlaySound?.Invoke(gunStats.blankSound, gameObject, transform.position, true, 1f, 1f, 1f);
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
        if (ctx.phase != InputActionPhase.Started) return;
        if (autoFireRoutine != null) StopCoroutine(autoFireRoutine);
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
                Events.SoundEvents.PlaySound?.Invoke(gunStats.blankSound, gameObject, transform.position, true, 1f, 1f, 1f);
            }
            yield return new WaitForSeconds(0.01f);
        }
    }

    private void Shoot()
    {
        if (state == GunState.Holstered) return;
        StartCoroutine(ShotCooldown());

        for (int i = 0; i < bulletsPerShot; i++)
        { 

            Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
            Ray ray = mainCamera.ScreenPointToRay(screenCenter);
            Vector3 shootDirection = ray.direction;

            Vector3 targetPoint = ray.GetPoint(20f);

            shootDirection = (targetPoint - bulletOrigin.transform.position).normalized;

            shootDirection = ApplySpread(shootDirection);

            GameObject bullet = Instantiate(bulletPrefab, bulletOrigin.transform.position, Quaternion.LookRotation(shootDirection));

            if (gunStats.bulletTracerConfig != null)
            {
                gunStats.bulletTracerConfig.SetupTrail(bullet.GetComponent<TrailRenderer>());
            }
            else bullet.GetComponent<TrailRenderer>().enabled = false;

            StartCoroutine(SimulateBullet(bullet, shootDirection));
        }

        shotsInMagazine--;
        Events.PlayerEvents.UpdateBullets?.Invoke(shotsInMagazine, magazineSize);
        Events.SoundEvents.PlaySound?.Invoke(gunStats.shotSound, gameObject, transform.position, false, .4f, 1f, 1f);
    }

    private IEnumerator SimulateBullet(GameObject bullet, Vector3 direction)
    {
        Vector3 velocity = direction * projectileSpeed;
        Vector3 position = bullet.transform.position;

        float lifetime = bulletLifetime;

        while (lifetime > 0f)
        {
            float delta = Time.deltaTime;
            lifetime -= delta;

            if (useGravity)
                velocity += Vector3.down * bulletGravity * delta;

            Vector3 nextPos = position + velocity * delta;

            if (Physics.Raycast(position, (nextPos - position).normalized, out RaycastHit hit, Vector3.Distance(position, nextPos), hitMask, QueryTriggerInteraction.Ignore))
            {
                HandleBulletImpact(hit);
                Destroy(bullet);
                yield break;
            }

            bullet.transform.position = nextPos;
            bullet.transform.forward = velocity.normalized;
            position = nextPos;

            yield return null;
        }

        Destroy(bullet);
    }

    private Vector3 ApplySpread(Vector3 direction)
    {
        if (spread == Vector2.zero) return direction;

        float spreadX = Random.Range(-spread.x, spread.x);
        float spreadY = Random.Range(-spread.y, spread.y);
        Quaternion spreadRotation = Quaternion.Euler(spreadY, spreadX, 0);
        return spreadRotation * direction;
    }

    private void HandleBulletImpact(RaycastHit hit)
    {
        Vector3 hitPoint = hit.point;
        HealthComponent health = hit.transform.GetComponent<HealthComponent>();

        if (health)
        {
            Events.ParticleEvents.SpawnParticle?.Invoke(bloodParticles, hit.transform.gameObject, hitPoint, true, 2f);
            Events.SoundEvents.PlaySound?.Invoke(hitBulletSound, hit.transform.gameObject, hitPoint, true, 1f, 0.8f, 1f);
            health.ChangeHealth(-damage);
        }
        else
        {
            Events.SoundEvents.PlaySound?.Invoke(missBulletSound, hit.transform.gameObject, hitPoint, true, 1f, 0.8f, 1f);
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
        Events.SoundEvents.PlaySound?.Invoke(gunStats.reloadSound, gameObject, transform.position, true, 1f, 1f, 1f);
        yield return new WaitForSeconds(reloadTime);
        shotsInMagazine = magazineSize;
        Events.PlayerEvents.UpdateBullets?.Invoke(shotsInMagazine, magazineSize);
        state = GunState.Idle;
    }
}