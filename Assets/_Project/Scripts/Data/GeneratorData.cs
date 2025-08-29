


using UnityEngine;

[CreateAssetMenu(fileName = "NewGeneratorData", menuName = "Game Data/Generator Data")]
public class GeneratorData : ScriptableObject
{
    // public string id;
    public float energyPerSecond = 10f;
    public float maxEnergy = 100f;
    public GameObject model;
}