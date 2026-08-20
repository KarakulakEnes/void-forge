using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    /// <summary>Sahnedeki eski rebirth UI adlarını ve ikonunu oyun başında düzeltir.</summary>
    public class PlayerLevelUiRuntimeSetup : MonoBehaviour
    {
        const string LevelButtonName = "LevelButton";
        const string LegacyButtonName = "RebirthButton";
        const string LevelPanelName = "LevelPanel";
        const string LegacyPanelName = "RebirthPanel";

        void Awake()
        {
            Apply();
        }

        public void Apply()
        {
            var root = transform;
            FixLevelButton(root);
            RenameIfExists(root, LegacyPanelName, LevelPanelName);
        }

        static void FixLevelButton(Transform root)
        {
            var button = root.Find(LevelButtonName) ?? root.Find(LegacyButtonName);
            if (button == null)
                return;

            if (button.name == LegacyButtonName)
                button.name = LevelButtonName;

            var icon = button.Find("Icon")?.GetComponent<Text>();
            if (icon != null)
                icon.text = "★";
        }

        static void RenameIfExists(Transform root, string oldName, string newName)
        {
            var node = root.Find(oldName);
            if (node != null && node.name == oldName)
                node.name = newName;
        }
    }
}
