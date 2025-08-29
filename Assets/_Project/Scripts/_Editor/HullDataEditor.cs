using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(HullData))]
public class HullDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // base.OnInspectorGUI();

        // // что должно происходить по нажатию на эту кнопку. Берём из контроллера конфигурацию. спавним префабы в нужных позициях
        // if (GUILayout.Button("Fill Ship"))
        // {
        //     // var controller = target as ShipController;

        //     // if (controller.shipConfiguration != null)
        //     // {
        //     //     // Вызываем наш метод сборки для редактора
        //     //     ShipBuilder.FillShipInEditor(controller, controller.shipConfiguration);
        //     // }
        // }
        HullData hullData = (HullData)target;

        EditorGUILayout.LabelField("Hull Data", EditorStyles.boldLabel);


        hullData.hullname = EditorGUILayout.TextField("Hull Name", hullData.hullname);
        hullData.description = EditorGUILayout.TextField("Description", hullData.description);
        hullData.icon = EditorGUILayout.TextField("Icon", hullData.icon);

        hullData.hullPoints = EditorGUILayout.IntField("Hull Points", hullData.hullPoints);
        hullData.maxSpeed = EditorGUILayout.IntField("Max Speed", hullData.maxSpeed);

        EditorGUI.BeginChangeCheck();
        hullData.slotsObject = (GameObject)EditorGUILayout.ObjectField("Slots Object", hullData.slotsObject, typeof(GameObject), false);

        if (EditorGUI.EndChangeCheck())
        {
            if (hullData.slotsObject != null)
            {
                WeaponMountPoint[] weaponMountPoints = hullData.slotsObject.GetComponentsInChildren<WeaponMountPoint>();
                GeneratorMountPoint[] generatorMountPoints = hullData.slotsObject.GetComponentsInChildren<GeneratorMountPoint>();
                ShieldMountPoint[] shieldMountPoints = hullData.slotsObject.GetComponentsInChildren<ShieldMountPoint>();

                hullData.weaponSlots = weaponMountPoints.Length;
                hullData.generatorSlots = generatorMountPoints.Length;
                hullData.shieldSlots = shieldMountPoints.Length;
            }
            else
            {
                hullData.weaponSlots = 0;
                hullData.generatorSlots = 0;
                hullData.shieldSlots = 0;
            }
        }

        EditorGUILayout.LabelField("Slot Counts (Auto-calculated)", EditorStyles.boldLabel);
        EditorGUI.BeginDisabledGroup(true);
        hullData.weaponSlots = EditorGUILayout.IntField("Weapon Slots", hullData.weaponSlots);
        hullData.generatorSlots = EditorGUILayout.IntField("Generator Slots", hullData.generatorSlots);
        hullData.shieldSlots = EditorGUILayout.IntField("Shield Slots", hullData.shieldSlots);
        EditorGUI.EndDisabledGroup();

        EditorUtility.SetDirty(hullData);
    }
}
