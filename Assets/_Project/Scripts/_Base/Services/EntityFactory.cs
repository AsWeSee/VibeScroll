using UnityEngine;
using UnityEngine.Assertions;


public class EntityFactory : MonoBehaviour, IService
{
    [Header("Player")]
    [SerializeField] private ShipController  _playerPrefab;
    public ShipController PlayerPrefab => _playerPrefab;

    [Header("Enemies")]
    [SerializeField] private ShipController _aiPrefab;
    public ShipController AiPrefab => _aiPrefab;

    private GameRegistry _gameRegistry;
    public void Initialize()
    {
        _gameRegistry = ServiceLocator.Instance.Get<GameRegistry>();
    }

    public ShipController CreatePlayerShip(ShipConfiguration config)
    {
        ShipController playerShip = Instantiate(_playerPrefab);
        FillShip(playerShip, config);
        return playerShip;
    }
    public ShipController CreateAIControlledShip(ShipConfiguration config, AiInputController aiInputController)
    {
        ShipController aiShip = Instantiate(_aiPrefab);
        FillShip(aiShip, config);
        // Устанавливаем AI
        // aiShip.GetComponent<AiInputController>().Initialize(aiInputController);
        return aiShip;
    }
    public void FillShip(ShipController shipInstance, ShipConfiguration savedData)
    {
        HealthSystem healthSystem = shipInstance.GetComponent<HealthSystem>();
        Assert.IsNotNull(healthSystem, "HealthSystem is null");

        healthSystem.Initialize(savedData.ShipHull.hullPoints);

        foreach (var weapon in savedData.Weapons)
        {
            WeaponData weaponData = _gameRegistry.GetWeaponData(weapon.id);
            GameObject weaponObject = Instantiate(weaponData.prefab);
            weaponObject.transform.parent = shipInstance.transform;
            weaponObject.transform.localPosition = Vector3.zero;
            weaponObject.transform.localRotation = Quaternion.identity;
        }

        foreach (var generator in savedData.Generators)
        {
            GeneratorData generatorData = _gameRegistry.GetGeneratorData(generator.id);
            GameObject generatorObject = Instantiate(generatorData.prefab);
            generatorObject.transform.parent = shipInstance.transform;
            generatorObject.transform.localPosition = Vector3.zero;
            generatorObject.transform.localRotation = Quaternion.identity;
        }

        foreach (var shield in savedData.Shields)
        {
            ShieldData shieldData = _gameRegistry.GetShieldData(shield.id);
            GameObject shieldObject = Instantiate(shieldData.prefab);
            shieldObject.transform.parent = shipInstance.transform;
            shieldObject.transform.localPosition = Vector3.zero;
            shieldObject.transform.localRotation = Quaternion.identity;
        }
    }
}