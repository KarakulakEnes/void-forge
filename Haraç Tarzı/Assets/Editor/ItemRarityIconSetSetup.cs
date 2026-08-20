#if UNITY_EDITOR
using IdleGame.Army;
using UnityEditor;
using UnityEngine;

namespace IdleGame.Editor
{
    public static class ItemRarityIconSetSetup
    {
        const string ResourcesFolder = "Assets/Resources";
        const string AssetPath = ResourcesFolder + "/ItemRarityIcons.asset";

        [MenuItem("Idle Game/Create Item Rarity Icon Set")]
        public static void CreateIconSetAsset()
        {
            if (!AssetDatabase.IsValidFolder(ResourcesFolder))
                AssetDatabase.CreateFolder("Assets", "Resources");

            var existing = AssetDatabase.LoadAssetAtPath<ItemRarityIconSet>(AssetPath);
            if (existing != null)
            {
                Selection.activeObject = existing;
                EditorGUIUtility.PingObject(existing);
                Debug.Log("ItemRarityIcons.asset zaten var — Project penceresinde seçildi.");
                return;
            }

            var asset = ScriptableObject.CreateInstance<ItemRarityIconSet>();
            AssetDatabase.CreateAsset(asset, AssetPath);
            AssetDatabase.SaveAssets();
            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
            Debug.Log("ItemRarityIcons.asset oluşturuldu. Inspector'dan 22 ikonu sırayla sürükleyin.");
        }
    }
}
#endif
