

using UnityEngine;

[CreateAssetMenu(fileName = "NewHullData", menuName = "Game Data/Hull Data")]
public class HullData : ScriptableObject
{
    public string id;
    public string name;
    public string description;
    public string icon;
    public GameObject prefab;
    public int weaponSlots = 1;
    public int generatorSlots = 1;
    public int shieldSlots = 1;
    public int hullPoints = 100;
    public int maxSpeed = 10;
}