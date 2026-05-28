using TMPro;
using UnityEngine;

public class shoot : MonoBehaviour
{
    [SerializeField] GameObject bullet;
    [SerializeField] Transform centerShotpoint;
    [SerializeField] Transform leftShotpoint;
    [SerializeField] Transform rightShotpoint;

    [SerializeField] private TextMeshProUGUI pistolAmmo;
    [SerializeField] private TextMeshProUGUI rifleAmmo;
    [SerializeField] private TextMeshProUGUI shotgunAmmo;

    [SerializeField] private Camera fpsCamera;
    public bool isLevel3 = false;

    int weaponType = 1;
    float counter = 0f;
    float shotDelay = 0.5f;

    void Start()
    {
        UpdateAmmoUI();
    }

    void Update()
    {
        HandleWeaponSwitch();
        HandleShooting();
        HandleReload();
    }

    void HandleWeaponSwitch()
    {
        if (Input.GetKey(KeyCode.Alpha1))
        {
            weaponType = 1;
            shotDelay = 0.5f;
            pistolAmmo.gameObject.SetActive(true);
            rifleAmmo.gameObject.SetActive(false);
            shotgunAmmo.gameObject.SetActive(false);
        }
        else if (Input.GetKey(KeyCode.Alpha2))
        {
            weaponType = 2;
            shotDelay = 0.2f;
            pistolAmmo.gameObject.SetActive(false);
            rifleAmmo.gameObject.SetActive(true);
            shotgunAmmo.gameObject.SetActive(false);
        }
        else if (Input.GetKey(KeyCode.Alpha3))
        {
            weaponType = 3;
            shotDelay = 1f;
            pistolAmmo.gameObject.SetActive(false);
            rifleAmmo.gameObject.SetActive(false);
            shotgunAmmo.gameObject.SetActive(true);
        }
    }

    void HandleShooting()
    {
        if (!Input.GetMouseButton(0)) return;

        if (counter < shotDelay)
        {
            counter += Time.deltaTime;
            return;
        }

        switch (weaponType)
        {
            case 1: // Pistol
                if (GameState.instance.pistolAmmo >= 1)
                {
                    ShootBullet(centerShotpoint);
                    GameState.instance.pistolAmmo--;
                    counter = 0f;
                }
                break;
            case 2: // Rifle
                if (GameState.instance.rifleAmmo >= 1)
                {
                    ShootBullet(centerShotpoint);
                    GameState.instance.rifleAmmo--;
                    counter = 0f;
                }
                break;
            case 3: // Shotgun
                if (GameState.instance.shotgunAmmo >= 3)
                {
                    ShootBullet(leftShotpoint);
                    ShootBullet(centerShotpoint);
                    ShootBullet(rightShotpoint);
                    GameState.instance.shotgunAmmo -= 3;
                    counter = 0f;
                }
                break;
        }

        UpdateAmmoUI();
    }

    void HandleReload()
    {
        if (!Input.GetKeyDown(KeyCode.R)) return;

        switch (weaponType)
        {
            case 1: // Pistol
                GameState.instance.pistolAmmo = 10;
                break;
            case 2: // Rifle
                int neededAmmo = 20 - GameState.instance.rifleAmmo;
                if (GameState.instance.rifleReserve >= neededAmmo)
                {
                    GameState.instance.rifleAmmo += neededAmmo;
                    GameState.instance.rifleReserve -= neededAmmo;
                }
                else
                {
                    GameState.instance.rifleAmmo += GameState.instance.rifleReserve;
                    GameState.instance.rifleReserve = 0;
                }
                break;
            case 3: // Shotgun
                neededAmmo = 6 - GameState.instance.shotgunAmmo;
                if (GameState.instance.shotgunReserve >= neededAmmo)
                {
                    GameState.instance.shotgunAmmo += neededAmmo;
                    GameState.instance.shotgunReserve -= neededAmmo;
                }
                else
                {
                    GameState.instance.shotgunAmmo += GameState.instance.shotgunReserve;
                    GameState.instance.shotgunReserve = 0;
                }
                break;
        }

        UpdateAmmoUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Bullet Drop")) return;

        switch (weaponType)
        {
            case 1:
                GameState.instance.pistolAmmo = 10;
                break;
            case 2:
                int neededAmmo = 20 - GameState.instance.rifleAmmo;
                GameState.instance.rifleAmmo += neededAmmo;
                GameState.instance.rifleReserve += 20;
                GameState.instance.rifleAmmo = Mathf.Clamp(GameState.instance.rifleAmmo, 0, 20);
                GameState.instance.rifleReserve = Mathf.Clamp(GameState.instance.rifleReserve, 0, 60);
                break;
            case 3:
                neededAmmo = 6 - GameState.instance.shotgunAmmo;
                GameState.instance.shotgunAmmo += neededAmmo;
                GameState.instance.shotgunReserve += 9;
                GameState.instance.shotgunAmmo = Mathf.Clamp(GameState.instance.shotgunAmmo, 0, 6);
                GameState.instance.shotgunReserve = Mathf.Clamp(GameState.instance.shotgunReserve, 0, 18);
                break;
        }

        Destroy(other.gameObject);
        UpdateAmmoUI();
    }

    void ShootBullet(Transform shotPoint)
    {
        if(isLevel3 == false)
        {
            Instantiate(bullet, shotPoint.position, shotPoint.rotation);
        }
        else
        {
            Ray ray = fpsCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            RaycastHit hit;

            Vector3 targetPoint;

            // Check if the ray hits something
            if (Physics.Raycast(ray, out hit))
            {
                targetPoint = hit.point; // Crosshair is over an object
            }
            else
            {
                targetPoint = ray.GetPoint(1000f); // Aim far ahead
            }

            // Calculate direction from gun muzzle to the target
            Vector3 direction = (targetPoint - shotPoint.position).normalized;

            // Spawn bullet facing the correct direction
            GameObject newBullet = Instantiate(bullet, shotPoint.position, Quaternion.LookRotation(direction));
        }
    }

    public void UpdateAmmoUI()
    {
        pistolAmmo.text = "Pistol Ammo: " + GameState.instance.pistolAmmo;
        rifleAmmo.text = "Rifle Ammo: " + GameState.instance.rifleAmmo + " / " + GameState.instance.rifleReserve;
        shotgunAmmo.text = "Shotgun Ammo: " + GameState.instance.shotgunAmmo + " / " + GameState.instance.shotgunReserve;
    }
}
