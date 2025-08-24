# VibeScroll Test Suite

This directory contains comprehensive tests for the VibeScroll game, covering both editor and play mode testing.

## Test Categories

### 1. Ship Configuration Tests (`ShipConfigurationTests.cs`)
**Editor Mode Tests** - Validate ship configuration data integrity:

- **ShipConfiguration_HasAtLeastOneWeapon_EditorTest**: Ensures all ship configurations have at least one weapon
- **ShipConfiguration_WeaponDataReferencesAreValid_EditorTest**: Validates that weapon references in ship configurations point to valid weapon data
- **ShipConfiguration_HullDataReferencesAreValid_EditorTest**: Validates that hull references in ship configurations point to valid hull data

### 2. Menu Flow and Player Spawn Tests (`MenuFlowAndPlayerSpawnTests.cs`)
**Play Mode Tests** - Test the complete game flow from menu to player ship spawning:

- **MenuFlow_NewGameToMissionSelect_PlayModeTest**: Tests navigation through the menu system
- **MenuFlow_StartGameLoadsLevel_PlayModeTest**: Tests that starting a new game loads the correct scene
- **PlayerShip_SpawnsWithController_PlayModeTest**: Tests that a player ship spawns with all required components
- **PlayerShip_HasValidComponents_PlayModeTest**: Validates that the player ship has all required systems and components
- **PlayerShip_ConfigurationIsApplied_PlayModeTest**: Tests that ship configurations are properly applied to spawned ships
- **GameSession_LoadsShipConfiguration_EditorTest**: Tests ship configuration loading in the game session

### 3. Test Setup Helper (`TestSetupHelper.cs`)
Utility class providing common test setup functionality:

- `SetupMainMenuScene()`: Loads and validates the main menu scene
- `NavigateToGameStart()`: Navigates through the menu system to start a new game
- `FindAndValidatePlayerShip()`: Finds and validates the player ship in the game scene
- `ValidateShipComponents()`: Validates that a ship has all required components

## Running the Tests

### In Unity Editor:
1. Open the **Test Runner** window: `Window > General > Test Runner`
2. Select the **PlayMode** or **EditMode** tab depending on which tests you want to run
3. Click **Run All** to run all tests, or select specific tests to run individually

### From Command Line:
```bash
# Run all tests
Unity.exe -batchmode -quit -projectPath "path/to/VibeScroll" -runTests -testPlatform PlayMode -testResults "test-results.xml"

# Run specific test assembly
Unity.exe -batchmode -quit -projectPath "path/to/VibeScroll" -runTests -testPlatform EditMode -testFilter "ShipConfigurationTests" -testResults "test-results.xml"
```

## Test Requirements

### For Play Mode Tests:
- MainMenu scene must be in the build settings
- GameSceneContext scene must be in the build settings
- All required UI components must be properly set up in the MainMenu scene
- Player ship prefab must be properly configured

### For Editor Mode Tests:
- Ship configurations must be in `Resources/ShipConfigurations/`
- Weapon data must be in `Resources/Weapons/`
- Hull data must be in `Resources/Hulls/`
- GameRegistry must be properly initialized

## Test Data Validation

The tests validate:
- Ship configurations have at least one weapon
- All weapon references point to valid weapon data
- All hull references point to valid hull data
- Player ships spawn with all required components
- Menu navigation works correctly
- Scene transitions work as expected

## Troubleshooting

### Common Issues:
1. **Tests fail to find UI components**: Ensure all UI elements are properly set up in the MainMenu scene
2. **Scene loading issues**: Verify all required scenes are in the build settings
3. **Missing ship configurations**: Ensure ship configurations are in the correct Resources folder
4. **Component validation failures**: Check that ship prefabs have all required components

### Debug Tips:
- Use `Debug.Log()` in tests to output additional information
- Check the Unity Console for error messages during test execution
- Verify that the Test Runner window shows the correct test results 