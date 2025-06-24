using UnityEngine;
using UnityEngine.UI;

public class MainMenuScreen : Screen
{
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private UIManager uiManager; // Ссылка на главного менеджера

    void Start()
    {
        newGameButton.onClick.AddListener(OnNewGameClicked);
        exitButton.onClick.AddListener(OnExitClicked);
    }

    private void OnNewGameClicked()
    {
        // Делегируем открытие нового экрана менеджеру
        uiManager.ShowScreen<NewGameScreen>();
    }
    
    private void OnExitClicked()
    {
        Application.Quit();
    }
}