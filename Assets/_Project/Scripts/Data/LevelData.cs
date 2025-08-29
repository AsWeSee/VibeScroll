using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "LevelData", menuName = "Game Data/LevelData")]
public class LevelData : ScriptableObject
{
    // public string id;
    public string LevelName;
    public string description;

    public List<LevelShipEntity> LevelShipEntity;
}