using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunHandler : MonoBehaviour
{
    public SO_GunStats gunStats;
    public InputActionReference fireAction;
    public InputActionReference reloadAction;
    public GameObject gun;
    public GameObject bulletOrigin;
    public GameObject bulletPrefab;
    [SerializeField] Camera mainCamera;

    private bool shotCooldown = false;
    private bool reloading = false;
    private int shotsInMagazine = 0;

    private Coroutine autoFireRoutine;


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

        Events.PlayerEvents.GetMagazineSize = () => gunStats.magazineSize;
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

        Events.PlayerEvents.GetMagazineSize = null;
    }

    private void Start()
    {
        Events.PlayerEvents.UpdateBullets?.Invoke(gunStats.magazineSize);
        mainCamera = Camera.main;
        reloadAction.action.Enable();
        fireAction.action.Enable();
        shotsInMagazine = gunStats.magazineSize;
    }

    private void OnFire(InputAction.CallbackContext ctx)
    {
        if(shotsInMagazine <= 0 && !shotCooldown && !reloading)
        {
            AudioSource.PlayClipAtPoint(gunStats.blankSound, gameObject.transform.position);
            StartCoroutine(ShotCooldown());
        }
        
        if (!shotCooldown && shotsInMagazine > 0 && !reloading)
            Shoot();
    }

    private void OnReload(InputAction.CallbackContext ctx)
    {
        if (shotsInMagazine >= gunStats.magazineSize || reloading) return;
        
        StartCoroutine(Reload());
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
            if (!shotCooldown && shotsInMagazine > 0 && !reloading)
            {
                Shoot();
            }
            else if (!shotCooldown && shotsInMagazine <= 0 && !reloading)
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
        reloading = true;
        AudioSource.PlayClipAtPoint(gunStats.reloadSound, gameObject.transform.position);
        yield return new WaitForSeconds(gunStats.reloadTime);
        shotsInMagazine = gunStats.magazineSize;
        reloading = false;
        Events.PlayerEvents.UpdateBullets?.Invoke(gunStats.magazineSize);
    }

}
