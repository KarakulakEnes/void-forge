using IdleGame.UI;
using IdleGame.Units;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace IdleGame.Editor
{
    public static class IdleGameSceneSetup
    {
        const string CanvasName = "IdleGameCanvas";
        const string WhiteSpritePath = "Assets/UI/WhiteSprite.asset";

        static readonly Color PanelColor = new(0.12f, 0.14f, 0.2f, 0.95f);
        static readonly Color ButtonColor = new(0.2f, 0.45f, 0.85f, 1f);
        static readonly Color UpgradeColor = new(0.35f, 0.75f, 0.45f, 1f);
        static readonly Color BarBackground = new(0.08f, 0.1f, 0.14f, 1f);
        static readonly Color BarFill = new(0.95f, 0.75f, 0.2f, 1f);

        [MenuItem("Idle Game/Setup Scene UI", false, 0)]
        [MenuItem("GameObject/Idle Game/Setup Scene UI", false, 10)]
        public static void SetupSceneUI()
        {
            var existing = GameObject.Find(CanvasName);
            if (existing != null)
            {
                var replace = EditorUtility.DisplayDialog(
                    "Idle Game UI",
                    $"Sahnede zaten \"{CanvasName}\" var. Silip yeniden oluşturulsun mu?",
                    "Evet, yeniden oluştur",
                    "İptal");

                if (!replace)
                    return;

                Undo.DestroyObjectImmediate(existing);
            }

            EnsureUiFolders();
            var sprite = LoadOrCreateWhiteSprite();
            var font = LoadUIFont();

            EnsureEventSystem();
            var canvas = CreateCanvas();
            var root = CreateRect("Root", canvas.transform);
            StretchFull(root);

            BuildCurrencyBar(root, sprite, font);
            BuildUnitRow(root, sprite, font);

            Selection.activeGameObject = canvas;
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

            Debug.Log("Idle Game UI sahneye eklendi. Hierarchy'den IdleGameCanvas altındaki objeleri düzenleyebilirsin.");
        }

        [MenuItem("Idle Game/Create Unit Row Prefab")]
        public static void CreateUnitRowPrefab()
        {
            EnsureUiFolders();
            var sprite = LoadOrCreateWhiteSprite();
            var font = LoadUIFont();

            var tempCanvas = CreateCanvas();
            tempCanvas.name = "TempPrefabCanvas";

            var row = BuildUnitRow(CreateRect("Root", tempCanvas.transform), sprite, font);
            var prefabPath = "Assets/Prefabs/UI/UnitRow.prefab";

            PrefabUtility.SaveAsPrefabAsset(row, prefabPath);
            Object.DestroyImmediate(tempCanvas);

            AssetDatabase.Refresh();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            Debug.Log($"Prefab oluşturuldu: {prefabPath}");
        }

        static void EnsureUiFolders()
        {
            if (!AssetDatabase.IsValidFolder("Assets/UI"))
                AssetDatabase.CreateFolder("Assets", "UI");
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/UI"))
                AssetDatabase.CreateFolder("Assets/Prefabs", "UI");
        }

        static Sprite LoadOrCreateWhiteSprite()
        {
            var existing = AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
            if (existing != null)
                return existing;

            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();

            var sprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 100f);
            AssetDatabase.CreateAsset(sprite, WhiteSpritePath);
            AssetDatabase.SaveAssets();
            return sprite;
        }

        static Font LoadUIFont()
        {
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return font;
        }

        static void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null)
                return;

            var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
            Undo.RegisterCreatedObjectUndo(es, "Create EventSystem");
        }

        static GameObject CreateCanvas()
        {
            var canvasGo = new GameObject(CanvasName, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(canvasGo, "Create Idle Game Canvas");

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            return canvasGo;
        }

        static void BuildCurrencyBar(RectTransform parent, Sprite sprite, Font font)
        {
            var bar = CreatePanel("CurrencyBar", parent, PanelColor, sprite);
            var barRect = bar.GetComponent<RectTransform>();
            barRect.anchorMin = new Vector2(0f, 1f);
            barRect.anchorMax = new Vector2(1f, 1f);
            barRect.pivot = new Vector2(0.5f, 1f);
            barRect.sizeDelta = new Vector2(0f, 120f);
            barRect.anchoredPosition = Vector2.zero;

            var text = CreateText("MoneyText", bar.transform, font, 48, TextAnchor.MiddleCenter);
            StretchFull(text.rectTransform);
            text.text = "Altın: 0";

            var display = Undo.AddComponent<CurrencyDisplay>(bar);
            var so = new SerializedObject(display);
            so.FindProperty("moneyText").objectReferenceValue = text;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static GameObject BuildUnitRow(RectTransform parent, Sprite sprite, Font font)
        {
            var row = CreatePanel("UnitRow", parent, PanelColor, sprite);
            var rowRect = row.GetComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0.05f, 0.5f);
            rowRect.anchorMax = new Vector2(0.95f, 0.5f);
            rowRect.pivot = new Vector2(0.5f, 0.5f);
            rowRect.sizeDelta = new Vector2(0f, 200f);
            rowRect.anchoredPosition = Vector2.zero;

            var layout = Undo.AddComponent<HorizontalLayoutGroup>(row);
            layout.padding = new RectOffset(16, 16, 16, 16);
            layout.spacing = 16;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            var collectButton = CreateButton("CollectButton", row.transform, ButtonColor, sprite, font, out var collectLabel);
            collectLabel.fontSize = 36;
            collectLabel.text = "Sv\n0";

            var center = CreateRect("CenterColumn", row.transform);
            var centerLayout = Undo.AddComponent<LayoutElement>(center.gameObject);
            centerLayout.flexibleWidth = 2f;

            var slider = CreateProgressBar(center, sprite);
            var sliderRect = slider.GetComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0f, 0f);
            sliderRect.anchorMax = new Vector2(1f, 0.52f);
            sliderRect.anchoredPosition = Vector2.zero;
            sliderRect.sizeDelta = Vector2.zero;
            sliderRect.offsetMin = Vector2.zero;
            sliderRect.offsetMax = Vector2.zero;

            var rowNameText = CreateText("RowNameText", center, font, 20, TextAnchor.MiddleCenter);
            var rowNameRect = rowNameText.rectTransform;
            rowNameRect.anchorMin = new Vector2(0f, 0.54f);
            rowNameRect.anchorMax = new Vector2(1f, 1f);
            rowNameRect.anchoredPosition = Vector2.zero;
            rowNameRect.sizeDelta = Vector2.zero;
            rowNameRect.offsetMin = Vector2.zero;
            rowNameRect.offsetMax = Vector2.zero;
            rowNameText.color = new Color(0.82f, 0.87f, 0.95f, 1f);
            rowNameText.horizontalOverflow = HorizontalWrapMode.Wrap;

            var rewardText = CreateText("RewardText", slider.transform, font, 28, TextAnchor.MiddleCenter);
            StretchFull(rewardText.rectTransform);
            rewardText.fontStyle = FontStyle.Bold;
            rewardText.color = new Color(1f, 0.9f, 0.38f, 1f);
            rewardText.text = "+0";
            rewardText.horizontalOverflow = HorizontalWrapMode.Wrap;
            rewardText.raycastTarget = false;
            rewardText.transform.SetAsLastSibling();

            var upgradeButton = CreateButton("UpgradeButton", row.transform, UpgradeColor, sprite, font, out var upgradeLabel);
            upgradeLabel.fontSize = 28;
            upgradeLabel.text = "25";

            var unit = Undo.AddComponent<IncomeUnit>(row);
            var unitSo = new SerializedObject(unit);
            unitSo.FindProperty("collectButton").objectReferenceValue = collectButton;
            unitSo.FindProperty("upgradeButton").objectReferenceValue = upgradeButton;
            unitSo.FindProperty("progressSlider").objectReferenceValue = slider;
            unitSo.FindProperty("levelLabel").objectReferenceValue = collectLabel;
            unitSo.FindProperty("rowNameLabel").objectReferenceValue = rowNameText;
            unitSo.FindProperty("rewardLabel").objectReferenceValue = rewardText;
            unitSo.FindProperty("upgradeCostLabel").objectReferenceValue = upgradeLabel;
            unitSo.FindProperty("level").intValue = 0;
            unitSo.ApplyModifiedPropertiesWithoutUndo();

            return row;
        }

        static Slider CreateProgressBar(RectTransform parent, Sprite sprite)
        {
            var sliderGo = CreateRect("ProgressBar", parent);
            var slider = Undo.AddComponent<Slider>(sliderGo.gameObject);
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0f;
            slider.interactable = false;

            var background = CreateImage("Background", sliderGo, BarBackground, sprite);
            StretchFull(background.rectTransform);

            var fillArea = CreateRect("Fill Area", sliderGo);
            var fillAreaRect = fillArea;
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.offsetMin = new Vector2(8, 8);
            fillAreaRect.offsetMax = new Vector2(-8, -8);

            var fill = CreateImage("Fill", fillArea, BarFill, sprite);
            var fillRect = fill.rectTransform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;

            slider.fillRect = fillRect;
            slider.targetGraphic = fill;
            return slider;
        }

        static Button CreateButton(string name, Transform parent, Color color, Sprite sprite, Font font, out Text label)
        {
            var buttonGo = CreatePanel(name, parent, color, sprite);
            var button = Undo.AddComponent<Button>(buttonGo);
            var colors = button.colors;
            colors.highlightedColor = color * 1.1f;
            colors.pressedColor = color * 0.85f;
            colors.disabledColor = new Color(color.r, color.g, color.b, 0.45f);
            button.colors = colors;

            label = CreateText("Label", buttonGo.transform, font, 32, TextAnchor.MiddleCenter);
            StretchFull(label.rectTransform);

            var layout = Undo.AddComponent<LayoutElement>(buttonGo);
            layout.flexibleWidth = 1f;
            layout.minWidth = 140f;

            return button;
        }

        static GameObject CreatePanel(string name, Transform parent, Color color, Sprite sprite)
        {
            var go = CreateRect(name, parent).gameObject;
            SetupImage(Undo.AddComponent<Image>(go), color, sprite);
            return go;
        }

        static Image CreateImage(string name, Transform parent, Color color, Sprite sprite)
        {
            var rect = CreateRect(name, parent);
            return SetupImage(Undo.AddComponent<Image>(rect.gameObject), color, sprite);
        }

        static Image SetupImage(Image image, Color color, Sprite sprite)
        {
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.color = color;
            return image;
        }

        static Text CreateText(string name, Transform parent, Font font, int fontSize, TextAnchor alignment)
        {
            var rect = CreateRect(name, parent);
            var text = Undo.AddComponent<Text>(rect.gameObject);
            if (font != null)
                text.font = font;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            text.supportRichText = false;
            return text;
        }

        static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            return go.GetComponent<RectTransform>();
        }

        static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
