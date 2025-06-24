

// ShipConfiguration.cs
using UnityEngine;
using System.Collections.Generic;
using Unity.Collections;

[CreateAssetMenu(fileName = "NewShipConfig", menuName = "Game Data/Ship Configuration")]
public class ShipConfiguration : ScriptableObject
{
    // ID самого этого пресета, например, "starter_ship" или "pirate_heavy_cruiser"
    [SerializeField] private string _configId;
    public string ConfigId => _configId;

    // hull prefab
    [SerializeField] private GameObject _hullPrefab;
    public GameObject HullPrefab => _hullPrefab;


    [Header("Hull")]
    // Ссылка на ScriptableObject корпуса корабля
    [SerializeField] private HullData _shipHull;
    public HullData ShipHull => _shipHull;
    
    [Header("Weapons")]
    [SerializeField] private List<WeaponData> _weapons;
    public IReadOnlyList<WeaponData> Weapons => _weapons;
    
    [Header("Shields")]
    [SerializeField] private List<ShieldData> _shields;
    public IReadOnlyList<ShieldData> Shields => _shields;
    
    [Header("Generators")]
    [SerializeField] private List<GeneratorData> _generators;
    public IReadOnlyList<GeneratorData> Generators => _generators;
    
    // Можно добавить и другие типы модулей



}


//Future version with string id
// ShipConfiguration_v2.cs
public class ShipConfiguration_v2 : ScriptableObject
{
    [SerializeField] private string _configId;
    
    // Храним ID корпуса
    [SerializeField] private string _shipHullId;
    public string ShipHullId => _shipHullId;

    // Храним списки ID модулей
    [SerializeField] private List<string> _weaponIds;
    public IReadOnlyList<string> WeaponIds => _weaponIds;

    // ... и т.д. для других модулей

    [SerializeField, ReadOnly] private string _id; // ReadOnly - кастомный атрибут

    private void OnValidate()
    {
        if (string.IsNullOrEmpty(_id))
            _id = System.Guid.NewGuid().ToString();
    }

    // что осталось добавить
    // Выпадающие списки вместо полей ввода: Вместо того чтобы дизайнер вбивал ID текстом, можно написать кастомный редактор, который будет сканировать все доступные ассеты и предлагать выбрать ID из выпадающего списка. Это полностью исключает опечатки.
    // Валидация при сборке билда: Можно написать скрипт, который перед сборкой проекта проходит по всем конфигурациям и проверяет, что все используемые ID существуют в GameRegistry. Если он находит невалидный ID, сборка прерывается с ошибкой.

}






