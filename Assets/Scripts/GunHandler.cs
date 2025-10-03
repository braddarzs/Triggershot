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

    private bool shotCooldown = false;
    private int shotsInMagazine = 0;

    private Coroutine autoFireRoutine;

    private enum GunState
    {
        Aiming,
        Idle,
        Reloading
    }

    private GunState state = GunState.Idle;

    private void OnEnable()
    {
        if (gunStats.automatic == true)
        {
            fireAction.action.started += StartAutoFire;
            fireAction.action.canceled += StopAutoFire;
        }
        else fireAction.action.performed += OnFire;
        fireAction.action.Enable();

        reloadAction.action.performed += OnReload;
        reloadAction.action.Enable();

        AimAction.action.started += (InputAction.CallbackContext ctx) => Aim(ctx,true);
        AimAction.action.canceled += (InputAction.CallbackContext ctx) => Aim(ctx, false);

        Events.PlayerEvents.GetMagazineSize += () => gunStats.magazineSize;

    }

    private void OnDisable()
    {
        if (gunStats.automatic == true)
        {
            fireAction.action.started -= StartAutoFire;
            fireAction.action.canceled -= StopAutoFire;
        }
        else fireAction.action.performed -= OnFire;
        fireAction.action.Disable();

        reloadAction.action.performed -= OnReload;
        reloadAction.action.Disable();

        AimAction.action.started -= (InputAction.CallbackContext ctx) => Aim(ctx, true);
        AimAction.action.canceled -= (InputAction.CallbackContext ctx) => Aim(ctx, false);

        Events.PlayerEvents.GetMagazineSize -= () => gunStats.magazineSize;
    }

    private void Start()
    {
        mainCamera = Camera.main;
        reloadAction.action.Enable();
        fireAction.action.Enable();
        shotsInMagazine = gunStats.magazineSize;
        Events.PlayerEvents.UpdateBullets?.Invoke(shotsInMagazine);
    }

    private void OnFire(InputAction.CallbackContext ctx)
    {
        if(shotsInMagazine <= 0 && !shotCooldown && state != GunState.Reloading)
        {
            AudioSource.PlayClipAtPoint(gunStats.blankSound, gameObject.transform.position);
            StartCoroutine(ShotCooldown());
        }
        
        if (!shotCooldown && shotsInMagazine > 0 && state != GunState.Reloading)
            Shoot();
    }

    private void OnReload(InputAction.CallbackContext ctx)
    {
        if (shotsInMagazine >= gunStats.magazineSize || state != GunState.Idle) return;
        
        StartCoroutine(Reload());
    }

    private void Aim(InputAction.CallbackContext ctx,bool aimState)
    {
        if (state != GunState.Idle && aimState == true) return;

        if(aimState == false)
        {
            Camera.main.fieldOfView = 90;
            state = GunState.Idle;
            return;
        }
        else
        {
            state = GunState.Aiming;
            Camera.main.fieldOfView = 60;
        }
    }
    

    private void StartAutoFire(InputAction.CallbackContext ctx)
    {
        autoFireRoutine = StartCoroutine(AutoFire());
    }

    private void StopAutoFire(InputAction.CallbackContext ctx)
    {
        if (autoFireRoutine != null)
            StopCoroutine(autoFireRoutine);
    }

    private IEnumerator AutoFire()
    {
        while (true)
        {
            if (!shotCooldown && shotsInMagazine > 0 && state != GunState.Reloading)
            {
                Shoot();
            }
            else if (!shotCooldown && shotsInMagazine <= 0 && state != GunState.Reloading)
            {
                AudioSource.PlayClipAtPoint(gunStats.blankSound, gameObject.transform.position);
            }
            yield return new WaitForSeconds(0.01f);
        }
    }

    private void Shoot()
    {
        StartCoroutine(ShotCooldown());
        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);

        Ray ray = mainCamera.ScreenPointToRay(screenCenter);
        Vector3 targetPoint;
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, Mathf.Infinity))
        {
            targetPoint = hit.point;
        }
        else targetPoint = ray.GetPoint(1000f);

        GameObject bullet = Instantiate(bulletPrefab, bulletOrigin.transform.position, Quaternion.identity);
        Vector3 shootDirection = (ray.GetPoint(1000f) - bulletOrigin.transform.position).normalized;
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.linearVelocity = shootDirection * gunStats.projectileSpeed;
        AudioSource.PlayClipAtPoint(gunStats.shotSound, bulletOrigin.transform.position);

        print(hit.transform.name);
        if (hit.transform)
        {
            HealthComponent health = hit.transform.GetComponent<HealthComponent>();
            if (health)
            {
                health.ChangeHealth(-gunStats.damage);
            }
        }

        shotsInMagazine--;
        Events.PlayerEvents.UpdateBullets?.Invoke(shotsInMagazine);
    }

    private IEnumerator ShotCooldown()
    {
        shotCooldown = true;
        yield return new WaitForSeconds(gunStats.shotCooldown);
        shotCooldown = false;
    }

    private IEnumerator Reload()
    {
        state = GunState.Reloading;
        AudioSource.PlayClipAtPoint(gunStats.reloadSound, gameObject.transform.position);
        yield return new WaitForSeconds(gunStats.reloadTime);
        shotsInMagazine = gunStats.magazineSize;
        Events.PlayerEvents.UpdateBullets?.Invoke(shotsInMagazine);
        state = GunState.Idle;

    }

}
