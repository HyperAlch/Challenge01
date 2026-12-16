using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace do_not_open.Editor
{
    [InitializeOnLoad]
    public static class EditorDoNotOpen 
    {
        static EditorDoNotOpen()
        {
            // Fires when a scene is opened in the Editor
            EditorSceneManager.sceneOpened += OnEditorSceneOpened;

            // Fires when entering/exiting Play Mode (handles domain reload & Play Mode transitions)
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;

            // Fires when switching scenes during Play Mode
            SceneManager.sceneLoaded += OnRuntimeSceneLoaded;

            // Apply immediately on script compilation / Editor startup
            ApplyFrameRateForScene(SceneManager.GetActiveScene());
        }

        static void OnEditorSceneOpened(Scene scene, OpenSceneMode mode)
        {
            ApplyFrameRateForScene(scene);
        }

        static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode || state == PlayModeStateChange.EnteredEditMode)
            {
                ApplyFrameRateForScene(SceneManager.GetActiveScene());
            }
        }

        static void OnRuntimeSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyFrameRateForScene(scene);
        }
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        // ReSharper disable once UnusedMember.Local
        static void OnBeforeSceneLoad()
        {
            ApplyFrameRateForScene(SceneManager.GetActiveScene());
        }

        static void ApplyFrameRateForScene(Scene scene)
        {
            if (!scene.IsValid()) return;

            QualitySettings.vSyncCount = 0;

            switch (scene.name)
            {
                case "VeryOldComputer":
                    Application.targetFrameRate = 5;
                    break;
                // ReSharper disable once RedundantCaseLabel
                case "NormalComputer":
                default:
                    Application.targetFrameRate = 60;
                    break;
            }
        }
    }
}