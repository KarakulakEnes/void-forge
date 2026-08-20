using IdleGame.Core;
using UnityEditor;
using UnityEngine;

namespace IdleGame.Editor
{
    public static class IdleGameBalanceMenu
    {
        const string AssetPath = "Assets/Resources/IdleGameBalance.asset";

        [MenuItem("Idle Game/Create Balance Table Asset")]
        public static void CreateBalanceAsset()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");

            var existing = AssetDatabase.LoadAssetAtPath<IdleGameBalanceTable>(AssetPath);
            if (existing != null)
            {
                existing.ResetToDefaults();
                EditorUtility.SetDirty(existing);
                Selection.activeObject = existing;
                Debug.Log("Mevcut balance tablosu varsayılan 10 satırla güncellendi.");
                return;
            }

            var table = ScriptableObject.CreateInstance<IdleGameBalanceTable>();
            table.ResetToDefaults();
            AssetDatabase.CreateAsset(table, AssetPath);
            AssetDatabase.SaveAssets();
            Selection.activeObject = table;
            Debug.Log($"Balance tablosu oluşturuldu: {AssetPath}");
        }
    }
}
