

using System.Collections.Generic;
using UnityEngine;

public class GameRegistry : IService {
    private Dictionary<string, ShipConfiguration> _shipConfigurations = new Dictionary<string, ShipConfiguration>();
    private Dictionary<string, WeaponData> _weaponData = new Dictionary<string, WeaponData>();
    private Dictionary<string, GeneratorData> _generatorData = new Dictionary<string, GeneratorData>();
    private Dictionary<string, ShieldData> _shieldData = new Dictionary<string, ShieldData>();
    private Dictionary<string, HullData> _shipData = new Dictionary<string, HullData>();


    
#if UNITY_EDITOR
    // Статическое поле, которое будет хранить инстанс для редактора
    private static GameRegistry _editorInstance;
    public static GameRegistry EditorInstance
    {
        get
        {
            // Ленивая инициализация для редактора
            if (_editorInstance == null)
            {
                _editorInstance = new GameRegistry();
            }
            // даже если объект был, нужно инициализировать заново, т.к. у ресурсов могли поменяться айди
            // Но это получается что мы ищем ресурсы при каждом запросе, а не при старте, что затратно
            _editorInstance.Initialize(); 
            
            return _editorInstance;
        }
    }
#endif

    public void Initialize()
    {
        _shipConfigurations.Clear();
        _weaponData.Clear();
        _generatorData.Clear();
        _shieldData.Clear();
        _shipData.Clear();

        // var configs = Resources.LoadAll<ShipConfiguration>("ShipConfigurations");
        // foreach (var config in configs)
        // {
        //     _shipConfigurations[config.ConfigId] = config;
        // }

        // var _weaponDb = Resources.LoadAll<WeaponData>("Weapons");
        // foreach(var weapon in _weaponDb){
        //     _weaponData[weapon.id] = weapon;
        // }

        // var _generatorDb = Resources.LoadAll<GeneratorData>("Generators");
        // foreach(var generator in _generatorDb){
        //     _generatorData[generator.id] = generator;
        // }

        // var _shieldDb = Resources.LoadAll<ShieldData>("Shields");
        // foreach(var shield in _shieldDb){
        //     _shieldData[shield.id] = shield;
        // }

        // var _shipDb = Resources.LoadAll<HullData>("Hulls");
        // foreach(var ship in _shipDb){
        //     _shipData[ship.id] = ship;
        // }
    }

    public WeaponData GetWeaponData(string id)
    {
        return _weaponData[id];
    }

    public GeneratorData GetGeneratorData(string id)
    {
        return _generatorData[id];
    }

    public ShieldData GetShieldData(string id)
    {
        return _shieldData[id];
    }

    public HullData GetHullData(string id)
    {
        return _shipData[id];
    }   

    public ShipConfiguration GetShipConfiguration(string id)
    {
        return _shipConfigurations[id];
    }
}