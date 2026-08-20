using System;
using System.Collections;
using System.IO;
using IdleGame.Army;
using IdleGame.Battle;
using IdleGame.Pets;
using IdleGame.UI;
using IdleGame.Units;
using UnityEngine;

namespace IdleGame.Core
{
    [DefaultExecutionOrder(-200)]
    public class IdleGameSaveManager : MonoBehaviour
    {
        public static IdleGameSaveManager Instance { get; private set; }

        const string SaveFileName = "idle_game_save.json";
        const string BackupFileName = "idle_game_save.bak";

        [SerializeField] float maxOfflineHours;

        IdleGameSaveData loadedData;
        bool hasLoadedSave;
        bool saveApplied;

        public bool HasLoadedSave => hasLoadedSave;
        public double PendingOfflineSeconds { get; private set; }

        public static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);
        static string BackupPath => Path.Combine(Application.persistentDataPath, BackupFileName);

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            LoadFromDisk();
        }

        void Start()
        {
            StartCoroutine(ApplyLoadedSaveWhenReady());
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        void OnApplicationPause(bool paused)
        {
            if (paused)
                SaveToDisk();
        }

        void OnApplicationQuit()
        {
            SaveToDisk();
        }

        public bool TryGetInitialMoney(out double money)
        {
            money = 0;
            if (!hasLoadedSave || loadedData == null)
                return false;

            money = loadedData.money;
            return true;
        }

        public static void DeleteSaveFiles()
        {
            try
            {
                if (File.Exists(SavePath))
                    File.Delete(SavePath);

                if (File.Exists(BackupPath))
                    File.Delete(BackupPath);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("Idle save delete failed: " + ex.Message);
            }
        }

        public void WipeAndResetRuntime()
        {
            if (!Application.isPlaying)
                return;

            DeleteSaveFiles();

            BattleManager.Instance?.StopBattle();
            ApplyFullResetFromEmptySave();

            loadedData = IdleGameSaveData.CreateEmpty();
            hasLoadedSave = true;
            saveApplied = true;
            PendingOfflineSeconds = 0;

            SaveToDisk();

            Debug.Log("Kayıt silindi — tüm ilerleme (kampanya dahil) sıfırlandı.");
        }

        /// <summary>Yeni oyun: para, ordu, sandık, kampanya, kazanç satırları, oyuncu seviyesi.</summary>
        public void ApplyFullResetFromEmptySave()
        {
            var empty = IdleGameSaveData.CreateEmpty();

            ApplyPlayerLevelFromSave(empty);

            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.SetMoney(0);

            EnsureCardCurrencyManager();
            CardCurrencyManager.Instance?.SetFromSave(0, 0);

            IdleAutomationManager.Instance?.ResetAllAutomation();
            IdleUpgradeManager.Instance?.ResetAllUpgrades();
            ArmyRosterManager.Instance?.ResetAllClassLevels();

            EnsureArmyEquipmentManager();
            ArmyEquipmentManager.Instance?.ResetAllEquipment();

            EnsureCampaignManager();
            CampaignManager.Instance?.ResetCampaign();

            EnsureBattleResourcesManager();
            BattleResourcesManager.Instance?.ResetResources();

            EnsurePetManager();
            PetManager.Instance?.ResetAllPets();

            EnsureSpecialBossManager();
            SpecialBossManager.Instance?.ResetProgress();

            EnsureRewardedAdManager();
            RewardedAdManager.Instance?.ResetDailyUses();

            var units = FindObjectsByType<IncomeUnit>(FindObjectsInactive.Include);
            foreach (var unit in units)
            {
                var level = IdleGameSaveData.DefaultLevelForRow(unit.RowNumber);
                unit.ApplySaveState(level, 0f, false);
            }

            IdleRowSpeedManager.Instance?.RefreshFromScene();
        }

        public static bool TryRestoreBackup()
        {
            if (!File.Exists(BackupPath))
                return false;

            try
            {
                File.Copy(BackupPath, SavePath, overwrite: true);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("Idle save backup restore failed: " + ex.Message);
                return false;
            }
        }

        IEnumerator ApplyLoadedSaveWhenReady()
        {
            if (!hasLoadedSave || loadedData == null)
                yield break;

            IncomeUnit[] units = null;
            for (var attempt = 0; attempt < 30; attempt++)
            {
                units = FindObjectsByType<IncomeUnit>(FindObjectsInactive.Include);
                if (units != null && units.Length > 0)
                    break;

                yield return null;
            }

            if (units == null || units.Length == 0)
            {
                Debug.LogWarning(
                    "Idle save: IncomeUnit bulunamadı, kayıt uygulanmadı (sahne row'ları kontrol et).");
                yield break;
            }

            ApplyLoadedSave(units);
        }

        void LoadFromDisk()
        {
            loadedData = null;
            hasLoadedSave = false;
            PendingOfflineSeconds = 0;

            if (!File.Exists(SavePath))
                return;

            try
            {
                var json = File.ReadAllText(SavePath);
                if (string.IsNullOrWhiteSpace(json))
                    return;

                loadedData = JsonUtility.FromJson<IdleGameSaveData>(json);
                if (loadedData == null || loadedData.rows == null || loadedData.rows.Length == 0)
                    return;

                EnsureRowArray(loadedData);
                MigrateSaveIfNeeded(loadedData);

                if (IsEmptyProgress(loadedData) && File.Exists(BackupPath))
                {
                    var backupJson = File.ReadAllText(BackupPath);
                    var backup = JsonUtility.FromJson<IdleGameSaveData>(backupJson);
                    if (backup != null && !IsEmptyProgress(backup))
                    {
                        Debug.LogWarning("Idle save: boş kayıt bulundu, yedekten geri yükleniyor.");
                        loadedData = backup;
                        EnsureRowArray(loadedData);
                        File.Copy(BackupPath, SavePath, overwrite: true);
                    }
                }

                if (IsEmptyProgress(loadedData))
                    return;

                hasLoadedSave = true;
                BackupCurrentSave();

                if (loadedData.lastUtcTicks > 0)
                {
                    var elapsed = DateTime.UtcNow - new DateTime(loadedData.lastUtcTicks, DateTimeKind.Utc);
                    PendingOfflineSeconds = Math.Max(0, elapsed.TotalSeconds);
                    if (maxOfflineHours > 0f)
                    {
                        var cap = maxOfflineHours * 3600d;
                        PendingOfflineSeconds = Math.Min(PendingOfflineSeconds, cap);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("Idle save load failed: " + ex.Message);
                loadedData = null;
                hasLoadedSave = false;
            }
        }

        static void BackupCurrentSave()
        {
            if (!File.Exists(SavePath))
                return;

            try
            {
                File.Copy(SavePath, BackupPath, overwrite: true);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("Idle save backup failed: " + ex.Message);
            }
        }

        static void EnsureRowArray(IdleGameSaveData data)
        {
            if (data.automatedRows == null || data.automatedRows.Length != IdleGameSaveData.RowCount)
            {
                var automated = new bool[IdleGameSaveData.RowCount];
                if (data.automatedRows != null)
                {
                    var copy = Math.Min(data.automatedRows.Length, automated.Length);
                    Array.Copy(data.automatedRows, automated, copy);
                }

                data.automatedRows = automated;
            }

            if (data.purchasedUpgrades == null || data.purchasedUpgrades.Length != IdleGameSaveData.UpgradeCount)
            {
                var upgrades = new bool[IdleGameSaveData.UpgradeCount];
                if (data.purchasedUpgrades != null)
                {
                    var copy = Math.Min(data.purchasedUpgrades.Length, upgrades.Length);
                    Array.Copy(data.purchasedUpgrades, upgrades, copy);
                }

                data.purchasedUpgrades = upgrades;
            }

            if (data.armyClassLevels == null || data.armyClassLevels.Length != IdleGameSaveData.ArmyClassCount)
            {
                var levels = new int[IdleGameSaveData.ArmyClassCount];
                for (var i = 0; i < levels.Length; i++)
                    levels[i] = 1;

                if (data.armyClassLevels != null)
                {
                    var copy = Math.Min(data.armyClassLevels.Length, levels.Length);
                    Array.Copy(data.armyClassLevels, levels, copy);
                }

                data.armyClassLevels = levels;
            }

            if (data.equippedItems == null || data.equippedItems.Length != IdleGameSaveData.EquippedItemCount)
            {
                var equipped = new ArmyEquippedItemSave[IdleGameSaveData.EquippedItemCount];
                if (data.equippedItems != null)
                {
                    var copy = Math.Min(data.equippedItems.Length, equipped.Length);
                    Array.Copy(data.equippedItems, equipped, copy);
                }

                data.equippedItems = equipped;
            }

            if (data.chestLevel < 0)
                data.chestLevel = 0;

            if (data.campaignHighestCleared < 0)
                data.campaignHighestCleared = 0;

            if (data.campaignSelectedStage < 1)
                data.campaignSelectedStage = 1;

            if (data.version < 8 || data.battleLives <= 0)
                data.battleLives = BattleResourcesManager.MaxLives;

            if (data.version < 8)
                data.battleEnergy = BattleResourcesManager.MaxEnergy;

            if (data.battleEnergy < 0 || data.battleEnergy > BattleResourcesManager.MaxEnergy)
                data.battleEnergy = BattleResourcesManager.MaxEnergy;

            if (data.battleLives > BattleResourcesManager.MaxLives)
                data.battleLives = BattleResourcesManager.MaxLives;

            if (data.battleLastEnergyLocalDateTicks <= 0)
                data.battleLastEnergyLocalDateTicks = DateTime.Now.Date.Ticks;

            if (data.adRewardUsesToday < 0)
                data.adRewardUsesToday = 0;

            if (data.adRewardUsesToday > RewardedAdManager.DailyLimit)
                data.adRewardUsesToday = RewardedAdManager.DailyLimit;

            if (data.adRewardLastLocalDateTicks <= 0)
                data.adRewardLastLocalDateTicks = DateTime.Now.Date.Ticks;

            if (data.version < 11)
            {
                if (data.itemCards < 0)
                    data.itemCards = 0;
                if (data.petCards < 0)
                    data.petCards = 0;
            }

            if (data.version < 12 || data.specialBossSave == null)
                data.specialBossSave ??= new SpecialBossSaveData();

            if (data.rows != null && data.rows.Length == IdleGameSaveData.RowCount)
                return;

            var rows = IdleGameSaveData.CreateEmpty().rows;
            if (data.rows != null)
            {
                foreach (var row in data.rows)
                {
                    if (row == null || row.rowNumber < 1 || row.rowNumber > IdleGameSaveData.RowCount)
                        continue;
                    rows[row.rowNumber - 1] = row;
                }
            }

            data.rows = rows;
        }

        void ApplyLoadedSave(IncomeUnit[] units)
        {
            if (saveApplied || !hasLoadedSave || loadedData == null)
                return;

            saveApplied = true;

            ApplyPlayerLevelFromSave(loadedData);

            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.SetMoney(loadedData.money);

            EnsureCardCurrencyManager();
            CardCurrencyManager.Instance?.SetFromSave(loadedData.itemCards, loadedData.petCards);

            if (IdleAutomationManager.Instance != null)
                IdleAutomationManager.Instance.ApplyAutomationSave(loadedData.automatedRows);

            if (IdleUpgradeManager.Instance != null)
                IdleUpgradeManager.Instance.ApplyUpgradeSave(loadedData.purchasedUpgrades);

            EnsureArmyRosterManager();
            ArmyRosterManager.Instance?.ApplyClassLevelsSave(loadedData.armyClassLevels);

            EnsureArmyEquipmentManager();
            ArmyEquipmentManager.Instance?.ApplyChestLevelSave(loadedData.chestLevel);
            ArmyEquipmentManager.Instance?.ApplyEquippedSave(loadedData.equippedItems);

            EnsureCampaignManager();
            CampaignManager.Instance?.ApplySave(loadedData.campaignHighestCleared, loadedData.campaignSelectedStage);

            EnsureBattleResourcesManager();
            BattleResourcesManager.Instance?.ApplySave(
                loadedData.battleLives,
                loadedData.battleEnergy,
                loadedData.battleNextLifeRegenUtcTicks,
                loadedData.battleLastEnergyLocalDateTicks);

            EnsurePetManager();
            PetManager.Instance?.ApplySave(loadedData.petSave);

            EnsureSpecialBossManager();
            SpecialBossManager.Instance?.ApplySave(loadedData.specialBossSave);

            EnsureRewardedAdManager();
            RewardedAdManager.Instance?.ApplySave(loadedData.adRewardUsesToday, loadedData.adRewardLastLocalDateTicks);

            var appliedRows = 0;
            var offlineSeconds = PendingOfflineSeconds;
            var offlineEarnings = 0d;

            foreach (var unit in units)
            {
                if (!TryGetRowSave(unit.RowNumber, out var rowSave))
                    continue;

                unit.ApplySaveState(rowSave.level, rowSave.progress, rowSave.isWorking);
                appliedRows++;
            }

            IdleRowSpeedManager.Instance?.RefreshFromScene();

            foreach (var unit in units)
            {
                if (!TryGetRowSave(unit.RowNumber, out _))
                    continue;

                offlineEarnings += unit.SimulateOfflineSeconds(offlineSeconds);
            }

            if (offlineEarnings > 0)
            {
                CurrencyManager.Instance?.Add(offlineEarnings);
                OfflineEarningsPopupUI.TryShow(offlineEarnings, offlineSeconds);
            }

            PendingOfflineSeconds = 0;

            if (appliedRows > 0)
                SaveToDisk();

            Debug.Log($"Idle save yüklendi ({appliedRows} satır). Dosya: {SavePath}");
        }

        bool TryGetRowSave(int rowNumber, out IdleRowSaveData rowSave)
        {
            rowSave = null;
            if (loadedData?.rows == null || rowNumber < 1 || rowNumber > loadedData.rows.Length)
                return false;

            rowSave = loadedData.rows[rowNumber - 1];
            return rowSave != null;
        }

        public void SaveToDisk()
        {
            if (!Application.isPlaying)
                return;

            try
            {
                var data = CaptureCurrentState();

                if (IsEmptyProgress(data) && FileHasProgressOnDisk())
                {
                    Debug.LogWarning(
                        "Idle save atlandı: boş durum mevcut ilerlemeli kaydın üzerine yazılacaktı.");
                    return;
                }

                var json = JsonUtility.ToJson(data, true);
                var directory = Path.GetDirectoryName(SavePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                if (File.Exists(SavePath) && !IsEmptyProgress(data))
                    BackupCurrentSave();

                File.WriteAllText(SavePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("Idle save write failed: " + ex.Message);
            }
        }

        static bool FileHasProgressOnDisk()
        {
            if (!File.Exists(SavePath))
                return false;

            try
            {
                var existing = JsonUtility.FromJson<IdleGameSaveData>(File.ReadAllText(SavePath));
                return existing != null && !IsEmptyProgress(existing);
            }
            catch
            {
                return false;
            }
        }

        static bool IsEmptyProgress(IdleGameSaveData data)
        {
            if (data == null)
                return true;

            if (data.money > 0.0001)
                return false;

            if (data.itemCards > 0 || data.petCards > 0)
                return false;

            if (data.lifetimeXp > 0.0001 || data.playerLevel > 1)
                return false;

            if (data.automatedRows != null)
            {
                for (var i = 0; i < data.automatedRows.Length; i++)
                {
                    if (data.automatedRows[i])
                        return false;
                }
            }

            if (data.purchasedUpgrades != null)
            {
                for (var i = 0; i < data.purchasedUpgrades.Length; i++)
                {
                    if (data.purchasedUpgrades[i])
                        return false;
                }
            }

            if (data.armyClassLevels != null)
            {
                for (var i = 0; i < data.armyClassLevels.Length; i++)
                {
                    if (data.armyClassLevels[i] > 1)
                        return false;
                }
            }

            if (data.chestLevel > 0)
                return false;

            if (data.campaignHighestCleared > 0)
                return false;

            if (data.equippedItems != null)
            {
                for (var i = 0; i < data.equippedItems.Length; i++)
                {
                    if (data.equippedItems[i].equipped)
                        return false;
                }
            }

            if (data.rows == null)
                return true;

            for (var i = 0; i < data.rows.Length; i++)
            {
                var row = data.rows[i];
                if (row == null)
                    continue;

                if (row.level > 0 || row.progress > 0.001f || row.isWorking)
                    return false;
            }

            return true;
        }

        static void EnsureArmyRosterManager()
        {
            if (ArmyRosterManager.Instance != null)
                return;

            var go = new GameObject("ArmyRosterManager");
            go.AddComponent<ArmyRosterManager>();
        }

        static void EnsureArmyEquipmentManager()
        {
            if (ArmyEquipmentManager.Instance != null)
                return;

            var go = new GameObject("ArmyEquipmentManager");
            go.AddComponent<ArmyEquipmentManager>();
        }

        static void EnsureCampaignManager()
        {
            if (CampaignManager.Instance != null)
                return;

            var go = new GameObject("CampaignManager");
            go.AddComponent<CampaignManager>();
        }

        static void EnsureBattleResourcesManager()
        {
            if (BattleResourcesManager.Instance != null)
                return;

            var go = new GameObject("BattleResourcesManager");
            go.AddComponent<BattleResourcesManager>();
        }

        static void EnsurePetManager()
        {
            if (PetManager.Instance != null)
                return;

            var go = new GameObject("PetManager");
            go.AddComponent<PetManager>();
        }

        static void EnsureSpecialBossManager()
        {
            if (SpecialBossManager.Instance != null)
                return;

            var go = new GameObject("SpecialBossManager");
            go.AddComponent<SpecialBossManager>();
        }

        static void EnsureRewardedAdManager()
        {
            if (RewardedAdManager.Instance != null)
                return;

            var go = new GameObject("RewardedAdManager");
            go.AddComponent<RewardedAdManager>();
        }

        static void EnsureCardCurrencyManager()
        {
            if (CardCurrencyManager.Instance != null)
                return;

            var go = new GameObject("CardCurrencyManager");
            go.AddComponent<CardCurrencyManager>();
        }

        static void MigrateSaveIfNeeded(IdleGameSaveData data)
        {
            if (data == null)
                return;

            if (data.version >= 13)
            {
                if (data.playerLevel < 1)
                    data.playerLevel = 1;
                if (data.lifetimeXp < 0)
                    data.lifetimeXp = 0;
                return;
            }

            var legacyXp = data.lifetimeGoldEarned > 0 ? data.lifetimeGoldEarned : data.lifetimeXp;
            var migratedLevel = PlayerLevelEconomy.MigrateLevelFromRebirthSave(
                legacyXp,
                data.goldSinceLastRebirth,
                data.rebirthPoints);

            data.lifetimeXp = Math.Max(legacyXp, data.lifetimeXp);
            data.playerLevel = Math.Max(migratedLevel, PlayerLevelEconomy.GetLevelForTotalXp(data.lifetimeXp));
            data.version = IdleGameSaveData.SaveVersion;
        }

        static void ApplyPlayerLevelFromSave(IdleGameSaveData data)
        {
            if (data == null)
                return;

            if (PlayerLevelManager.Instance == null)
            {
                var levelGo = new GameObject("PlayerLevelManager");
                levelGo.AddComponent<PlayerLevelManager>();
            }

            var xp = data.lifetimeXp > 0 ? data.lifetimeXp : data.lifetimeGoldEarned;
            var level = data.playerLevel > 0 ? data.playerLevel : 1;
            PlayerLevelManager.Instance.ApplySave(xp, level);
        }

        static void CapturePlayerLevelInto(IdleGameSaveData data)
        {
            if (data == null || PlayerLevelManager.Instance == null)
                return;

            data.lifetimeXp = PlayerLevelManager.Instance.LifetimeXp;
            data.playerLevel = PlayerLevelManager.Instance.PlayerLevel;
        }

        IdleGameSaveData CaptureCurrentState()
        {
            var data = IdleGameSaveData.CreateEmpty();
            data.version = IdleGameSaveData.SaveVersion;
            data.lastUtcTicks = DateTime.UtcNow.Ticks;
            data.money = CurrencyManager.Instance != null ? CurrencyManager.Instance.Money : 0;
            data.itemCards = CardCurrencyManager.Instance != null ? CardCurrencyManager.Instance.ItemCards : 0;
            data.petCards = CardCurrencyManager.Instance != null ? CardCurrencyManager.Instance.PetCards : 0;

            CapturePlayerLevelInto(data);

            if (IdleAutomationManager.Instance != null)
            {
                for (var i = 0; i < IdleGameSaveData.RowCount; i++)
                    data.automatedRows[i] = IdleAutomationManager.Instance.IsAutomated(i + 1);
            }

            if (IdleUpgradeManager.Instance != null)
                data.purchasedUpgrades = IdleUpgradeManager.Instance.CapturePurchasedStates();

            if (ArmyRosterManager.Instance != null)
                data.armyClassLevels = ArmyRosterManager.Instance.CaptureClassLevels();

            if (ArmyEquipmentManager.Instance != null)
            {
                data.chestLevel = ArmyEquipmentManager.Instance.ChestLevel;
                data.equippedItems = ArmyEquipmentManager.Instance.CaptureEquippedSave();
            }

            if (CampaignManager.Instance != null)
            {
                data.campaignHighestCleared = CampaignManager.Instance.HighestClearedStage;
                data.campaignSelectedStage = CampaignManager.Instance.SelectedStage;
            }

            if (BattleResourcesManager.Instance != null)
            {
                BattleResourcesManager.Instance.CaptureSave(
                    out data.battleLives,
                    out data.battleEnergy,
                    out data.battleNextLifeRegenUtcTicks,
                    out data.battleLastEnergyLocalDateTicks);
            }

            if (PetManager.Instance != null)
                data.petSave = PetManager.Instance.CaptureSave();

            if (SpecialBossManager.Instance != null)
                data.specialBossSave = SpecialBossManager.Instance.CaptureSave();

            if (RewardedAdManager.Instance != null)
                RewardedAdManager.Instance.CaptureSave(out data.adRewardUsesToday, out data.adRewardLastLocalDateTicks);

            var units = FindObjectsByType<IncomeUnit>(FindObjectsInactive.Include);
            foreach (var unit in units)
            {
                var index = unit.RowNumber - 1;
                if (index < 0 || index >= IdleGameSaveData.RowCount)
                    continue;

                data.rows[index] = new IdleRowSaveData
                {
                    rowNumber = unit.RowNumber,
                    level = unit.Level,
                    progress = unit.SavedProgress,
                    isWorking = unit.SavedIsWorking
                };
            }

            return data;
        }
    }
}
