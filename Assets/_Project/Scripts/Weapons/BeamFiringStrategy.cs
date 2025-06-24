using UnityEngine;

    [CreateAssetMenu(fileName = "BeamFiringStrategy", menuName = "Weapons/Firing Strategies/Beam")]
    public class BeamFiringStrategy : FiringStrategy
    {
        public float damagePerSecond = 10f;
        public GameObject beamEffectPrefab;

        public override void Fire(Transform firePoint, LayerMask layerMask)
        {
            Debug.Log("Firing Beam");
        }
    }
