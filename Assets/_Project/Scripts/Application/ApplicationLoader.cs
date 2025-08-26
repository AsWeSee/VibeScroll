using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

public static class ApplicationLoader
{
    public static DebugLaunchConfig ActiveConfig { get; private set; }
    public static bool IsTestRunnerActive { get; set; }

    //Этот метод вызывается в самом начале инициализации юнити, поэтому всё статическое сбрасывается тут чтобы поддерживать reload domain
    //https://docs.unity3d.com/ScriptReference/RuntimeInitializeOnLoadMethodAttribute.html
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ResetStatics()
    {
        Debug.Log("--- ApplicationLoader: 1) Resetting all static state ---");
        // Сбрасываем все наши синглтоны и статические данные
        ServiceLocator.FullReset();
        // if (GameEvents.Instance != null)
        // {
        //     GameEvents.Instance.ClearAllListeners(); // Если есть статические события
        // }
        // и т.д.
    }

    // Этот метод будет вызван очень рано, до GameInitializer
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    private static void FindActiveDebugConfig()
    {
        Debug.Log("--- ApplicationLoader: 2) FindActiveDebugConfig ---");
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


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializePersistentServices()
    {
        Debug.Log("--- ApplicationLoader: 3) Initializing and registering persistent services ---");

        // 1. Создаем и регистрируем "чистые" C# сервисы
        // Здесь мы ещё не можем использовать FindObjectOfType, так как сцены еще нет.
        // Поэтому ServiceLocator должен уметь создавать себя сам.
        ServiceLocator locator = ServiceLocator.Instance; // Это вызовет ленивую инициализацию синглтона

        // 1. Создаем экземпляры сервисов которые не являются MonoBehaviour
        // Если domain остался прежним то объект уже создан, но его лучше инициализировать заново чтобы обновить ссылки на ресурсы
        // var saveLoadService = new JsonSaveLoadService();
        GameRegistry gameRegistry = locator.GetGlobal<GameRegistry>();
        if (gameRegistry == null)
        {
            gameRegistry = new GameRegistry(); // Наш реестр SO-данных. Он должен загрузить все SO
            locator.RegisterGlobal(gameRegistry);
        }
        gameRegistry.Initialize();


        // Тесты сами определяю какие сцены загружать
        if (IsTestRunnerActive)
        {
            Debug.LogWarning("--- ApplicationLoader: Test Runner is active, skipping ---");
            return;
        }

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
        // debugGameSession.currency = ActiveConfig.startingCurrency;
        debugGameSession.PlayerName = "Debug Player";
        debugGameSession.currentShipConfiguration = ActiveConfig.debugPlayerShipConfig;

        ServiceLocator.Instance.RegisterGlobal(debugGameSession);

        Debug.Log($"Debug Mode: Starting with ship '{ActiveConfig.debugPlayerShipConfig.name}'");
        // Debug.Log($"Debug Mode: Starting with ship '{ActiveConfig.debugPlayerShipConfig.name}' and {ActiveConfig.startingCurrency} currency.");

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
        if (IsTestRunnerActive)
        {
            var gameSession = ServiceLocator.Instance.GetGlobal<GameSession>();
            if (gameSession != null)
            {
                gameSession.currentLevelIndex = -1;
            }
        }
        else
        {
            ServiceLocator.Instance.GetGlobal<GameSession>().currentLevelIndex = levelIndex;
        }
        ServiceLocator.ResetLocal();

        LoadSceneMode loadSceneMode;
        if (IsTestRunnerActive)
        {
            loadSceneMode = LoadSceneMode.Additive;
        }
        else
        {
            loadSceneMode = LoadSceneMode.Single;
        }

        SceneManager.LoadScene("GameSceneContext", loadSceneMode);
    }

    public static void LoadMainMenu()
    {
        if (IsTestRunnerActive)
        {
            var gameSession = ServiceLocator.Instance.GetGlobal<GameSession>();
            if (gameSession != null)
            {
                gameSession.currentLevelIndex = -1;
            }
        }
        else
        {
            ServiceLocator.Instance.GetGlobal<GameSession>().currentLevelIndex = -1;
        }

        LoadSceneMode loadSceneMode;
        if (IsTestRunnerActive)
        {
            loadSceneMode = LoadSceneMode.Additive;
        }
        else
        {
            loadSceneMode = LoadSceneMode.Single;
        }

        SceneManager.LoadScene("MainMenu", loadSceneMode);
    }
}