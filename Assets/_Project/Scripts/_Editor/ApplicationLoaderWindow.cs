using UnityEditor;
using UnityEngine;

public class ApplicationLoaderWindow : EditorWindow
{
    public DebugLaunchConfig debugLaunchConfig;


    // Add a menu item to open this window
    [MenuItem("Tools/Application Debug Loader")]
    public static void ShowWindow()
    {
        GetWindow<ApplicationLoaderWindow>("Application Debug Loader");
    }

    // OnGUI is called for rendering and handling GUI events
    void OnGUI()
    {

        // Use GUILayout to automatically arrange controls
        GUILayout.Label("Game Debug Settings", EditorStyles.boldLabel);

        // Field to select a DebugLaunchConfig asset
        debugLaunchConfig = (DebugLaunchConfig)EditorGUILayout.ObjectField("Debug Launch Config", debugLaunchConfig, typeof(DebugLaunchConfig), false);

        if (debugLaunchConfig == null)
        {

            GUILayout.Label("Select debug settins object", EditorStyles.boldLabel);
            return;
        }


        // LoadMainMenu = EditorGUILayout.Toggle("Load Main Menu", LoadMainMenu);
        // Toggle for overrideNormalBoot
        debugLaunchConfig.overrideNormalBoot = EditorGUILayout.Toggle("Override Normal Boot", debugLaunchConfig.overrideNormalBoot);

        if (!debugLaunchConfig.overrideNormalBoot ){

            
            GUILayout.Label("Main menu will be loaded");
            return;
        }
        // A toggle control for God Mode
        // isGodModeEnabled = EditorGUILayout.Toggle("Enable God Mode", isGodModeEnabled);

        // EditorGUILayout.EnumPopup()

        // A slider for game speed
        // EditorGUILayout.LabelField("Game Speed", gameSpeed.ToString("F2"));
        // gameSpeed = GUILayout.HorizontalSlider(gameSpeed, 0.1f, 5.0f);

        // Directly update Time.timeScale when the slider is changed in Play Mode
        // if (GUI.changed && Application.isPlaying)
        if (GUI.changed && Application.isPlaying)
        {
            // Time.timeScale = gameSpeed;
            Debug.Log("change");
        }

        // A button to reset the player
        if (GUILayout.Button("Load Save"))
        {
            // if (Application.isPlaying)
            // {
            //     GameObject player = GameObject.FindWithTag("Player");
            //     if (player != null)
            //     {
            //         player.transform.position = Vector3.zero;
            //         Debug.Log("Player position reset!");
            //     }
            // }
            // else
            // {
            //     Debug.Log("Button only works in Play Mode.");
            // }
        }
    }
}
