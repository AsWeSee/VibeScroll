using UnityEngine;

public class GeneratorController : MonoBehaviour
{
    public GeneratorData generatorData;
    public float currentEnergy;

    public void Initialize(GeneratorData generatorData)
    {
        this.generatorData = generatorData;
    }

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