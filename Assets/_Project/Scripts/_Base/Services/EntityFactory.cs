using UnityEngine;

public class EntityFactory : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private ShipController  _playerPrefab;
    public ShipController PlayerPrefab => _playerPrefab;

    [Header("Enemies")]
    [SerializeField] private ShipController _aiPrefab;
    public ShipController AiPrefab => _aiPrefab;

    private GameRegistry _gameRegistry;
    void Awake()
    {
        _gameRegistry = ServiceLocator.Instance.GetGlobal<GameRegistry>();
        ServiceLocator.Instance.RegisterLocal(this);
    }


    // public ShipController CreatePlayerShip(ShipConfiguration config)
    // {ssss
    //     ShipController playerShip = Instantiate(_playerPrefab);
    //     FillShip(playerShip, config);
    //     return playerShip;
    // }
    // public ShipController FillAIControlledShip(ShipConfiguration config, AiInputController aiInputController)
    // {
    //     ShipController aiShip = Instantiate(_aiPrefab);
    //     FillShip(aiShip, config);
    //     // Устанавливаем AI
    //     // aiShip.GetComponent<AiInputController>().Initialize(aiInputController);
    //     return aiShip;
    // }
    // public void FillShip(ShipController shipInstance)
    // {
    //     HealthSystem healthSystem = shipInstance.GetComponent<HealthSystem>();
    //     Assert.IsNotNull(healthSystem, "HealthSystem is null");

    //     healthSystem.Initialize(shipInstance.shipConfiguration.ShipHullData.hullPoints);

    //     foreach (var weapon in shipInstance.shipConfiguration.Weapons)
    //     {
    //         WeaponData weaponData = _gameRegistry.GetWeaponData(weapon.id);
    //         GameObject weaponObject = Instantiate(weaponData.model);
    //         weaponObject.transform.parent = shipInstance.transform;
    //         weaponObject.transform.localPosition = Vector3.zero;
    //         weaponObject.transform.localRotation = Quaternion.identity;
    //     }

    //     foreach (var generator in shipInstance.shipConfiguration.Generators)
    //     {
    //         GeneratorData generatorData = _gameRegistry.GetGeneratorData(generator.id);
    //         GameObject generatorObject = Instantiate(generatorData.model);
    //         generatorObject.transform.parent = shipInstance.transform;
    //         generatorObject.transform.localPosition = Vector3.zero;
    //         generatorObject.transform.localRotation = Quaternion.identity;
    //     }

    //     foreach (var shield in shipInstance.shipConfiguration.Shields)
    //     {
    //         ShieldData shieldData = _gameRegistry.GetShieldData(shield.id);
    //         GameObject shieldObject = Instantiate(shieldData.model);
    //         shieldObject.transform.parent = shipInstance.transform;
    //         shieldObject.transform.localPosition = Vector3.zero;
    //         shieldObject.transform.localRotation = Quaternion.identity;
    //     }
    // }
}



// ShipBuilder.cs
public static class ShipBuilder
{
    // Метод для рантайма
    public static void FillShipInGame(ShipController shipInstance, ShipConfiguration config)
    {
        // Получаем зависимости из ServiceLocator'а
        var registry = ServiceLocator.Instance.GetGlobal<GameRegistry>();
        // Вызываем основной метод, передавая зависимости
        FillShipInternal(shipInstance, config, registry, isEditor: false);
    }
    
    // Метод для редактора
#if UNITY_EDITOR
    public static void FillShipInEditor(ShipController shipInstance, ShipConfiguration config)
    {
        // Получаем зависимости из статического инстанса для редактора
        var registry = GameRegistry.EditorInstance;
        // Вызываем основной метод, передавая зависимости
        FillShipInternal(shipInstance, config, registry, isEditor: true);
    }
#endif

