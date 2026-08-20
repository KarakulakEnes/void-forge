#if UNITY_EDITOR
using IdleGame.Core;
using UnityEditor;

namespace IdleGame.Editor
{
    [InitializeOnLoad]
    static class IdleGamePlayModeSave
    {
        static IdleGamePlayModeSave()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingPlayMode)
                return;

            if (IdleGameSaveManager.Instance != null)
                IdleGameSaveManager.Instance.SaveToDisk();
        }
    }
}
#endif
