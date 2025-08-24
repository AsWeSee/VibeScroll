// using UnityEngine;
// using UnityEngine.TestTools;
// using NUnit.Framework;
// using System.Collections;
// using System.Collections.Generic;

// public class ShipConfigurationTests
// {
//     [Test]
//     public void ShipConfiguration_HasAtLeastOneWeapon_EditorTest()
//     {
//         // Load all ship configurations from Resources
//         var shipConfigs = Resources.LoadAll<ShipConfiguration>("ShipConfigurations");
        
//         Assert.IsNotNull(shipConfigs, "No ship configurations found in Resources/ShipConfigurations");
//         Assert.Greater(shipConfigs.Length, 0, "No ship configurations loaded");
        
//         foreach (var config in shipConfigs)
//         {
//             Assert.IsNotNull(config, "Ship configuration is null");
//             Assert.IsNotNull(config.Weapons, "Weapons list is null");
//             Assert.Greater(config.Weapons.Count, 0, $"Ship configuration '{config.name}' has no weapons");
            
//             // Additional validation: check that each weapon reference is valid
//             for (int i = 0; i < config.Weapons.Count; i++)
//             {
//                 Assert.IsNotNull(config.Weapons[i], $"Weapon at index {i} in '{config.name}' is null");
//                 Assert.IsNotEmpty(config.Weapons[i].id, $"Weapon at index {i} in '{config.name}' has empty ID");
//             }
//         }
//     }
    
//     [Test]
//     public void ShipConfiguration_WeaponDataReferencesAreValid_EditorTest()
//     {
//         // Initialize the game registry for editor
//         var registry = GameRegistry.EditorInstance;
        
//         // Load all ship configurations
//         var shipConfigs = Resources.LoadAll<ShipConfiguration>("ShipConfigurations");
        
//         foreach (var config in shipConfigs)
//         {
//             foreach (var weaponRef in config.Weapons)
//             {
//                 // Try to get the weapon data from registry
//                 var weaponData = registry.GetWeaponData(weaponRef.id);
//                 Assert.IsNotNull(weaponData, $"Weapon data not found for ID '{weaponRef.id}' referenced in '{config.name}'");
                
//                 // Validate weapon data properties
//                 Assert.IsNotEmpty(weaponData.id, $"Weapon '{weaponData.name}' has empty ID");
//                 Assert.Greater(weaponData.damage, 0, $"Weapon '{weaponData.name}' has invalid damage");
//                 Assert.GreaterOrEqual(weaponData.cooldown, 0, $"Weapon '{weaponData.name}' has negative cooldown");
//             }
//         }
//     }
    
//     [Test]
//     public void ShipConfiguration_HullDataReferencesAreValid_EditorTest()
//     {
//         // Initialize the game registry for editor
//         var registry = GameRegistry.EditorInstance;
        
//         // Load all ship configurations
//         var shipConfigs = Resources.LoadAll<ShipConfiguration>("ShipConfigurations");
        
//         foreach (var config in shipConfigs)
//         {
//             Assert.IsNotNull(config.ShipHullData, $"Hull data is null in '{config.name}'");
            
//             // Try to get the hull data from registry
//             var hullData = registry.GetHullData(config.ShipHullData.id);
//             Assert.IsNotNull(hullData, $"Hull data not found for ID '{config.ShipHullData.id}' referenced in '{config.name}'");
            
//             // Validate hull data properties
//             Assert.IsNotEmpty(hullData.id, $"Hull '{hullData.name}' has empty ID");
//             Assert.Greater(hullData.hullPoints, 0, $"Hull '{hullData.name}' has invalid hull points");
//             Assert.Greater(hullData.maxSpeed, 0, $"Hull '{hullData.name}' has invalid max speed");
//             Assert.GreaterOrEqual(hullData.weaponSlots, 0, $"Hull '{hullData.name}' has negative weapon slots");
//         }
//     }
// } 