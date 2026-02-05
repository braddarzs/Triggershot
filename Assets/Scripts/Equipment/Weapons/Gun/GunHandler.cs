using MoreMountains.Feedbacks;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunHandler : MonoBehaviour
{
    [Header("Gun Settings")]
    public SO_GunStats gunStats;

    [Header("Actions")]
    public InputActionReference fireAction;
    public InputActionReference reloadAction;
    public InputActionReference AimAction;

    [Header("References")]
    public GameObject gun;
    public GameObject bulletOrigin;
    [SerializeField] Camera mainCamera;
    [SerializeField] Animator animator;
    private Look look;

    [Header("Bullet")]
    [SerializeField] BulletHandler bulletHandler;

    [Header("Gun Runtime Stats")]
    private bool isShotCooldown = false;
    public int shotsInMagazine = 0;

    private float minAimCollisionDistance = 10f;
    private float maxAimCollisionDistance = 100f;


    [Header("Feedback")]
    public MMF_Player shootFeedback;
    public MMF_Player reloadFeedback;

    [Header("Gun Stats")]
    public int damage;
    public int bulletsPerShot;
    public Vector2 spread;
    public Vector2 scopedSpread;
    public Vector2 recoil;
    public Vector2 scopedRecoil;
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
        look = transform.root.GetComponent<Look>();

        damage = gunStats.damage;
        bulletsPerShot = gunStats.bulletsPerShot;
        spread = gunStats.Spread;
        scopedSpread = gunStats.scopedSpread;
        recoil = gunStats.recoil;
        scopedRecoil = gunStats.scopedRecoil;
        magazineSize = gunStats.magazineSize;
        reloadTime = gunStats.reloadTime;
        shotCooldown = gunStats.shotCooldown;
        automatic = gunStats.automatic;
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
        if (!isShotCooldown && shotsInMagazine > 0 && state != GunState.Reloading)
        {
            animator.SetTrigger("ShootOnce");
            Shoot();
        }
        else if (!isShotCooldown && shotsInMagazine <= 0 && state != GunState.Reloading)
        {
            StartCoroutine(ShotCooldown());
        }
    }

    private void OnReload(InputAction.CallbackContext ctx)
    {
        if (shotsInMagazine >= magazineSize || state != GunState.Idle) return;
        animator.SetTrigger("Reload");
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
            Camera.main.fieldOfView = 75;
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
        {
            look.isFiring = false;
            animator.SetBool("Shooting", false);
            StopCoroutine(autoFireRoutine);
        }
    }

    private IEnumerator AutoFire()
    {
        look.isFiring = true;
        animator.SetBool("Shooting", true);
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

    void ApplyRecoil()
    {
        Vector2 kick = (state == GunState.Aiming) ? scopedRecoil : recoil;

        look.AddRecoil(-kick.x,UnityEngine.Random.Range(-kick.y, kick.y));
    }

    private void Shoot()
    {
        
        if (state == GunState.Holstered) return;
        StartCoroutine(ShotCooldown());

        shootFeedback.PlayFeedbacks();

        ApplyRecoil();

        for (int i = 0; i < bulletsPerShot; i++)
        {

            Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
            
            
            Ray ray = mainCamera.ScreenPointToRay(screenCenter);
            Vector3 shootDirection = ray.direction;

            Vector3 aimPoint;
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
            {
                aimPoint = hit.point;
                float distanceFromCamera = Vector3.Distance(mainCamera.transform.position, aimPoint);

                if (distanceFromCamera < minAimCollisionDistance)
                {
                    aimPoint = ray.GetPoint(maxAimCollisionDistance);
                }

            }
            else aimPoint = ray.GetPoint(maxAimCollisionDistance);

            shootDirection = (aimPoint - bulletOrigin.transform.position).normalized;
            shootDirection = (state == GunState.Aiming) ? ApplySpread(shootDirection, scopedSpread) : ApplySpread(shootDirection, spread);

            GameObject bullet = bulletHandler.SetupBullet(bulletOrigin.transform,shootDirection,true);

            StartCoroutine(bulletHandler.SimulateBullet(bullet, shootDirection));
        }

        shotsInMagazine--;
        Events.PlayerEvents.UpdateBullets?.Invoke(shotsInMagazine, magazineSize);
        Events.SoundEvents.PlaySound?.Invoke(gunStats.shotSound, gameObject, transform.position, false, .4f, 1f, 1f);
    }


    private Vector3 ApplySpread(Vector3 direction, Vector2 spread)
    {
        if (spread == Vector2.zero) return direction;

        float spreadX = UnityEngine.Random.Range(-spread.x, spread.x);
        float spreadY = UnityEngine.Random.Range(-spread.y, spread.y);
        Quaternion spreadRotation = Quaternion.Euler(spreadY, spreadX, 0);
        return spreadRotation * direction;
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

        reloadFeedback.PlayFeedbacks();

        yield return new WaitForSeconds(reloadTime);
        shotsInMagazine = magazineSize;
        Events.PlayerEvents.UpdateBullets?.Invoke(shotsInMagazine, magazineSize);
        state = GunState.Idle;
    }

    /*
    private void LateUpdate()
    {
        // Smooth towards target recoil
        currentRecoil = Vector2.Lerp(
            currentRecoil,
            targetRecoil,
            recoilSnapSpeed * Time.deltaTime
        );


        // Apply ONLY the delta
        mainCamera.transform.localRotation *=
            Quaternion.Euler(-currentRecoil.x, currentRecoil.y, 0f);

    }
    */
}