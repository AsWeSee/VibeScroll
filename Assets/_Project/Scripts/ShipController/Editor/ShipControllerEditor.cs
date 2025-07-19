using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ShipController))]
public class ShipControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        // что должно происходить по нажатию на эту кнопку. Берём из контроллера конфигурацию. спавним префабы в нужных позициях
        if(GUILayout.Button("Fill Ship"))
        {
            var controller = target as ShipController;
            
            if (controller.shipConfiguration != null)
            {
                // Вызываем наш метод сборки для редактора
                ShipBuilder.FillShipInEditor(controller, controller.shipConfiguration);
            }

        }
    }
}
