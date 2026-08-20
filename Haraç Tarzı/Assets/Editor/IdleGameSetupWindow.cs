using IdleGame.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IdleGame.Editor
{
    public class IdleGameSetupWindow : EditorWindow
    {
        [MenuItem("Window/Idle Game Kurulum", false, 2000)]
        [MenuItem("Tools/Idle Game/Setup Scene UI", false, 0)]
        public static void OpenWindow()
        {
            var window = GetWindow<IdleGameSetupWindow>("Idle Game");
            window.minSize = new Vector2(360, 220);
            window.Show();
        }

        void OnGUI()
        {
            GUILayout.Label("Idle Game — Sahne UI Kurulumu", EditorStyles.boldLabel);
            GUILayout.Space(8);

            EditorGUILayout.HelpBox(
                "Bu pencere Unity Editörü içindedir (Cursor değil).\n\n" +
                "1) SampleScene açık olsun\n" +
                "2) Aşağıdaki butona bas\n" +
                "3) Hierarchy'de IdleGameCanvas görünecek\n" +
                "4) Ctrl+S ile sahneyi kaydet",
                MessageType.Info);

            GUILayout.Space(12);

            if (GUILayout.Button("Sahneye UI Ekle", GUILayout.Height(40)))
                IdleGameSceneSetup.SetupSceneUI();

            GUILayout.Space(8);

            if (GUILayout.Button("Unit Row Prefab Oluştur (isteğe bağlı)", GUILayout.Height(28)))
                IdleGameSceneSetup.CreateUnitRowPrefab();

            GUILayout.Space(8);

            if (GUILayout.Button("Balance Tablosu Oluştur / Sıfırla", GUILayout.Height(28)))
                IdleGameBalanceMenu.CreateBalanceAsset();

            GUILayout.Space(8);

            if (GUILayout.Button("Otomasyon UI Ekle (sağ üst)", GUILayout.Height(28)))
                IdleGameAutomationSetup.AddAutomationUI();

            GUILayout.Space(4);

            if (GUILayout.Button("Seviye UI Ekle (sağ üst ★)", GUILayout.Height(28)))
                IdleGameRebirthSetup.AddRebirthUI();
            if (GUILayout.Button("Rebirth → Level isim migrasyonu", GUILayout.Height(24)))
                IdleGameRebirthSetup.MigrateRebirthNamesMenu();

            GUILayout.Space(4);

            if (GUILayout.Button("Geliştirme UI Ekle (sağ üst)", GUILayout.Height(28)))
                IdleGameUpgradeSetup.AddUpgradesUI();

            GUILayout.Space(4);

            if (GUILayout.Button("Alt Sekme Navigasyonu Ekle", GUILayout.Height(28)))
                IdleGameTabSetup.AddTabNavigation();

            GUILayout.Space(4);

            if (GUILayout.Button("Ordu Sekmesi UI (4 sınıf)", GUILayout.Height(28)))
                IdleGameArmyTabSetup.SetupArmyTab();

            if (GUILayout.Button("Ordu geliştirme çarpanı (1x–20x)", GUILayout.Height(26)))
                IdleGameArmyUpgradeMultiplierSetup.AddUpgradeMultiplierBar();

            GUILayout.Space(4);

            if (GUILayout.Button("Sandık Sekmesi UI", GUILayout.Height(28)))
                IdleGameChestTabSetup.SetupChestTabUi();

            if (GUILayout.Button("Savaş Sekmesi UI", GUILayout.Height(28)))
                IdleGameBattleTabSetup.SetupBattleTabUi();

            GUILayout.Space(8);

            if (GUILayout.Button("Kayıt Sistemi Ekle", GUILayout.Height(28)))
            {
                IdleGameAutomationSetup.EnsureSaveSystems();
                EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            }

            if (GUILayout.Button("AFK Kazanç Popup Ekle", GUILayout.Height(26)))
            {
                var canvas = GameObject.Find("IdleGameCanvas");
                if (canvas == null)
                {
                    EditorUtility.DisplayDialog("Idle Game", "Önce IdleGameCanvas olmalı.", "Tamam");
                    return;
                }

                var root = canvas.transform.Find("Root") ?? canvas.transform;
                IdleGameAutomationSetup.EnsureOfflinePopup(root);
                EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            }

            GUILayout.Space(4);

            if (GUILayout.Button("Kaydı Tamamen Sil (Test)", GUILayout.Height(28)))
            {
                if (EditorUtility.DisplayDialog(
                        "Idle Game",
                        Application.isPlaying
                            ? "Tüm ilerleme sıfırlanacak (kampanya, ordu, kazanç, sandık…)."
                            : "Kayıt dosyası ve yedek silinecek.\nPlay modunda açıksa runtime da sıfırlanır.",
                        "Sil",
                        "İptal"))
                {
                    if (Application.isPlaying && IdleGameSaveManager.Instance != null)
                        IdleGameSaveManager.Instance.WipeAndResetRuntime();
                    else
                        IdleGameSaveManager.DeleteSaveFiles();

                    EditorUtility.DisplayDialog("Idle Game", "Kayıt silindi:\n" + IdleGameSaveManager.SavePath, "Tamam");
                }
            }

            GUILayout.Space(4);

            if (GUILayout.Button("Kayıt Yedeğinden Geri Yükle", GUILayout.Height(26)))
            {
                if (IdleGameSaveManager.TryRestoreBackup())
                    EditorUtility.DisplayDialog(
                        "Idle Game",
                        "Yedek kayıt geri yüklendi.\nPlay'e basınca eski ilerleme gelmeli.",
                        "Tamam");
                else
                    EditorUtility.DisplayDialog(
                        "Idle Game",
                        "Yedek dosya bulunamadı:\n" + IdleGameSaveManager.SavePath + ".bak",
                        "Tamam");
            }

            EditorGUILayout.HelpBox(
                "Haraç tarzı: Row1 kazanç=seviye, yükseltme ~%14.9/tur.\n" +
                "Diğer satırlar: hızlanan kazanç; row10 Sv1 ≈ 30 milyar.",
                MessageType.None);
        }
    }
}
