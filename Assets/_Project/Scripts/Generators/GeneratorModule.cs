using UnityEngine;

public class GeneratorModule : MonoBehaviour
{
    public GeneratorData generatorData;
    public float currentEnergy;

    private void Start()
    {
        currentEnergy = generatorData.maxEnergy;
    }

    public void GenerateEnergy()
    {
        currentEnergy += generatorData.energyPerSecond * Time.deltaTime;
        currentEnergy = Mathf.Clamp(currentEnergy, 0, generatorData.maxEnergy);
    }
}