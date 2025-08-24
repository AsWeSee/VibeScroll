// using UnityEngine;
// using UnityEngine.TestTools;
// using NUnit.Framework;
// using System.Collections;
// using UnityEngine.SceneManagement;
// using UnityEngine.UI;

public static class TestSetupHelper
{
    // /// <summary>
    // /// Sets up a clean test environment by loading the main menu scene
    // /// </summary>
    // public static IEnumerator SetupMainMenuScene()
    // {
    //     // Load the main menu scene
    //     SceneManager.LoadScene("MainMenu");
    //     yield return new WaitForSeconds(0.5f); // Wait for scene to load
        
    //     // Verify the scene loaded correctly
    //     Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name, "MainMenu scene not loaded");
    // }
    
    // /// <summary>
    // /// Navigates through the menu system to start a new game
    // /// </summary>
    // public static IEnumerator NavigateToGameStart()
    // {
    //     // Find the UI manager
    //     var uiManager = Object.FindFirstObjectByType<UIManager>();
    //     Assert.IsNotNull(uiManager, "UIManager not found in MainMenu scene");
        
    //     // Navigate to new game screen
    //     uiManager.ShowScreen<NewGameScreen>();
    //     yield return new WaitForSeconds(0.1f);
        
    //     // Click start game button
    //     var newGameScreen = Object.FindFirstObjectByType<NewGameScreen>();
    //     Assert.IsNotNull(newGameScreen, "NewGameScreen not found");
        
    //     var startGameButton = newGameScreen.GetComponentInChildren<Button>();
    //     Assert.IsNotNull(startGameButton, "Start Game button not found");
    //     startGameButton.onClick.Invoke();
    //     yield return new WaitForSeconds(0.1f);
        
    //     // Click mission start button
    //     var missionSelectScreen = Object.FindFirstObjectByType<MissionSelectScreen>();
    //     Assert.IsNotNull(missionSelectScreen, "MissionSelectScreen not found");
        
    //     var missionStartButton = missionSelectScreen.GetComponentInChildren<Button>();
    //     Assert.IsNotNull(missionStartButton, "Mission Start button not found");
    //     missionStartButton.onClick.Invoke();
        
    //     // Wait for scene transition
    //     yield return new WaitForSeconds(2f);
        
    //     // Verify we're in the game scene
    //     Assert.AreEqual("GameSceneContext", SceneManager.GetActiveScene().name, "Game scene not loaded");
        
    //     // Wait a bit more for the level to fully load
    //     yield return new WaitForSeconds(1f);
    // }
    
    // /// <summary>
    // /// Finds and validates the player ship in the game scene
    // /// </summary>
    // public static ShipController FindAndValidatePlayerShip()
    // {
    //     // Find the player ship with PlayerInputController
    //     var playerInputController = Object.FindFirstObjectByType<PlayerInputController>();
    //     Assert.IsNotNull(playerInputController, "PlayerInputController not found in game scene");
        
    //     // Verify the ship has a ShipController component
    //     var shipController = playerInputController.GetComponent<ShipController>();
    //     Assert.IsNotNull(shipController, "ShipController not found on player ship");
        
    //     // Verify the ship has a ship configuration
    //     Assert.IsNotNull(shipController.shipConfiguration, "Ship configuration not set on player ship");
        
    //     return shipController;
    // }
    
    // /// <summary>
    // /// Validates that a ship has all required components
    // /// </summary>
    // public static void ValidateShipComponents(ShipController shipController)
    // {
    //     Assert.IsNotNull(shipController, "ShipController is null");
        
    //     // Verify all required systems are present
    //     var weaponSystem = shipController.GetComponent<WeaponSystem>();
    //     Assert.IsNotNull(weaponSystem, "WeaponSystem not found on ship");
        
    //     var shieldSystem = shipController.GetComponent<ShieldSystem>();
    //     Assert.IsNotNull(shieldSystem, "ShieldSystem not found on ship");
        
    //     var generatorsSystem = shipController.GetComponent<GeneratorsSystem>();
    //     Assert.IsNotNull(generatorsSystem, "GeneratorsSystem not found on ship");
        
    //     var healthSystem = shipController.GetComponent<HealthSystem>();
    //     Assert.IsNotNull(healthSystem, "HealthSystem not found on ship");
        
    //     var movementSystem = shipController.GetComponent<MovementSystem>();
    //     Assert.IsNotNull(movementSystem, "MovementSystem not found on ship");
        
    //     // Verify physics components
    //     var rigidbody = shipController.GetComponent<Rigidbody>();
    //     Assert.IsNotNull(rigidbody, "Rigidbody not found on ship");
        
    //     var collider = shipController.GetComponent<Collider>();
    //     Assert.IsNotNull(collider, "Collider not found on ship");
        
    //     // Verify ship configuration has weapons
    //     Assert.Greater(shipController.shipConfiguration.Weapons.Count, 0, "Ship has no weapons");
    // }
} 