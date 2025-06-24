using UnityEngine;
using System.Collections.Generic;

public class EnergySystem : MonoBehaviour
{
    public List<GeneratorModule> generatorModules;

    public void GenerateEnergy()
    {
        foreach (var generatorModule in generatorModules)
        {
            generatorModule.GenerateEnergy();
        }
    }
}