using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MissionSelectScreen : Screen
{
    [SerializeField] private Button returnButton;
    [SerializeField] private Button startGameButton;
    [SerializeField] private UIManager uiManager; // Ссылка на главного менеджера

    void Start()
    {
        returnButton.onClick.AddListener(OnReturnClicked);
        startGameButton.onClick.AddListener(OnStartGameClicked);
    }

    private void OnReturnClicked()
    {
        uiManager.ShowScreen<MainMenuScreen>();
    }
    
    private void OnStartGameClicked()
    {
        ServiceLocator.Instance.Get<GameSession>().currentLevel = Resources.Load<LevelData>("Levels/Level_0");
        SceneManager.LoadSceneAsync("GameScene"); 
    }
}