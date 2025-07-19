using System;
using System.Collections.Generic;
using UnityEngine;




public enum Difficulty
{
    Easy,
    Medium,
    Hard
}

public class GameSession
{
    // Instance
    public string PlayerName { get; set; }
    public ShipConfiguration currentShipConfiguration;
    public int currency { get; set; }
    public Difficulty GameDifficulty { get; set; }
    public int currentLevelIndex { get; set; }
    // public LevelData currentLevel { get; set; }
    public void LoadShipConfiguration(string shipId)
    {
        var shipConfig = ServiceLocator.Instance.GetGlobal<GameRegistry>().GetShipConfiguration(shipId);
        if (shipConfig != null)
        {
            currentShipConfiguration = shipConfig;
        }
    }
    // ... другие данные, которые нужно передать в игру

}