#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using IdleGame.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.Editor
{
  public static class IdleGameChestDisplaySetup
  {
    const string SpriteSheetPath = "Assets/UI/tabchest/animated-chest.png";
    const string SpriteSetPath = "Assets/Resources/ChestOpenSprites.asset";
    const int DefaultFrameCount = 12;

    [MenuItem("Idle Game/Create Chest Open Sprite Set (12 frames)")]
    public static void CreateSpriteSetAsset()
    {
      var frames = LoadFramesFromSheet(DefaultFrameCount);
      if (frames.Length == 0)
      {
        EditorUtility.DisplayDialog("Idle Game", "animated-chest.png bulunamadı veya slice yok.\nÖnce sprite sheet import edin.", "Tamam");
        return;
      }

      var resourcesDir = "Assets/Resources";
      if (!AssetDatabase.IsValidFolder(resourcesDir))
        AssetDatabase.CreateFolder("Assets", "Resources");

      var asset = AssetDatabase.LoadAssetAtPath<ChestOpenSpriteSet>(SpriteSetPath);
      if (asset == null)
      {
        asset = ScriptableObject.CreateInstance<ChestOpenSpriteSet>();
        AssetDatabase.CreateAsset(asset, SpriteSetPath);
      }

      asset.frames = frames;
      asset.idleFrameIndex = 0;
      asset.holdFrameIndex = frames.Length - 1;
      asset.frameDuration = 0.06f;

      EditorUtility.SetDirty(asset);
      AssetDatabase.SaveAssets();
      Selection.activeObject = asset;
      EditorGUIUtility.PingObject(asset);
      Debug.Log("ChestOpenSprites.asset güncellendi: " + frames.Length + " kare.");
    }

    [MenuItem("Idle Game/Add Chest Display To Scene")]
    public static void AddChestDisplayToScene()
    {
      var chestTab = GameObject.Find("IdleGameCanvas/Root/TabContentArea/Tab_Chest");
      if (chestTab == null)
      {
        EditorUtility.DisplayDialog("Idle Game", "Tab_Chest bulunamadı.", "Tamam");
        return;
      }

      var body = chestTab.transform.Find("Body");
      if (body == null)
      {
        EditorUtility.DisplayDialog("Idle Game", "Body bulunamadı.", "Tamam");
        return;
      }

      var area = body.Find("ChestVisualArea");
      if (area == null)
      {
        var areaGo = new GameObject("ChestVisualArea", typeof(RectTransform));
        areaGo.transform.SetParent(body, false);
        areaGo.transform.SetAsFirstSibling();
        var areaRect = areaGo.GetComponent<RectTransform>();
        areaRect.anchorMin = new Vector2(0.5f, 0.5f);
        areaRect.anchorMax = new Vector2(0.5f, 0.5f);
        areaRect.pivot = new Vector2(0.5f, 0.5f);
        areaRect.anchoredPosition = new Vector2(80f, 120f);
        areaRect.sizeDelta = new Vector2(420f, 420f);
        Undo.RegisterCreatedObjectUndo(areaGo, "Chest Visual Area");
        area = areaGo.transform;
      }

      var display = area.Find("ChestDisplay");
      if (display == null)
      {
        var displayGo = new GameObject("ChestDisplay", typeof(RectTransform), typeof(Image), typeof(ChestDisplayUI));
        displayGo.transform.SetParent(area, false);
        var displayRect = displayGo.GetComponent<RectTransform>();
        displayRect.anchorMin = Vector2.zero;
        displayRect.anchorMax = Vector2.one;
        displayRect.offsetMin = Vector2.zero;
        displayRect.offsetMax = Vector2.zero;
        var image = displayGo.GetComponent<Image>();
        image.color = Color.white;
        image.preserveAspect = true;
        Undo.RegisterCreatedObjectUndo(displayGo, "Chest Display");
        display = displayGo.transform;
      }

      var chestDisplayUi = display.GetComponent<ChestDisplayUI>();
      if (chestDisplayUi == null)
        chestDisplayUi = Undo.AddComponent<ChestDisplayUI>(display.gameObject);

      var spriteSet = AssetDatabase.LoadAssetAtPath<ChestOpenSpriteSet>(SpriteSetPath);
      if (spriteSet == null)
        CreateSpriteSetAsset();
      else
        spriteSet = AssetDatabase.LoadAssetAtPath<ChestOpenSpriteSet>(SpriteSetPath);

      var chestTabUi = chestTab.GetComponent<ChestTabUI>();
      if (chestTabUi != null)
      {
        Undo.RecordObject(chestTabUi, "Wire Chest Display");
        var so = new SerializedObject(chestTabUi);
        so.FindProperty("chestDisplay").objectReferenceValue = chestDisplayUi;
        so.ApplyModifiedPropertiesWithoutUndo();
      }

      EditorSceneManagerMarkDirty();
      Selection.activeGameObject = display.gameObject;
      Debug.Log("ChestDisplay sahneye eklendi ve ChestTabUI'ye bağlandı.");
    }

        static void EditorSceneManagerMarkDirty() =>
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        [MenuItem("Idle Game/Add Chest Level Display (number only)")]
        public static void AddChestLevelDisplay()
        {
            var bodyGo = GameObject.Find("IdleGameCanvas/Root/TabContentArea/Tab_Chest/Body");
            if (bodyGo == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Tab_Chest/Body bulunamadı.", "Tamam");
                return;
            }

            var body = bodyGo.transform;
            var levelGo = body.Find("ChestLevel");
            if (levelGo == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Body altında ChestLevel objesi yok.", "Tamam");
                return;
            }

            var display = levelGo.GetComponent<ChestLevelDisplayUI>();
            if (display == null)
                display = Undo.AddComponent<ChestLevelDisplayUI>(levelGo.gameObject);

            EditorSceneManagerMarkDirty();
            Selection.activeGameObject = levelGo.gameObject;
            Debug.Log("ChestLevelDisplayUI ChestLevel objesine eklendi (yalnızca sayı). Metin için Idle Game → Add Chest Level Text kullanın.");
        }

        [MenuItem("Idle Game/Add Chest Level Text")]
        public static void AddChestLevelText()
        {
            var bodyGo = GameObject.Find("IdleGameCanvas/Root/TabContentArea/Tab_Chest/Body");
            if (bodyGo == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Tab_Chest/Body bulunamadı.", "Tamam");
                return;
            }

            var body = bodyGo.transform;
            var textGo = body.Find("ChestLevelText");
            if (textGo == null)
            {
                var created = new GameObject("ChestLevelText", typeof(RectTransform), typeof(Text), typeof(ChestLevelText), typeof(LayoutElement));
                created.transform.SetParent(body, false);
                var rect = created.GetComponent<RectTransform>();
                var legacyLevel = body.Find("ChestLevel") as RectTransform;
                if (legacyLevel != null)
                {
                    rect.anchorMin = legacyLevel.anchorMin;
                    rect.anchorMax = legacyLevel.anchorMax;
                    rect.pivot = legacyLevel.pivot;
                    rect.anchoredPosition = legacyLevel.anchoredPosition;
                    rect.sizeDelta = legacyLevel.sizeDelta;
                }
                else
                {
                    rect.anchorMin = new Vector2(0f, 1f);
                    rect.anchorMax = new Vector2(0f, 1f);
                    rect.pivot = new Vector2(0f, 1f);
                    rect.anchoredPosition = new Vector2(20f, -20f);
                    rect.sizeDelta = new Vector2(400f, 36f);
                }
                var text = created.GetComponent<Text>();
                text.alignment = TextAnchor.MiddleLeft;
                text.color = AutomationUIStyles.Gold;
                text.fontSize = 26;
                text.fontStyle = FontStyle.Bold;
                text.text = "Seviye: 1";
                created.GetComponent<LayoutElement>().preferredHeight = 36f;
                Undo.RegisterCreatedObjectUndo(created, "Chest Level Text");
                textGo = created.transform;
            }
            else if (textGo.GetComponent<ChestLevelText>() == null)
            {
                Undo.AddComponent<ChestLevelText>(textGo.gameObject);
            }

            EditorSceneManagerMarkDirty();
            Selection.activeGameObject = textGo.gameObject;
            Debug.Log("ChestLevelText eklendi. ChestLevel objesine dokunulmadı.");
        }

        static Sprite[] LoadFramesFromSheet(int count)
    {
      var assets = AssetDatabase.LoadAllAssetsAtPath(SpriteSheetPath);
      var sprites = new List<Sprite>();

      foreach (var asset in assets)
      {
        if (asset is Sprite sprite)
          sprites.Add(sprite);
      }

      sprites.Sort((a, b) => ExtractIndex(a.name).CompareTo(ExtractIndex(b.name)));
      return sprites.Take(count).ToArray();
    }

    static int ExtractIndex(string spriteName)
    {
      var underscore = spriteName.LastIndexOf('_');
      if (underscore < 0 || underscore >= spriteName.Length - 1)
        return 0;

      return int.TryParse(spriteName.Substring(underscore + 1), out var index) ? index : 0;
    }
  }
}
#endif
