using IdleGame.Army;
using IdleGame.Battle;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class SpecialBossTabUI : MonoBehaviour
    {
        struct BossPanelRefs
        {
            public Text titleLabel;
            public Text infoLabel;
            public Text attemptsLabel;
            public Button fightButton;
            public Text fightButtonLabel;
            public Image fightButtonImage;
            public Button adButton;
            public Text adButtonLabel;
            public Image adButtonImage;
        }

        [SerializeField] Text statusLabel;
        [SerializeField] Text playerHpLabel;
        [SerializeField] Text enemyHpLabel;
        [SerializeField] Slider playerHpSlider;
        [SerializeField] Slider enemyHpSlider;
        readonly BossPanelRefs[] panels = new BossPanelRefs[SpecialBossIds.Count];

        void Awake()
        {
            AutomationUIStyles.EnsureAssets();
            EnsureManagers();
            WireFromHierarchy();
            if (transform.Find("Body") == null)
                BuildNow();
            else
                EnsureBossPanels();

            BindPanelListeners();
            RefreshAll();
        }

        void OnEnable()
        {
            if (SpecialBossManager.Instance != null)
                SpecialBossManager.Instance.OnStateChanged += RefreshAll;
            if (SpecialBossBattleManager.Instance != null)
            {
                SpecialBossBattleManager.Instance.OnBattleTick += HandleBattleTick;
                SpecialBossBattleManager.Instance.OnFightEnded += HandleFightEnded;
            }
            if (CampaignManager.Instance != null)
                CampaignManager.Instance.OnCampaignChanged += RefreshAll;

            RefreshAll();
        }

        void OnDisable()
        {
            if (SpecialBossManager.Instance != null)
                SpecialBossManager.Instance.OnStateChanged -= RefreshAll;
            if (SpecialBossBattleManager.Instance != null)
            {
                SpecialBossBattleManager.Instance.OnBattleTick -= HandleBattleTick;
                SpecialBossBattleManager.Instance.OnFightEnded -= HandleFightEnded;
            }
            if (CampaignManager.Instance != null)
                CampaignManager.Instance.OnCampaignChanged -= RefreshAll;
        }

        void OnDestroy() => UnbindPanelListeners();

        void Update()
        {
            if (!isActiveAndEnabled)
                return;

            if (SpecialBossBattleManager.Instance != null &&
                SpecialBossBattleManager.Instance.IsRunning &&
                SpecialBossBattleManager.Instance.ActiveBoss == SpecialBossType.Immortal)
            {
                RefreshImmortalTimer();
            }
        }

        public void BuildNow()
        {
            if (transform.Find("Body") != null)
            {
                WireFromHierarchy();
                EnsureBossPanels();
                BindPanelListeners();
                RefreshAll();
                return;
            }

            AutomationUIStyles.Stretch((RectTransform)transform);

            var body = new GameObject("Body", typeof(RectTransform), typeof(VerticalLayoutGroup));
            body.transform.SetParent(transform, false);
            AutomationUIStyles.Stretch(body.GetComponent<RectTransform>());
            var vlg = body.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 14, 14, 14);
            vlg.spacing = 10;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            statusLabel = CreateLine(body.transform, "Status", 17, FontStyle.Italic, AutomationUIStyles.Subtitle, 64f);
            statusLabel.alignment = TextAnchor.UpperLeft;

            playerHpLabel = CreateLine(body.transform, "PlayerHpLabel", 17, FontStyle.Normal, Color.white, 26f);
            playerHpSlider = CreateHpBar(body.transform, "PlayerHpBar");
            enemyHpLabel = CreateLine(body.transform, "EnemyHpLabel", 17, FontStyle.Normal, Color.white, 26f);
            enemyHpSlider = CreateHpBar(body.transform, "EnemyHpBar");

            for (var i = 0; i < SpecialBossIds.Count; i++)
                panels[i] = CreateBossPanel(body.transform, (SpecialBossType)i);

            WireFromHierarchy();
            BindPanelListeners();
            RefreshAll();
        }

        BossPanelRefs CreateBossPanel(Transform parent, SpecialBossType type)
        {
            var panelGo = new GameObject("BossPanel_" + type, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            panelGo.transform.SetParent(parent, false);
            panelGo.GetComponent<LayoutElement>().preferredHeight = 168f;
            AutomationUIStyles.SetupImage(panelGo.GetComponent<Image>(), new Color(0.1f, 0.12f, 0.18f, 0.95f));

            var vlg = panelGo.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 12, 10, 10);
            vlg.spacing = 6;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var refs = new BossPanelRefs
            {
                titleLabel = CreateLine(panelGo.transform, "Title", 22, FontStyle.Bold, AutomationUIStyles.Gold, 30f),
                infoLabel = CreateLine(panelGo.transform, "Info", 16, FontStyle.Normal, AutomationUIStyles.Subtitle, 40f),
                attemptsLabel = CreateLine(panelGo.transform, "Attempts", 16, FontStyle.Normal, Color.white, 24f)
            };

            var btnRow = new GameObject("Buttons", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            btnRow.transform.SetParent(panelGo.transform, false);
            btnRow.GetComponent<LayoutElement>().preferredHeight = 44f;
            var hlg = btnRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            refs.fightButton = CreateActionButton(btnRow.transform, "Fight", out refs.fightButtonLabel, out refs.fightButtonImage, AutomationUIStyles.BuyReady);
            refs.adButton = CreateActionButton(btnRow.transform, "Ad", out refs.adButtonLabel, out refs.adButtonImage, AutomationUIStyles.OpenBtn);

            return refs;
        }

        void EnsureBossPanels()
        {
            var body = transform.Find("Body");
            if (body == null)
                return;

            for (var i = 0; i < SpecialBossIds.Count; i++)
            {
                var type = (SpecialBossType)i;
                if (body.Find("BossPanel_" + type) != null)
                    continue;

                panels[i] = CreateBossPanel(body, type);
            }

            WireBossPanelsFromHierarchy(body);
        }

        void BindPanelListeners()
        {
            UnbindPanelListeners();
            for (var i = 0; i < SpecialBossIds.Count; i++)
            {
                var type = (SpecialBossType)i;
                if (panels[i].fightButton != null)
                    panels[i].fightButton.onClick.AddListener(() => OnFightClicked(type));
                if (panels[i].adButton != null)
                    panels[i].adButton.onClick.AddListener(() => OnAdClicked(type));
            }
        }

        void UnbindPanelListeners()
        {
            for (var i = 0; i < panels.Length; i++)
            {
                panels[i].fightButton?.onClick.RemoveAllListeners();
                panels[i].adButton?.onClick.RemoveAllListeners();
            }
        }

        void OnFightClicked(SpecialBossType type)
        {
            SpecialBossBattleManager.Instance?.TryStartFight(type);
            RefreshAll();
        }

        void OnAdClicked(SpecialBossType type)
        {
            SpecialBossManager.Instance?.TryStartWatchAd(type);
            RefreshAll();
        }

        void HandleBattleTick(BattleTickResult tick, BattleFighterState player, BattleFighterState enemy)
        {
            SetHpBar(playerHpSlider, playerHpLabel, "Ordu", player);
            SetHpBar(enemyHpSlider, enemyHpLabel, "Boss", enemy);

            if (statusLabel != null &&
                SpecialBossBattleManager.Instance != null &&
                SpecialBossBattleManager.Instance.IsRunning &&
                SpecialBossBattleManager.Instance.ActiveBoss != SpecialBossType.Immortal)
            {
                statusLabel.text = BattleCombatEngine.FormatTickStatusLine(tick);
            }
        }

        void HandleFightEnded(SpecialBossFightResult result)
        {
            ResetHpBars();
            SpecialBossRewardPopupUI.TryShow(result);

            if (statusLabel != null)
            {
                if (result.bossType == SpecialBossType.Immortal)
                {
                    statusLabel.text = "Son savaş: " + NumberFormatUtility.Format(result.damageDealt) +
                                       " hasar → +" + NumberFormatUtility.Format(result.goldReward) + " altın";
                }
                else if (result.playerWon)
                {
                    var reward = result.bossType == SpecialBossType.ItemCard
                        ? "+" + result.itemCardsReward + " eşya kartı"
                        : "+" + result.petCardsReward + " pet kartı";
                    statusLabel.text = SpecialBossCatalog.GetDisplayName(result.bossType) + " sv" + result.bossLevel +
                                       " — " + reward;
                }
                else
                {
                    statusLabel.text = SpecialBossCatalog.GetDisplayName(result.bossType) + " sv" + result.bossLevel +
                                       " — yenildin.";
                }
            }

            RefreshBossPanelsOnly();
        }

        void RefreshImmortalTimer()
        {
            var battle = SpecialBossBattleManager.Instance;
            if (battle == null || statusLabel == null)
                return;

            statusLabel.text = $"Ölümsüz boss — kalan: {battle.ImmortalTimeRemaining:0}s · Hasar: " +
                               NumberFormatUtility.Format(battle.ImmortalDamageDealt) +
                               " (boss sana vurmaz)";
        }

        void RefreshAll()
        {
            var manager = SpecialBossManager.Instance;
            if (manager == null)
                return;

            if (SpecialBossBattleManager.Instance != null && SpecialBossBattleManager.Instance.IsRunning)
            {
                if (SpecialBossBattleManager.Instance.ActiveBoss == SpecialBossType.Immortal)
                    RefreshImmortalTimer();
            }
            else if (statusLabel != null && string.IsNullOrWhiteSpace(statusLabel.text))
            {
                statusLabel.text = "Günde 2 ücretsiz hak · reklamla +2 ek hak (reklam başı 1).";
            }

            if (SpecialBossBattleManager.Instance == null || !SpecialBossBattleManager.Instance.IsRunning)
                ResetHpBars();

            RefreshBossPanelsOnly();
        }

        void RefreshBossPanelsOnly()
        {
            for (var i = 0; i < SpecialBossIds.Count; i++)
                RefreshBossPanel((SpecialBossType)i, panels[i]);
        }

        void RefreshBossPanel(SpecialBossType type, BossPanelRefs panel)
        {
            var manager = SpecialBossManager.Instance;
            if (manager == null)
                return;

            var unlocked = manager.IsBossUnlocked(type);
            var lockReason = manager.GetLockReason(type);
            var remaining = manager.GetRemainingAttempts(type);
            var fights = manager.GetFightsToday(type);
            var adWatches = manager.GetAdWatchesToday(type);
            var canFight = manager.CanStartFight(type);
            var canAd = manager.CanWatchAdForAttempt(type);
            var watchingAd = manager.IsWatchingAd && manager.AdWatchTarget == type;

            if (panel.titleLabel != null)
            {
                panel.titleLabel.text = type == SpecialBossType.Immortal
                    ? SpecialBossCatalog.GetDisplayName(type)
                    : SpecialBossCatalog.GetDisplayName(type) + " · Sv " + manager.GetBossLevel(type);
            }

            if (panel.infoLabel != null)
            {
                if (!unlocked)
                    panel.infoLabel.text = lockReason;
                else if (type == SpecialBossType.Immortal)
                    panel.infoLabel.text = SpecialBossCatalog.GetDescription(type) + " Boss sana hasar vermez.";
                else if (type == SpecialBossType.ItemCard)
                    panel.infoLabel.text = SpecialBossCatalog.GetDescription(type) + " Ödül: " +
                                           SpecialBossEconomy.GetItemCardRewardPreview(manager.GetBossLevel(type));
                else
                    panel.infoLabel.text = SpecialBossCatalog.GetDescription(type) + " Ödül: " +
                                           SpecialBossEconomy.GetPetCardRewardPreview(manager.GetBossLevel(type));
            }

            if (panel.attemptsLabel != null)
            {
                panel.attemptsLabel.text = unlocked
                    ? $"Bugün: {remaining} hak · kullanılan {fights} · reklam {adWatches}/{SpecialBossEconomy.DailyAdAttemptsMax}"
                    : "—";
            }

            if (panel.fightButtonLabel != null)
            {
                if (!unlocked)
                    panel.fightButtonLabel.text = "Kilitli";
                else if (watchingAd)
                    panel.fightButtonLabel.text = "Reklam…";
                else
                    panel.fightButtonLabel.text = "Savaş";
            }

            if (panel.fightButton != null)
                panel.fightButton.interactable = canFight && !watchingAd;
            if (panel.fightButtonImage != null)
                panel.fightButtonImage.color = canFight && !watchingAd
                    ? AutomationUIStyles.BuyReady
                    : AutomationUIStyles.BuyLocked;

            if (panel.adButtonLabel != null)
            {
                if (!unlocked)
                    panel.adButtonLabel.text = "—";
                else if (watchingAd)
                    panel.adButtonLabel.text = Mathf.CeilToInt(manager.WatchSecondsRemaining) + " sn";
                else
                    panel.adButtonLabel.text = "Reklam +1 hak";
            }

            if (panel.adButton != null)
                panel.adButton.interactable = (canAd || watchingAd) && unlocked;
            if (panel.adButtonImage != null)
                panel.adButtonImage.color = canAd || watchingAd
                    ? AutomationUIStyles.OpenBtn
                    : AutomationUIStyles.BuyLocked;
        }

        void ResetHpBars()
        {
            var stats = ArmyRosterManager.Instance != null
                ? ArmyRosterManager.Instance.GetTotalArmyStats()
                : default;
            var fighter = BattleCombatEngine.CreateFighter(stats);
            SetHpBar(playerHpSlider, playerHpLabel, "Ordu", fighter);
            SetHpBar(enemyHpSlider, enemyHpLabel, "Boss", fighter);
        }

        static void SetHpBar(Slider slider, Text label, string prefix, BattleFighterState fighter)
        {
            if (slider != null)
            {
                slider.minValue = 0f;
                slider.maxValue = 1f;
                slider.value = fighter.maxHealth > 0d ? (float)(fighter.currentHealth / fighter.maxHealth) : 0f;
            }

            if (label != null)
            {
                label.text = prefix + " " + NumberFormatUtility.Format(fighter.currentHealth) + " / " +
                             NumberFormatUtility.Format(fighter.maxHealth);
            }
        }

        static void EnsureManagers()
        {
            if (SpecialBossManager.Instance == null)
            {
                var go = new GameObject("SpecialBossManager");
                go.AddComponent<SpecialBossManager>();
            }

            if (SpecialBossBattleManager.Instance == null)
            {
                var go = new GameObject("SpecialBossBattleManager");
                go.AddComponent<SpecialBossBattleManager>();
            }

            if (ArmyRosterManager.Instance == null)
            {
                var go = new GameObject("ArmyRosterManager");
                go.AddComponent<ArmyRosterManager>();
            }
        }

        void WireFromHierarchy()
        {
            var body = transform.Find("Body");
            if (body == null)
                return;

            statusLabel ??= body.Find("Status")?.GetComponent<Text>();
            playerHpLabel ??= body.Find("PlayerHpLabel")?.GetComponent<Text>();
            enemyHpLabel ??= body.Find("EnemyHpLabel")?.GetComponent<Text>();
            playerHpSlider ??= body.Find("PlayerHpBar")?.GetComponent<Slider>();
            enemyHpSlider ??= body.Find("EnemyHpBar")?.GetComponent<Slider>();
            WireBossPanelsFromHierarchy(body);
        }

        void WireBossPanelsFromHierarchy(Transform body)
        {
            for (var i = 0; i < SpecialBossIds.Count; i++)
            {
                var type = (SpecialBossType)i;
                var panelTr = body.Find("BossPanel_" + type);
                if (panelTr == null)
                    continue;

                panels[i].titleLabel = panelTr.Find("Title")?.GetComponent<Text>();
                panels[i].infoLabel = panelTr.Find("Info")?.GetComponent<Text>();
                panels[i].attemptsLabel = panelTr.Find("Attempts")?.GetComponent<Text>();

                var buttons = panelTr.Find("Buttons");
                if (buttons == null)
                    continue;

                var fight = buttons.Find("Fight");
                panels[i].fightButton = fight?.GetComponent<Button>();
                panels[i].fightButtonLabel = fight?.Find("Label")?.GetComponent<Text>();
                panels[i].fightButtonImage = fight?.GetComponent<Image>();

                var ad = buttons.Find("Ad");
                panels[i].adButton = ad?.GetComponent<Button>();
                panels[i].adButtonLabel = ad?.Find("Label")?.GetComponent<Text>();
                panels[i].adButtonImage = ad?.GetComponent<Image>();
            }
        }

        static Text CreateLine(Transform parent, string name, int size, FontStyle style, Color color, float height)
        {
            var text = AutomationUIStyles.CreateText(parent, name, size, TextAnchor.MiddleLeft, color, style);
            text.gameObject.AddComponent<LayoutElement>().preferredHeight = height;
            return text;
        }

        static Slider CreateHpBar(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Slider), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().preferredHeight = 22f;
            var slider = go.GetComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            slider.interactable = false;
            return slider;
        }

        static Button CreateActionButton(Transform parent, string name, out Text label, out Image image, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            image = go.GetComponent<Image>();
            AutomationUIStyles.SetupImage(image, color);
            var button = AutomationUIStyles.SetupButton(go, color, color * 1.08f);
            label = AutomationUIStyles.CreateText(go.transform, "Label", 18, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(label.GetComponent<RectTransform>());
            return button;
        }
    }
}
