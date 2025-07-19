using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;


public class LevelController : MonoBehaviour
{
    [SerializeField] private LevelData levelData;
    private GameSession _gameSession;
    private EntityFactory _entityFactory;

    void Awake()
    {
        _gameSession = ServiceLocator.Instance.GetGlobal<GameSession>();
        ServiceLocator.Instance.RegisterLocal(this);
    }

    async void Start()
    {
        Debug.Log("LevelController Start");

        _entityFactory = ServiceLocator.Instance.GetLocal<EntityFactory>();

        // Load scene asynchronously
        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync("Level_" + _gameSession.currentLevelIndex, LoadSceneMode.Additive);
        
        // Wait for the scene to load
        await asyncOperation;

        ShipController playerShip = FindFirstObjectByType<PlayerInputController>().GetComponent<ShipController>();
        playerShip.shipConfiguration = _gameSession.currentShipConfiguration;
        ShipBuilder.FillShipInGame(playerShip, playerShip.shipConfiguration);
        
        // Now you can safely use FindAllObjectsByType
        // var objectsInLoadedScene = FindObjectsByType<ShipController>(FindObjectsSortMode.None);
        // foreach(ShipController shipController in objectsInLoadedScene){
        //     _entityFactory.FillShip(shipController);
        // }

        //ShipController playerShip = _entityFactory.CreatePlayerShip(_gameSession.currentShipConfiguration);

        // load current level
        // levelData = Resources.Load<LevelData>("Levels/Level_" + _gameSession.currentLevel);
        // levelData = Resources.Load<LevelData>("Levels/Level_" + _gameSession.currentLevelIndex);
        // foreach(LevelShipEntity entity in levelData.LevelShipEntity){

        //     ShipController enemyObject = _entityFactory.CreateAIControlledShip(entity.shipConfiguration, entity.aiInputController);
        //     enemyObject.transform.position = entity.initialPosition;
        //     enemyObject.transform.rotation = entity.initialRotation;
        // }

    }
}
