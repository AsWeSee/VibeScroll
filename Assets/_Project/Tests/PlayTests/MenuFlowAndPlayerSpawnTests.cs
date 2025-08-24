using UnityEngine;
using UnityEngine.TestTools;
using NUnit.Framework;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEditor.VersionControl;
using System.Reflection;

[TestFixture]
public class MenuFlowAndPlayerSpawnTests : IPrebuildSetup, IPostBuildCleanup
{
    public const string TEST_RUN_SYMBOL = "TEST_RUN";
    public void Setup()
    {
        Debug.Log("--- MenuFlowAndPlayerSpawnTests: IPrebuildSetup ---");
        ApplicationLoader.IsTestRunnerActive = true;
    }
    public void Cleanup()
    {
        Debug.Log("--- MenuFlowAndPlayerSpawnTests: IPostBuildCleanup ---");
        ApplicationLoader.IsTestRunnerActive = false;
    }

    // [SetUp]
    // public void Setup2()
    // {
    //     Debug.Log("--- MenuFlowAndPlayerSpawnTests: Setup2 ---");
    //     ApplicationLoader.IsTestRunnerActive = true;
    // }
    // [UnitySetUp]
    // public IEnumerator UnitySetUp()
    // {
    //     Debug.Log("--- MenuFlowAndPlayerSpawnTests: UnitySetUp ---");
    //     ApplicationLoader.IsTestRunnerActive = true;
    //     yield return null;
    // }

    [UnityTest]
    public IEnumerator test_4()
    {
        Debug.Log("test_3");
        yield return null;
    }

    // Get the serialized newGameButton via reflection
    Button GetPrivateButtonField(object target, string fieldName)
    {
        var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        Assert.IsNotNull(field, $"Could not find '{fieldName}' field via reflection");
        var button = field.GetValue(target) as Button;
        Assert.IsNotNull(button, $"{fieldName} is null");
        return button;
    }

    [UnityTest]
    public IEnumerator MenuFlow_NewGameToMissionSelect_PlayModeTest()
    {
        // Load Main Menu
        ApplicationLoader.LoadMainMenu();
        yield return new WaitForSeconds(0.1f);
        
        // Check UIManager and Main Menu loaded
        var uiManager = Object.FindFirstObjectByType<UIManager>();
        Assert.IsNotNull(uiManager, "UIManager not found in MainMenu scene");
        var mainMenuScreen = Object.FindFirstObjectByType<MainMenuScreen>();
        Assert.IsNotNull(mainMenuScreen, "MainMenuScreen not found");

        // Check open new game ui
        Button newGameButton = GetPrivateButtonField(mainMenuScreen, "newGameButton");
        Assert.IsTrue(newGameButton.gameObject.activeInHierarchy, "NewGame button is not active");
        newGameButton.onClick.Invoke();
        yield return new WaitForSeconds(0.1f);

        NewGameScreen newGameScreen = Object.FindFirstObjectByType<NewGameScreen>();
        Assert.IsTrue(newGameScreen.gameObject.activeInHierarchy, "NewGameScreen is not active");

        // Check open mission screen
        Button startGameButton = GetPrivateButtonField(newGameScreen, "startGameButton");
        Assert.IsTrue(startGameButton.gameObject.activeInHierarchy, "StartGame button is not active");
        startGameButton.onClick.Invoke();
        yield return new WaitForSeconds(0.1f);

        MissionSelectScreen missionSelectScreen = Object.FindFirstObjectByType<MissionSelectScreen>();
        Assert.IsTrue(missionSelectScreen.gameObject.activeInHierarchy, "MissionSelectScreen is not active");

        // Check loading first mission
        Button missionStartButton = GetPrivateButtonField(missionSelectScreen, "startGameButton");
        Assert.IsTrue(missionStartButton.gameObject.activeInHierarchy, "MissionStart button is not active");
        missionStartButton.onClick.Invoke();
        yield return new WaitForSeconds(10.1f);

    }

