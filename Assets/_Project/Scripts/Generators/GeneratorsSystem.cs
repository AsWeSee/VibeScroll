using UnityEngine;
using System.Collections.Generic;

public class GeneratorsSystem : MonoBehaviour
{
    public List<GeneratorController> generatorModules;

    public void GenerateEnergy()
    {
        foreach (var generatorModule in generatorModules)
        {
            generatorModule.GenerateEnergy();
        }
    }

    public void AddModule(GeneratorController module)
    {
        generatorModules.Add(module);
    }

    public void ClearModules()
    {
        generatorModules.Clear();
    }
}