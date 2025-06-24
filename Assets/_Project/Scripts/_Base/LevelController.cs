using UnityEngine;


public class LevelController : MonoBehaviour
{
    [SerializeField] private LevelData levelData;
    private GameSession _gameSession;
    private EntityFactory _entityFactory;

    void Awake()
    {
    }

    void Start()
    {
        Debug.Log("LevelController Start");

        _gameSession = ServiceLocator.Instance.Get<GameSession>();
        _entityFactory = ServiceLocator.Instance.Get<EntityFactory>();
        
        ShipController playerShip = _entityFactory.CreatePlayerShip(_gameSession.currentShipConfiguration);

        // load current level
        // levelData = Resources.Load<LevelData>("Levels/Level_" + _gameSession.currentLevel);
        levelData = _gameSession.currentLevel;
        foreach(LevelShipEntity entity in levelData.LevelShipEntity){

            ShipController enemyObject = _entityFactory.CreateAIControlledShip(entity.shipConfiguration, entity.aiInputController);
            enemyObject.transform.position = entity.initialPosition;
            enemyObject.transform.rotation = entity.initialRotation;
        }

    }
}