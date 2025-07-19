using UnityEngine;
using System.Collections.Generic;
public class ShieldSystem : MonoBehaviour
{
    // Список должен быть упорядочен от внутреннего к внешнему
    public List<ShieldController> shields;

    void Update()
    {
        ProcessRegeneration(Time.deltaTime);
    }

    private void ProcessRegeneration(float deltaTime)
    {
        if (shields.Count == 0) return;
        
        float excessCharge = 0f;
        // Идем в ОБРАТНОМ порядке: от внешнего щита к внутреннемуы
        for (int i = shields.Count - 1; i >= 0; i--) 
        {
            // Передаем избыточный заряд от предыдущего (более внешнего) щита
            excessCharge = shields[i].Regenerate(deltaTime, excessCharge);
        }
    }

    public float ProcessDamage(float incomingDamage)
    {
        float damageLeft = incomingDamage;
        // Идем в ПРЯМОМ порядке: от внутреннего к внешнему
        // (Хотя с точки зрения логики "слоев" лучше от внешнего к внутреннему,
        // но для списка это будет от 0 до N, если мы договоримся, что 0 - самый внутренний)
        foreach (var shield in shields)
        {
            if (damageLeft <= 0) break;
            damageLeft = shield.AbsorbDamage(damageLeft);
        }
        return damageLeft;
    }

    public void AddModule(ShieldController module)
    {
        shields.Add(module);
    }

    public void ClearModules()
    {
        shields.Clear();
    }
}