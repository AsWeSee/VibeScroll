using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DebugLaunchConfig", menuName = "Debug/Launch Config")]
public class DebugLaunchConfig : ScriptableObject
{
    [Tooltip("Если true, этот конфиг будет использован при запуске в редакторе")]
    public bool overrideNormalBoot;
    
    [Header("Launch Settings")]
    public int levelIndex = 0;
    
    
    // Здесь можно добавить любые другие debug-параметры
    [Header("Debug Player Data")]
    public ShipConfiguration debugPlayerShipConfig; // Сразу дать игроку крутой корабль

    public LevelData levelData;
    // public int startingCurrency = 1000;
}