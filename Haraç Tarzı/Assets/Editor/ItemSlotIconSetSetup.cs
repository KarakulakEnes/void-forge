#if UNITY_EDITOR
using System.Collections.Generic;
using IdleGame.Army;
using UnityEditor;
using UnityEngine;

namespace IdleGame.Editor
{
    [CustomEditor(typeof(ItemSlotIconSet))]
    public class ItemSlotIconSetEditor : UnityEditor.Editor
    {
        static readonly string[] SlotArrayNames =
        {
            "weapons", "helmets", "armors", "boots", "rings", "accessories"
        };

        static readonly string[] SlotTitles =
        {
            "Silah", "Kask", "Zırh", "Ayakkabı", "Yüzük", "Aksesuar"
        };

        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox(
                "Her dizide 22 eleman vardır. Element N = ItemRarity enum değeri N.\n" +
                "0 Kırık, 1 Paslı, 2 Demir, … 21 Kıyamet.\n" +
                "Sprite sheet'ten: weapon_0 → Element 0, weapon_7 → Element 7 (Safir), vb.",
                MessageType.Info);

            if (GUILayout.Button("Sprite sheet'lerden otomatik doldur (Assets/UI/items)"))
                ItemSlotIconSetSetup.AutoFillFromSpriteSheets((ItemSlotIconSet)target);

            EditorGUILayout.Space(8);

            serializedObject.Update();
            for (var i = 0; i < SlotArrayNames.Length; i++)
                DrawRarityArray(SlotArrayNames[i], SlotTitles[i]);

            serializedObject.ApplyModifiedProperties();
        }

        void DrawRarityArray(string propertyName, string title)
        {
            var prop = serializedObject.FindProperty(propertyName);
            if (prop == null)
                return;

            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
            EditorGUI.indentLevel++;

            prop.arraySize = ItemSlotIconSet.RarityCount;
            for (var r = 0; r < ItemSlotIconSet.RarityCount; r++)
            {
                var element = prop.GetArrayElementAtIndex(r);
                var rarity = (ItemRarity)r;
                var label = r + " — " + ItemRarityCatalog.GetDisplayName(rarity);
                EditorGUILayout.PropertyField(element, new GUIContent(label));
            }

            EditorGUI.indentLevel--;
            EditorGUILayout.Space(6);
        }
    }

    public static class ItemSlotIconSetSetup
    {
        const string ResourcesFolder = "Assets/Resources";
        const string AssetPath = ResourcesFolder + "/ItemSlotIcons.asset";
        const string IconsFolder = "Assets/UI/items";

        static readonly (string sheetFile, string arrayProperty, string spritePrefix)[] SheetMappings =
        {
            ("weapon", "weapons", "weapon"),
            ("helmet", "helmets", "helmet"),
            ("armor", "armors", "armor"),
            ("boot", "boots", "boot"),
            ("ring", "rings", "ring"),
            ("accessory", "accessories", "accessory")
        };

        [MenuItem("Idle Game/Create Item Slot Icon Set")]
        public static void CreateIconSetAsset()
        {
            if (!AssetDatabase.IsValidFolder(ResourcesFolder))
                AssetDatabase.CreateFolder("Assets", "Resources");

            var asset = AssetDatabase.LoadAssetAtPath<ItemSlotIconSet>(AssetPath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<ItemSlotIconSet>();
                AssetDatabase.CreateAsset(asset, AssetPath);
            }

            AutoFillFromSpriteSheets(asset);
            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
            Debug.Log("ItemSlotIcons.asset hazır. Inspector'dan kontrol edin.");
        }

        [MenuItem("Idle Game/Auto Fill Item Slot Icons From Sheets")]
        public static void AutoFillMenuCommand()
        {
            var asset = AssetDatabase.LoadAssetAtPath<ItemSlotIconSet>(AssetPath);
            if (asset == null)
            {
                CreateIconSetAsset();
                return;
            }

            AutoFillFromSpriteSheets(asset);
            Debug.Log("Item slot ikonları sprite sheet'lerden dolduruldu.");
        }

        public static void AutoFillFromSpriteSheets(ItemSlotIconSet asset)
        {
            if (asset == null)
                return;

            var so = new SerializedObject(asset);

            foreach (var (sheetFile, arrayProperty, spritePrefix) in SheetMappings)
            {
                var sprites = LoadSpritesFromSheet(IconsFolder + "/" + sheetFile + ".png", spritePrefix);
                var arrayProp = so.FindProperty(arrayProperty);
                if (arrayProp == null)
                    continue;

                arrayProp.arraySize = ItemSlotIconSet.RarityCount;
                for (var i = 0; i < ItemSlotIconSet.RarityCount; i++)
                    arrayProp.GetArrayElementAtIndex(i).objectReferenceValue =
                        i < sprites.Length ? sprites[i] : null;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
        }

        static Sprite[] LoadSpritesFromSheet(string texturePath, string prefix)
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath(texturePath);
            var sprites = new List<Sprite>();

            foreach (var asset in assets)
            {
                if (asset is Sprite sprite && sprite.name.StartsWith(prefix + "_"))
                    sprites.Add(sprite);
            }

            sprites.Sort((a, b) => ExtractIndex(a.name).CompareTo(ExtractIndex(b.name)));
            return sprites.ToArray();
        }

        static int ExtractIndex(string spriteName)
        {
            var underscore = spriteName.LastIndexOf('_');
            if (underscore < 0 || underscore >= spriteName.Length - 1)
                return int.MaxValue;

            return int.TryParse(spriteName.Substring(underscore + 1), out var index) ? index : int.MaxValue;
        }
    }
}
#endif
