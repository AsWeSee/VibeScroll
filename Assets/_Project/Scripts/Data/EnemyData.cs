using UnityEngine;
using System;

public enum Team
{
    Player,
    ConflictSide1,
    ConflictSide2,
    Neutral
}


[Serializable]
public class LevelShipEntity
{
    public Team team;
    public ShipConfiguration shipConfiguration;
    public AiInputController aiInputController;
    public Vector3 initialPosition;
    public Quaternion initialRotation;
}