    // ПРИВАТНЫЙ, ОБЩИЙ МЕТОД СБОРКИ
    private static void FillShipInternal(ShipController shipInstance, ShipConfiguration shipConfiguration, GameRegistry registry, bool isEditor)
    {
        // 1. Сначала очищаем старые модули (для обновления превью)
        ClearExistingModules(shipInstance);

        // 2. Находим MountPoints
        // var mountPointsDict = ...; // Как и раньше

        // 3. Устанавливаем корпус 
        GameObject hullInstance;
        // HullData hullData = registry.GetHullData(shipConfiguration.ShipHullData.id);
        HullData hullData = shipConfiguration.ShipHullData;
        if (hullData != null)
        {
            // Используем правильный метод инстанцирования
            hullInstance = InstantiateModule(hullData.slotsObject, shipInstance.transform, isEditor);
        } else {
            Debug.LogError("hullData is null for " + shipConfiguration.ShipHullData.name);
            return;
        }

        WeaponMountPoint[] weaponMountPoints = hullInstance.GetComponentsInChildren<WeaponMountPoint>();
        GeneratorMountPoint[] generatorMountPoints = hullInstance.GetComponentsInChildren<GeneratorMountPoint>();
        ShieldMountPoint[] shieldMountPoints = hullInstance.GetComponentsInChildren<ShieldMountPoint>();

        WeaponSystem weaponSystem = shipInstance.GetComponent<WeaponSystem>();
        weaponSystem.ClearModules();
        // 4. Устанавливаем оружие
        for (int i = 0; i < shipConfiguration.Weapons.Count; i++)
        {
            Debug.Log("Setting weapon: " + shipConfiguration.Weapons[i]);
            // var weaponData = registry.GetWeaponData(shipConfiguration.Weapons[i].id);
            var weaponData = shipConfiguration.Weapons[i];
            // ...
            GameObject weaponInstance = InstantiateModule(weaponData.model, weaponMountPoints[i].transform, isEditor);
            WeaponController weaponController = weaponInstance.AddComponent<WeaponController>();
            weaponController.Initialize(weaponData);
            weaponSystem.AddModule(weaponController);
        }

        ShieldSystem shieldSystem = shipInstance.GetComponent<ShieldSystem>();
        shieldSystem.ClearModules();
        // 5. Устанавливаем щиты
        for (int i = 0; i < shipConfiguration.Shields.Count; i++)
        {
            // var shieldData = registry.GetShieldData(shipConfiguration.Shields[i].id);
            ShieldData shieldData = shipConfiguration.Shields[i];
            // ...
            GameObject shieldInstance = InstantiateModule(shieldData.model, shieldMountPoints[i].transform, isEditor);
            ShieldController shieldController = shieldInstance.AddComponent<ShieldController>();
            shieldController.Initialize(shieldData);
            shieldSystem.AddModule(shieldController);
        }

        GeneratorsSystem generatorsSystem = shipInstance.GetComponent<GeneratorsSystem>();
        generatorsSystem.ClearModules();
        // 6. Устанавливаем генераторы
        for (int i = 0; i < shipConfiguration.Generators.Count; i++)
        {
            // var generatorData = registry.GetGeneratorData(shipConfiguration.Generators[i].id);
            GeneratorData generatorData = shipConfiguration.Generators[i];
            // ...
            GameObject generatorInstance = InstantiateModule(generatorData.model, generatorMountPoints[i].transform, isEditor);
            GeneratorController generatorController = generatorInstance.AddComponent<GeneratorController>();
            generatorController.Initialize(generatorData);
            generatorsSystem.AddModule(generatorController);
        }

    }
    
    private static GameObject InstantiateModule(GameObject prefab, Transform parent, bool isEditor)
    {
        if (isEditor)
        {
#if UNITY_EDITOR
            // Используем PrefabUtility для правильной работы в редакторе
            var instance = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            // Помечаем, чтобы не сохранять в сцене и не мешать
            // instance.hideFlags = HideFlags.HideAndDontSave;
            return instance;
#else
            return null;
#endif
        }
        else
        {
            // Обычный Instantiate для рантайма
            return Object.Instantiate(prefab, parent);
        }
    }
    
    private static void ClearExistingModules(ShipController shipInstance) {
        // if child count more than 0 destroy 0 child
        if (shipInstance.transform.childCount > 0)
        {
            for (int i = 0; i < shipInstance.transform.childCount; i++)
            {
                Object.DestroyImmediate(shipInstance.transform.GetChild(i).gameObject);
            }
        }

        
        // GeneratorMountPoint[] generatorMountPoints = shipInstance.GetComponentsInChildren<GeneratorMountPoint>();
        // foreach (var generatorMountPoint in generatorMountPoints)
        // {
        //     Object.DestroyImmediate(generatorMountPoint.transform.GetChild(0).gameObject);
        // }
        // ShieldMountPoint[] shieldMountPoints = shipInstance.GetComponentsInChildren<ShieldMountPoint>();
        // foreach (var shieldMountPoint in shieldMountPoints)
        // {
        //     Object.DestroyImmediate(shieldMountPoint.transform.GetChild(0).gameObject);
        // }
     }
}