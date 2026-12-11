using TMPro;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;
public class Gun_Manager : MonoBehaviour
{
    public WeaponStats[] Guns;
    public int CurrentGun = 0;

    bool reload = false;
    float timer;
    float timer_NoShooting;
    float reloadTimer;
    float reloadStartFill;

    public TMP_Text Text_Bullet;
    public Image Image_Capacity;

    public FixedJoystick _joystick;

    // true while the gun is reloading (shooting is blocked)
    public bool IsReloading { get { return reload; } }
    // 0..1 progress of the reload (for a UI bar)
    public float ReloadProgress { get { return reload ? Mathf.Clamp01(reloadTimer / ReloadDuration()) : 0f; } }

    float ReloadDuration() { return Mathf.Max(0.01f, Guns[CurrentGun].MagazineRefreshrate); }

    ObjectPool<Bullet> bulletPool;

    private void Start()
    {
        UpdateAmmoUI();

        bulletPool = new ObjectPool<Bullet>(
            createFunc: () => Instantiate(Guns[CurrentGun].FireBullet).GetComponent<Bullet>(),
            actionOnGet: b => b.gameObject.SetActive(true),
            actionOnRelease: b => b.gameObject.SetActive(false),
            actionOnDestroy: b => Destroy(b.gameObject),
            collectionCheck: false, defaultCapacity: 20, maxSize: 60);
    }

    private void Update()
    {
        WeaponStats gun = Guns[CurrentGun];
        timer += Time.deltaTime;

        if (reload)
        {
            if (gun.MagazineBullet > 0 && _joystick.Direction.magnitude > 0.9f)
            {
                reload = false;
                timer_NoShooting = 0;
                UpdateAmmoUI();
            }
            else
            {
                DoReload();
                return;
            }
        }

        bool wantsShoot = _joystick.Direction.magnitude > 0.9f;

        if (wantsShoot && gun.MagazineBullet > 0 && timer > gun.FireRate)
        {
            timer = 0;
            timer_NoShooting = 0;
            Shooting();
            gun.MagazineBullet -= 1;
            UpdateAmmoUI();
        }

        if (gun.MagazineBullet <= 0)
        {
            StartReload();
        }
        else if (!wantsShoot && gun.MagazineBullet < gun.MagazineCapacity)
        {
            // not shooting for 1 second -> auto reload
            timer_NoShooting += Time.deltaTime;
            if (timer_NoShooting > 1f) StartReload();
        }
        else
        {
            timer_NoShooting = 0;
        }
    }

    void UpdateAmmoUI()
    {
        WeaponStats gun = Guns[CurrentGun];
        if (Text_Bullet != null) Text_Bullet.text = gun.MagazineBullet.ToString();
        if (Image_Capacity != null) Image_Capacity.fillAmount = (float)gun.MagazineBullet / gun.MagazineCapacity;
    }

    void StartReload()
    {
        reload = true;
        timer_NoShooting = 0;
        reloadTimer = 0;
        reloadStartFill = Image_Capacity != null ? Image_Capacity.fillAmount : 0f;
    }

    public void Shooting()
    {
        Bullet bullet = bulletPool.Get();
        bullet.Init(bulletPool,
            Guns[CurrentGun].FirePosition.position,
            Guns[CurrentGun].FirePosition.rotation,
            Guns[CurrentGun].FirePosition.forward * Guns[CurrentGun].BulletSpeed,
            Guns[CurrentGun].Range / Guns[CurrentGun].BulletSpeed);



        //rb.linearVelocity = Guns[CurrentGun].FirePosition.forward * Guns[CurrentGun].BulletSpeed;

        Guns[CurrentGun].Muzzleflare.GetComponent<ParticleSystem>().Play();
    }

    public void DoReload()
    {
        WeaponStats gun = Guns[CurrentGun];
        reloadTimer += Time.deltaTime;
        float t = Mathf.Clamp01(reloadTimer / ReloadDuration());

        if (Image_Capacity != null) Image_Capacity.fillAmount = Mathf.Lerp(reloadStartFill, 1f, t);

        if (t >= 1f)
        {
            gun.MagazineBullet = gun.MagazineCapacity;
            reload = false;
            timer = 0;
            UpdateAmmoUI();
        }
    }

    [System.Serializable]
    public class WeaponStats
    {
        public string Name;
        public GameObject Gun;              
        public Transform FirePosition;
        public GameObject FireBullet;
        public GameObject Muzzleflare;

        public float BulletSpeed;
        public float FireRate;
        public int MagazineCapacity;
        public int MagazineBullet;
        public int MagazineRefreshrate;
        public float Damage;

        public int Pellets;
        public float SpreadAngle;
        public float Range;
        public float Knockback;
        public bool Pierce = false;
    }

}
