using UnityEngine;
using UnityEngine.SceneManagement;

public static class BootstrapLoader
{
    // Имя твоей сцены-бутстрапа
    private const string BOOTSTRAP_SCENE_NAME = "BootstrapScene";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Initialize()
    {
#if UNITY_EDITOR
        // Этот метод будет вызван при запуске любой сцены в редакторе
        // Проверяем, не запущена ли уже наша BootstrapScene, чтобы избежать бесконечного цикла загрузки
        for (int i = 0; i < SceneManager.sceneCount; ++i)
        {
            if (SceneManager.GetSceneAt(i).name == BOOTSTRAP_SCENE_NAME)
            {
                // Бутстрап-сцена уже есть, ничего делать не нужно.
                return; 
            }
        }
        
        // Если мы дошли сюда, значит, бутстрап-сцены нет. Загружаем её.
        Debug.LogWarning($"AUTO-LOADING '{BOOTSTRAP_SCENE_NAME}'. This is a debug feature.");
        SceneManager.LoadScene(BOOTSTRAP_SCENE_NAME);
#endif
    }
}