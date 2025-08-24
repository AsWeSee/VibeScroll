using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NewGameScreen : Screen
{
    [SerializeField] private Button returnButton;
    [SerializeField] private Button startGameButton;
    [SerializeField] private UIManager uiManager; 


    [SerializeField] private TMP_InputField playerNameInput;
    [SerializeField] private TMP_Dropdown difficultyDropdown;
    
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
        GameSession newGameSession = new GameSession() {
            PlayerName = playerNameInput.text,
            GameDifficulty = (Difficulty)difficultyDropdown.value,
            currency = 1000
        };
        newGameSession.LoadShipConfiguration("hull1_fighter");
        
        ServiceLocator.Instance.RegisterGlobal(newGameSession);
        
        uiManager.ShowScreen<MissionSelectScreen>();

    }
}