    // [UnityTest]
    // public IEnumerator MenuFlow_NewGameToMissionSelect_PlayModeTest()
    // {
    //     // Setup main menu scene
    //     yield return TestSetupHelper.SetupMainMenuScene();

    //     // Find the UI manager
    //     var uiManager = Object.FindFirstObjectByType<UIManager>();
    //     Assert.IsNotNull(uiManager, "UIManager not found in MainMenu scene");

    //     // Find the main menu screen
    //     var mainMenuScreen = Object.FindFirstObjectByType<MainMenuScreen>();
    //     Assert.IsNotNull(mainMenuScreen, "MainMenuScreen not found");

    //     // Find the new game button
    //     var newGameButton = mainMenuScreen.GetComponentInChildren<Button>();
    //     Assert.IsNotNull(newGameButton, "New Game button not found");

    //     // Click the new game button
    //     newGameButton.onClick.Invoke();
    //     yield return new WaitForSeconds(0.1f); // Wait for UI transition

    //     // Verify we're now on the new game screen
    //     var newGameScreen = Object.FindFirstObjectByType<NewGameScreen>();
    //     Assert.IsNotNull(newGameScreen, "NewGameScreen not found after clicking New Game");
    //     Assert.IsTrue(newGameScreen.gameObject.activeInHierarchy, "NewGameScreen is not active");

    //     // Find the start game button
    //     var startGameButton = newGameScreen.GetComponentInChildren<Button>();
    //     Assert.IsNotNull(startGameButton, "Start Game button not found");

    //     // Click the start game button
    //     startGameButton.onClick.Invoke();
    //     yield return new WaitForSeconds(0.1f); // Wait for UI transition

    //     // Verify we're now on the mission select screen
    //     var missionSelectScreen = Object.FindFirstObjectByType<MissionSelectScreen>();
    //     Assert.IsNotNull(missionSelectScreen, "MissionSelectScreen not found after clicking Start Game");
    //     Assert.IsTrue(missionSelectScreen.gameObject.activeInHierarchy, "MissionSelectScreen is not active");
    // }

    // [UnityTest]
    // public IEnumerator MenuFlow_StartGameLoadsLevel_PlayModeTest()
    // {
    //     // Setup main menu scene
    //     yield return TestSetupHelper.SetupMainMenuScene();

    //     // Navigate to mission select screen
    //     var uiManager = Object.FindFirstObjectByType<UIManager>();
    //     uiManager.ShowScreen<NewGameScreen>();
    //     yield return new WaitForSeconds(0.1f);

    //     var newGameScreen = Object.FindFirstObjectByType<NewGameScreen>();
    //     var startGameButton = newGameScreen.GetComponentInChildren<Button>();
    //     startGameButton.onClick.Invoke();
    //     yield return new WaitForSeconds(0.1f);

    //     // Now click start on mission select screen
    //     var missionSelectScreen = Object.FindFirstObjectByType<MissionSelectScreen>();
    //     var missionStartButton = missionSelectScreen.GetComponentInChildren<Button>();
    //     missionStartButton.onClick.Invoke();

    //     // Wait for scene transition
    //     yield return new WaitForSeconds(1f);

    //     // Verify we're now in the game scene
    //     Assert.AreEqual("GameSceneContext", SceneManager.GetActiveScene().name, "Game scene not loaded");
    // }

    // [UnityTest]
    // public IEnumerator PlayerShip_SpawnsWithController_PlayModeTest()
    // {
    //     // Setup main menu scene and navigate to game start
    //     yield return TestSetupHelper.SetupMainMenuScene();
    //     yield return TestSetupHelper.NavigateToGameStart();

    //     // Find and validate the player ship
    //     var shipController = TestSetupHelper.FindAndValidatePlayerShip();

