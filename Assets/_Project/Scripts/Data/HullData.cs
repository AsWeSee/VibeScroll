

using UnityEngine;

[CreateAssetMenu(fileName = "NewHullData", menuName = "Game Data/Hull Data")]
public class HullData : ScriptableObject
{
    public string hullname;
    public string description;
    public string icon;
    public GameObject slotsObject;
    public int weaponSlots = 1;
    public int generatorSlots = 1;
    public int shieldSlots = 1;
    public int hullPoints = 100;
    public int maxSpeed = 10;
}