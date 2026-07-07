using UnityEngine;
using UnityEngine.SceneManagement;

namespace DeskMate
{
    public static class DesktopCompanionBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateAppIfNeeded()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!string.IsNullOrEmpty(scene.path) && !scene.path.Contains("DesktopCompanion"))
            {
                return;
            }

            if (Object.FindObjectOfType<DesktopCompanionApp>() != null)
            {
                return;
            }

            var root = new GameObject("DeskMate Desktop Companion");
            Object.DontDestroyOnLoad(root);
            root.AddComponent<DesktopCompanionApp>();
        }
    }
}