    //     // Verify the ship has required components
    //     var weaponSystem = shipController.GetComponent<WeaponSystem>();
    //     Assert.IsNotNull(weaponSystem, "WeaponSystem not found on player ship");

    //     var movementSystem = shipController.GetComponent<MovementSystem>();
    //     Assert.IsNotNull(movementSystem, "MovementSystem not found on player ship");

    //     var healthSystem = shipController.GetComponent<HealthSystem>();
    //     Assert.IsNotNull(healthSystem, "HealthSystem not found on player ship");

    //     // Verify the ship has at least one weapon (from the configuration)
    //     Assert.Greater(shipController.shipConfiguration.Weapons.Count, 0, "Player ship has no weapons");

    //     // Verify the ship is positioned in the scene
    //     Assert.AreNotEqual(Vector3.zero, shipController.transform.position, "Player ship is at zero position");
    // }

    // [UnityTest]
    // public IEnumerator PlayerShip_HasValidComponents_PlayModeTest()
    // {
    //     // Setup main menu scene and navigate to game start
    //     yield return TestSetupHelper.SetupMainMenuScene();
    //     yield return TestSetupHelper.NavigateToGameStart();

    //     // Find and validate the player ship
    //     var shipController = TestSetupHelper.FindAndValidatePlayerShip();

    //     // Validate all ship components
    //     TestSetupHelper.ValidateShipComponents(shipController);
    // }

    // [Test]
    // public void GameSession_LoadsShipConfiguration_EditorTest()
    // {
    //     // Create a new game session
    //     var gameSession = new GameSession();

    //     // Initialize the game registry
    //     var registry = GameRegistry.EditorInstance;

    //     // Load a ship configuration
    //     gameSession.LoadShipConfiguration("hull1_fighter");

    //     // Verify the ship configuration was loaded
    //     Assert.IsNotNull(gameSession.currentShipConfiguration, "Ship configuration not loaded");
    //     Assert.AreEqual("hull1_fighter", gameSession.currentShipConfiguration.ConfigId, "Wrong ship configuration loaded");

    //     // Verify the configuration has weapons
    //     Assert.Greater(gameSession.currentShipConfiguration.Weapons.Count, 0, "Loaded ship configuration has no weapons");
    // }

    // [UnityTest]
    // public IEnumerator PlayerShip_ConfigurationIsApplied_PlayModeTest()
    // {
    //     // Setup main menu scene and navigate to game start
    //     yield return TestSetupHelper.SetupMainMenuScene();
    //     yield return TestSetupHelper.NavigateToGameStart();

    //     // Find and validate the player ship
    //     var shipController = TestSetupHelper.FindAndValidatePlayerShip();

    //     // Verify the ship configuration is properly applied
    //     var weaponSystem = shipController.GetComponent<WeaponSystem>();
    //     Assert.IsNotNull(weaponSystem, "WeaponSystem not found");

    //     // Verify weapon modules are added to the weapon system
    //     Assert.GreaterOrEqual(weaponSystem.weaponModules.Count, 0, "No weapon modules in weapon system");

    //     // Verify the ship has the correct configuration
    //     Assert.AreEqual("hull1_fighter", shipController.shipConfiguration.ConfigId, "Wrong ship configuration applied");

    //     // Verify the ship has the correct hull data
    //     Assert.IsNotNull(shipController.shipConfiguration.ShipHullData, "Hull data not set");
    //     Assert.AreEqual("hull1", shipController.shipConfiguration.ShipHullData.id, "Wrong hull data applied");
    // }


    // [UnityTearDown]
    // public IEnumerator UnityTearDown()
    // {
    //     Debug.Log("--- TestsBase: UnityTearDown ---");
    //     ApplicationLoader.IsTestRunnerActive = false;
    //     yield return null;
    // }
    [TearDown]
    public void TearDown()
    {
        Debug.Log("--- TestsBase: TearDown ---");
        // ApplicationLoader.IsTestRunnerActive = false;
    }
}