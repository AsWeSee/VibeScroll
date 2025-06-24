using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DebugLaunchConfig", menuName = "Debug/Launch Config")]
public class DebugLaunchConfig : ScriptableObject
{
    [Tooltip("Если true, этот конфиг будет использован при запуске в редакторе")]
    public bool overrideNormalBoot;
    
    [Header("Launch Settings")]
    public string sceneToLoad = "GameScene";
    
    [Header("Player State")]
    public string shipId = "default_ship_id";
    public List<string> weaponIds;

    public LevelData levelData;
    public int startingCurrency = 1000;
}