using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ShipConfiguration))]
public class ShipConfigurationEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        // что должно происходить по нажатию на эту кнопку. Берём из контроллера конфигурацию. спавним префабы в нужных позициях
        if(GUILayout.Button("Fill Ship"))
        {
            // var controller = target as ShipController;
            
            // if (controller.shipConfiguration != null)
            // {
            //     // Вызываем наш метод сборки для редактора
            //     ShipBuilder.FillShipInEditor(controller, controller.shipConfiguration);
            // }
        }

    // Add editable fields for everything in HullData
    // Assuming HullData has fields like: id, prefab, health, armor, mass, etc.
    // We'll need to get the HullData from the ShipConfiguration and display its fields

    ShipConfiguration shipConfig = (ShipConfiguration)target;
    if (shipConfig.ShipHullData != null)
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Hull Data", EditorStyles.boldLabel);


        // prefab
        shipConfig.ShipHullData.slotsObject = (GameObject)EditorGUILayout.ObjectField("Prefab", shipConfig.ShipHullData.slotsObject, typeof(GameObject), false);

        // shipConfig.name
        // health
        // config.ShipHullData.health = EditorGUILayout.FloatField("Health", config.ShipHullData.health);

        // // armor
        // config.ShipHullData.armor = EditorGUILayout.FloatField("Armor", config.ShipHullData.armor);

        // // mass
        // config.ShipHullData.mass = EditorGUILayout.FloatField("Mass", config.ShipHullData.mass);

        // Add more fields here if HullData has more properties
        // For example:
        // config.ShipHullData.someOtherField = EditorGUILayout.???Field("Some Other Field", config.ShipHullData.someOtherField);

        EditorUtility.SetDirty(shipConfig.ShipHullData);
    }
    else
    {
        EditorGUILayout.HelpBox("No HullData assigned to this ShipConfiguration.", MessageType.Warning);
    }
    }
}
