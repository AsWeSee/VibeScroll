// SceneBootstrap.cs
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class SceneBootstrap : MonoBehaviour
{
    [SerializeField] private DebugLaunchConfig debugConfig;
    private static bool _isInitialized = false;

    void Awake()
    {
        if (_isInitialized)
        {
            Destroy(gameObject);
            return;
        }

        _isInitialized = true;
        DontDestroyOnLoad(gameObject);

        InitializePersistentServices();
    }

    void Start()
    {
#if UNITY_EDITOR
        if (debugConfig != null && debugConfig.overrideNormalBoot)
        {
            LaunchDebugMode();
            return; // Важно, чтобы не загрузить меню после этого
        }
#endif
        // Если дебаг-конфиг не активен, идем по нормальному пути
        LaunchNormalMode();
    }
    

    private void InitializePersistentServices()
    {
        Debug.Log("Initializing and registering persistent services...");

        // 1. Создаем экземпляры сервисов
        // var saveLoadService = new JsonSaveLoadService();
        GameRegistry gameRegistry = new GameRegistry(); // Наш реестр SO-данных. Он должен загрузить все SO
        EntityFactory entityFactory = FindAnyObjectByType<EntityFactory>();

        ServiceLocator.Instance.Register(gameRegistry);
        ServiceLocator.Instance.Register(entityFactory);

        gameRegistry.Initialize();
        entityFactory.Initialize();
        
        Debug.Log("All services registered.");
    }

    private void LaunchDebugMode()
    {
        Debug.LogWarning("!!! OVERRIDE BOOT: Launching with Debug Config !!! Loading scene "  + debugConfig.sceneToLoad);

        // Получаем сервис GameSession из локатора
        // var gameSession = ServiceLocator.Get<GameSession>();
        // var saveLoadService = ServiceLocator.Get<SaveLoadService>();

        // Настраиваем состояние сессии на основе дебаг-конфига
        // Может быть, мы хотим симулировать загрузку сохранения?
        var debugGameSession = new GameSession();
        debugGameSession.currency = debugConfig.startingCurrency;
        debugGameSession.PlayerName = "Debug Player";
        debugGameSession.LoadShipConfiguration(debugConfig.shipId);
        debugGameSession.currentLevel = debugConfig.levelData;
        
        ServiceLocator.Instance.Register(debugGameSession);

        Debug.Log($"Debug Mode: Starting with ship '{debugConfig.shipId}' and {debugConfig.startingCurrency} currency.");

        // Загружаем целевую сцену
        SceneManager.LoadScene(debugConfig.sceneToLoad);
    }

    private void LaunchNormalMode()
    {
        Debug.Log("Normal Boot: Loading MainMenu.");
        // В нормальном режиме GameSession будет пустой.
        // Меню само попросит SaveLoadService загрузить данные, когда игрок нажмет "Загрузить",
        // или создаст новые, когда игрок нажмет "Новая игра".
        SceneManager.LoadScene("MainMenu");
    }
}