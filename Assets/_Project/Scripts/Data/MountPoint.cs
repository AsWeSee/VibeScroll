// MountPoint.cs
using UnityEngine;

public enum ModuleType { Weapon, Generator, Shield, Engine, Scanner, Utility  }

public class MountPoint : MonoBehaviour
{
    // Уникальный строковый ID для этого слота. Например: "weapon_port_1", "main_engine".
    // [SerializeField] private string _slotId;
    // public string SlotId => _slotId;
    
    // Тип модуля, который можно сюда установить. Для валидации.
    [SerializeField] private ModuleType _type;
    public ModuleType Type => _type;
}




