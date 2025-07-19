using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private List<Screen> _screens;
    private Screen _currentScreen;


    private void Awake()
    {
        ServiceLocator.Instance.RegisterLocal(this);
    }

    private void Start()
    {
        foreach (var screen in _screens)
        {
            screen.Hide();
        }
        ShowScreen<MainMenuScreen>();
    }

    public void ShowScreen<T>() where T : Screen
    {
        var screenToShow = _screens.First(screen => screen is T);
        if (screenToShow == null)
        {
            Debug.LogError($"Screen {typeof(T).Name} not found");
            return;
        }

        _currentScreen?.Hide();
        _currentScreen = screenToShow;
        _currentScreen?.Show();
    }

    
}