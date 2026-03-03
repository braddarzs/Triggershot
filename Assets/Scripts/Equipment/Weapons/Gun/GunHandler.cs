using MoreMountains.Feedbacks;
using System;
using System.Collections;
using Unity.VisualScripting;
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
    [SerializeField] SO_Crosshair crosshair;
    private Look look;

    [Header("Bullet")]
    [SerializeField] LayerMask shotRaycastMask;
    [SerializeField] BulletHandler bulletHandler;
    [SerializeField] WeaponHandler WeaponHandler;

    [Header("Gun Runtime Stats")]
    private bool isShotCooldown = false;
    public int shotsInMagazine = 0;

    private float minAimCollisionDistance = 3f;
    private float maxAimCollisionDistance = 100f;

    public Action OnFired;
    public SO_WeaponEventsChannel weaponEvents;

    [Header("Feedback")]
    public MMF_Player shootFeedback;
    public MMF_Player reloadFeedback;

    [Header("Gun Stats")]

    private Coroutine autoFireRoutine;


    public enum GunState { Aiming, Idle, Reloading, Holstered }
    public GunState state = GunState.Idle;

    private void Awake()
    {
        mainCamera = Camera.main;
        look = transform.root.GetComponent<Look>();
    }

    private void OnEnable()
    {
        if (WeaponHandler.automatic)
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
        if (WeaponHandler.automatic)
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
        weaponEvents.OnWeaponInitialized?.Invoke(crosshair);
        shotsInMagazine = Mathf.FloorToInt(WeaponHandler.FinalMagazineSize);
        Events.PlayerEvents.UpdateBullets?.Invoke(shotsInMagazine, Convert.ToInt32(WeaponHandler.FinalMagazineSize));
    }

    private void OnFire(InputAction.CallbackContext ctx)
    {
        if (!isShotCooldown && shotsInMagazine > 0 && state != GunState.Reloading)
        {
            Shoot();
        }
        else if (!isShotCooldown && shotsInMagazine <= 0 && state != GunState.Reloading)
        {
            StartCoroutine(Reload());
        }
    }

    private void OnReload(InputAction.CallbackContext ctx)
    {
        if (shotsInMagazine >= WeaponHandler.FinalMagazineSize || state != GunState.Idle) return;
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
            StopCoroutine(autoFireRoutine);
        }
    }

    private IEnumerator AutoFire()
    {
        look.isFiring = true;
        while (state != GunState.Holstered)
        {
            if (!isShotCooldown && shotsInMagazine > 0 && state != GunState.Reloading)
            {
                Shoot();
            }
            else if (!isShotCooldown && shotsInMagazine <= 0 && state != GunState.Reloading)
            {
                StartCoroutine(Reload());
            }
            yield return new WaitForSeconds(0.01f);
        }
    }

    void ApplyRecoil()
    {
        Vector2 kick = (state == GunState.Aiming) ? WeaponHandler.FinalScopedRecoil : WeaponHandler.FinalRecoil;

        look.AddRecoil(-kick.x,UnityEngine.Random.Range(-kick.y, kick.y));
    }

    private void Shoot()
    {
        
        if (state == GunState.Holstered) return;
        StartCoroutine(ShotCooldown());
        OnFired?.Invoke();
        shootFeedback.PlayFeedbacks();
        animator.SetTrigger("ShootOnce");
        ApplyRecoil();

        for (int i = 0; i < WeaponHandler.FinalBulletsPerShot; i++)
        {

            Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
            
            
            Ray ray = mainCamera.ScreenPointToRay(screenCenter);
            Vector3 shootDirection = ray.direction;

            Vector3 aimPoint;
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f,shotRaycastMask))
            {
                aimPoint = hit.point;
                float distanceFromCamera = Vector3.Distance(mainCamera.transform.position, aimPoint);

               if (distanceFromCamera < minAimCollisionDistance)
               {
                    aimPoint = ray.GetPoint(100f);
               }

            }
            else aimPoint = ray.GetPoint(10f);

            shootDirection = (aimPoint - bulletOrigin.transform.position).normalized;
            shootDirection = (state == GunState.Aiming) ? ApplySpread(shootDirection, WeaponHandler.FinalScopedSpread) : ApplySpread(shootDirection, WeaponHandler.FinalSpread);

            GameObject bullet = bulletHandler.SetupBullet(bulletOrigin.transform,shootDirection,true);

            StartCoroutine(bulletHandler.SimulateBullet(bullet, shootDirection));
        }

        shotsInMagazine--;
        Events.PlayerEvents.UpdateBullets?.Invoke(shotsInMagazine, Convert.ToInt32(WeaponHandler.FinalMagazineSize));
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
        yield return new WaitForSeconds(WeaponHandler.FinalShotCooldown);
        isShotCooldown = false;
    }

    private IEnumerator Reload()
    {
        if (state == GunState.Holstered) yield break;

        animator.SetTrigger("Reload");
        state = GunState.Reloading;

        reloadFeedback.PlayFeedbacks();

        yield return new WaitForSeconds(WeaponHandler.FinalReloadTime);
        shotsInMagazine = Convert.ToInt32(WeaponHandler.FinalMagazineSize);
        Events.PlayerEvents.UpdateBullets?.Invoke(shotsInMagazine, Convert.ToInt32(WeaponHandler.FinalMagazineSize));
        state = GunState.Idle;
    }

}