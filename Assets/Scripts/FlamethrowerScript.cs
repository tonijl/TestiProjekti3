using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class FlamethrowerScript : WeaponBase
{

    public GameObject flamePrefab;
    public Transform firePoint;
    public TMP_Text weaponText;

    public GameObject muzzleFlashPrefab;


    public AudioClip flameSound;


    public AudioClip reloadSound;

    //public AudioClip powerUpSound;


    public float bulletSpeed = 8f;
    public float firerate = 3f;
    public float flameDuration = 2f;
    // public int weaponType = 1; // 1 = pistol, 2 = shotgun, 3 = rocket launcher

    public int maxAmmo = 50;
    public float reloadTime = 100f;
    public Slider ammoBar;

    private int currentAmmo = 50;
  

    private float reloadTimer = 0f;
    private float shootDelay = 5f;
    private float spreadAngle = 20f;





    void Start()
    {


        //pistol
        currentAmmo = 50;
        maxAmmo = 50;
        shootDelay = 5f;
        firerate = 3f;
        bulletSpeed = 8f;
        reloadTime = 100f;
        if (weaponText != null)
        {
            weaponText.text = "Weapon: Flamethrower";
        }


        currentAmmo = maxAmmo;

        if (ammoBar != null)
        {
            ammoBar.maxValue = maxAmmo;
            ammoBar.value = currentAmmo;
        }


    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (currentAmmo < maxAmmo)
            {
                Reload();
            }

        }



        if (currentAmmo > 0 && shootDelay <= 0)
        {

            if (Input.GetMouseButtonDown(0))
            {
                Shoot();
                currentAmmo--;
                shootDelay = firerate;
                ammoBar.value = currentAmmo;
            }



            if (currentAmmo == 0)
            {
                Reload();
            }

        }

    }


    void FixedUpdate()
    {

        weaponText.text = "Weapon: Flamethrower";
        ammoBar.maxValue = maxAmmo;


        if (currentAmmo > 0 && shootDelay <= 0)
        {

            if (Input.GetMouseButton(0))
            {
                Shoot();
                currentAmmo--;
                shootDelay = firerate;
                ammoBar.value = currentAmmo;
            }



            if (currentAmmo == 0)
            {
                Reload();
            }

        }
        shootDelay -= 1 * playerBoost.boostPower;



        if (reloadTimer > 0 && currentAmmo == 0)
        {
            ammoBar.value = (1 - (reloadTimer / reloadTime)) * maxAmmo;
        }
        else
        {
            ammoBar.value = currentAmmo;
        }

        reloadTimer -= 1 * playerBoost.boostPower;


        if (reloadTimer == (int)(reloadTime / 2))
        {
            AudioManager.Instance.PlaySFX(reloadSound, this.gameObject, 1f, 0.9f, 1.1f);
        }

        if (reloadTimer == 0 || reloadTimer == -1)
        {
            currentAmmo = maxAmmo;
            reloadTimer = -2;
        }





    }



    private void Reload()
    {
        currentAmmo = 0;
        reloadTimer = reloadTime;
        //Debug.Log("reloadTimer: "+reloadTimer.ToString());
    }

    Vector2 GetMouseDirection()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mousePosition - firePoint.position).normalized;
        return direction;
    }



    void Shoot()
    {

        float randomRotation = Random.Range(-spreadAngle, spreadAngle);

        Quaternion flashRotation = firePoint.rotation * Quaternion.Euler(0, 0, randomRotation);


        GameObject flash = Instantiate(
            muzzleFlashPrefab,
            firePoint.position,
            flashRotation
            );

        MuzzleFlashFollow follow = flash.GetComponent<MuzzleFlashFollow>();

        if (follow != null)
        {
            follow.firePoint = firePoint;
        }


        Destroy(flash, 0.2f);


        AudioManager.Instance.PlaySFX(flameSound, this.gameObject, 1f, 0.9f, 1.1f);


        GameObject flameObject = Instantiate(
            flamePrefab,
            firePoint.position,
            firePoint.rotation
        );

        Vector2 direction = Camera.main.ScreenToWorldPoint(Input.mousePosition) - firePoint.position;

        direction.Normalize();

        direction = Quaternion.Euler(0, 0, randomRotation) * direction;

        Rigidbody2D rb2 = flameObject.GetComponent<Rigidbody2D>();
        rb2.linearVelocity = direction * bulletSpeed;


    }

}
