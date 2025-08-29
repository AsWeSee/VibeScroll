

using UnityEngine;

[CreateAssetMenu(fileName = "NewShieldData", menuName = "Game Data/Shield Data")]
public class ShieldData : ScriptableObject
{
    // public string id;
    public float maxCapacity = 100f;
    public float regenRate = 1f;
    public float regenDelay = 0f;
    public GameObject model;
}