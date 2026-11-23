using UnityEngine;

public class Gun_Manager : MonoBehaviour
{



    [System.Serializable]
    public class WeaponStats
    {
        public string name;
        public float damage = 10f;
        public float fireRate = 0.1f;
        public int pellets = 1;
        public float spreadAngle = 0f;
        public float bulletSpeed = 30f;
        public float range = 12f;
        public float knockback = 0f;
        public bool pierce = false;
    }

    public WeaponStats[] weaponStats;
}
