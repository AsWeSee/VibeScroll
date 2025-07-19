using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

public static class ApplicationLoader
{
    private static bool _servicesInitialized = false;
    private const string BOOTSTRAP_SCENE_NAME = "BootstrapScene";


    public static DebugLaunchConfig ActiveConfig { get; private set; }

    // Этот метод будет вызван очень рано, до GameInitializer
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    private static void FindActiveDebugConfig()
    {
        // Выполняем это только в редакторе Unity
#if UNITY_EDITOR
        // Загружаем все ассеты типа DebugLaunchConfig из проекта
        var allConfigs = UnityEditor.AssetDatabase.FindAssets("t:DebugLaunchConfig") // UnityEditor.AssetDatabase для поиска ассетов. Это работает только в редакторе
            .Select(guid => UnityEditor.AssetDatabase.GUIDToAssetPath(guid))
            .Select(path => UnityEditor.AssetDatabase.LoadAssetAtPath<DebugLaunchConfig>(path))
            .ToList();
            
        // Находим первый, у которого стоит галочка isEnabled
        ActiveConfig = allConfigs.FirstOrDefault(config => config.overrideNormalBoot);

        if (ActiveConfig != null)
        {
            Debug.LogWarning($"--- DEBUG LAUNCH ACTIVE --- \nLoading scene: '{ActiveConfig.levelIndex}' with config '{ActiveConfig.name}'");
        }
#endif
    }

    //Все статические классы сбрасываются здесь
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ResetStatics()
    {
        Debug.Log("--- Resetting all static state ---");
        // Сбрасываем все наши синглтоны и статические данные
        ServiceLocator.FullReset();
        // if (GameEvents.Instance != null)
        // {
        //     GameEvents.Instance.ClearAllListeners(); // Если есть статические события
        // }
        // и т.д.
    }


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializePersistentServices()
    {
        // Если мы входим в Play Mode второй раз (без Reload Domain),
        // этот флаг предотвратит повторную инициализацию.
        if (_servicesInitialized)
        {
            Debug.Log("ApplicationLoader: Services already initialized, skipping");
            return;
        }

        Debug.Log("Initializing and registering persistent services...");

        // 1. Создаем и регистрируем "чистые" C# сервисы
        // Здесь мы уже не можем использовать FindObjectOfType, так как сцены еще нет.
        // Поэтому ServiceLocator должен уметь создавать себя сам.
        ServiceLocator locator = ServiceLocator.Instance; // Это вызовет ленивую инициализацию синглтона

        // 1. Создаем экземпляры сервисов которые не являются MonoBehaviour
        // var saveLoadService = new JsonSaveLoadService();
        GameRegistry gameRegistry = new GameRegistry(); // Наш реестр SO-данных. Он должен загрузить все SO
        locator.RegisterGlobal(gameRegistry);

        gameRegistry.Initialize();

        // 5. Устанавливаем флаг, что все готово, и добавляем сброс для Play Mode
        _servicesInitialized = true;

        // 6. Подписываемся на сброс, чтобы _servicesInitialized стал false при выходе
        // Это более надежно, чем сбрасывать его в StaticStateResetter, 
        // так как он теперь сам отвечает за свой флаг.
        Application.quitting += () => _servicesInitialized = false;

        Debug.Log("--- APPLICATION INITIALIZATION COMPLETE ---");
        if (ActiveConfig != null && ActiveConfig.overrideNormalBoot)
        {
            LaunchDebugMode();
        }
        else
        {
            LaunchNormalMode();
        }
    }


    private static void LaunchDebugMode()
    {
        // Получаем сервис GameSession из локатора
        // var gameSession = ServiceLocator.Get<GameSession>();
        // var saveLoadService = ServiceLocator.Get<SaveLoadService>();

        // Настраиваем состояние сессии на основе дебаг-конфига
        // Может быть, мы хотим симулировать загрузку сохранения?
        var debugGameSession = new GameSession();
        debugGameSession.currency = ActiveConfig.startingCurrency;
        debugGameSession.PlayerName = "Debug Player";
        debugGameSession.currentShipConfiguration = ActiveConfig.debugPlayerShipConfig;

        ServiceLocator.Instance.RegisterGlobal(debugGameSession);

        Debug.Log($"Debug Mode: Starting with ship '{ActiveConfig.debugPlayerShipConfig.name}' and {ActiveConfig.startingCurrency} currency.");

        // Загружаем целевую сцену
        LoadLevel(ActiveConfig.levelIndex);
    }

    private static void LaunchNormalMode()
    {
        Debug.Log("Normal Boot: Loading MainMenu.");
        // Если у игрока есть сохраненные данные, то загружаем последнее сохранение чтобы показать его корабль на фоне главного меню и отобразить кнопку продолжить
        GameSession gameSession;
        // if(saveLoadService.HasSavedData())
        // {
        //     gameSession = saveLoadService.LoadGameSession();
        // }
        // else
        // {
            gameSession = new GameSession();
        // }
        ServiceLocator.Instance.RegisterGlobal(gameSession);

        LoadMainMenu();
    }

    public static void LoadLevel(int levelIndex)
    {
        ServiceLocator.Instance.GetGlobal<GameSession>().currentLevelIndex = levelIndex;
        ServiceLocator.ResetLocal();
        SceneManager.LoadScene("GameSceneContext");
    }

    public static void LoadMainMenu()
    {
        ServiceLocator.Instance.GetGlobal<GameSession>().currentLevelIndex = -1;
        SceneManager.LoadScene("MainMenu");
    }
}