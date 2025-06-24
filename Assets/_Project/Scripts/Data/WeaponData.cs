using UnityEngine;

    [CreateAssetMenu(fileName = "NewWeaponData", menuName = "Game Data/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        public string id;
        [Header("Stats")]
        public float damage = 10f;
        public float energyCost = 10f;
        public float cooldown = 0.5f;

        [Header("Visuals and Prefabs")]
        public GameObject prefab;
        public GameObject projectilePrefab;
        // effects



        // [Header("Basic Settings")]
        // public string weaponName;
        // public GameObject projectilePrefab;
        // public float damage = 10f;
        // public float fireRate = 1f; // выстрелов в секунду
        // public float projectileSpeed = 10f;
        // public float cooldown = 0.5f;
        
        // [Header("Weapon Type")]
        // public WeaponType weaponType;
        
        // [Header("Homing Settings")]
        // [Tooltip("Only for homing weapons")]
        // public float rotationSpeed = 200f;
        // public float maxHomingAngle = 45f;
        
        // [Header("Laser Settings")]
        // [Tooltip("Only for laser weapons")]
        // public float laserRange = 100f;
        public LayerMask laserLayerMask;
    }

