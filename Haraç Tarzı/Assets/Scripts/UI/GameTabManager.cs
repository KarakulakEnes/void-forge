using System;
using UnityEngine;

namespace IdleGame.UI
{
    public class GameTabManager : MonoBehaviour
    {
        public static GameTabManager Instance { get; private set; }

        const string ContentAreaName = "TabContentArea";
        const string TabBarName = "TabBar";

        [SerializeField] GameObject[] tabPanels = new GameObject[GameTabIds.Count];
        [SerializeField] GameTabButton[] tabButtons = new GameTabButton[GameTabIds.Count];
        [SerializeField] GameObject[] economyOnlyUi;

        [SerializeField] GameTabId startTab = GameTabId.Economy;

        public GameTabId CurrentTab { get; private set; } = GameTabId.Economy;
        public event Action<GameTabId> OnTabChanged;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            TryAutoWire();
            SelectTab(startTab, false);
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void SelectTab(GameTabId tab)
        {
            SelectTab(tab, true);
        }

        public void SelectTab(int index)
        {
            if (index < 0 || index >= GameTabIds.Count)
                return;

            SelectTab((GameTabId)index);
        }

        public void RefreshEconomyChrome()
        {
            var root = FindUiRoot();
            if (root != null)
                WireEconomyOnlyUi(root);

            SelectTab(CurrentTab, false);
        }

        public void RefreshTabWiring()
        {
            var root = FindUiRoot();
            if (root == null)
                return;

            WirePanels(root);
            WireButtons(root);
            WireEconomyOnlyUi(root);
            SelectTab(CurrentTab, false);
        }

        void SelectTab(GameTabId tab, bool notify)
        {
            CurrentTab = tab;
            var tabIndex = (int)tab;

            for (var i = 0; i < tabPanels.Length; i++)
            {
                if (tabPanels[i] == null)
                    continue;

                var isSelected = i == tabIndex;

                // Kazanç satırları bu panelde; SetActive(false) geliri durdurur.
                if (i == (int)GameTabId.Economy)
                {
                    if (!tabPanels[i].activeSelf)
                        tabPanels[i].SetActive(true);

                    SetPanelVisible(tabPanels[i], isSelected);
                    if (isSelected)
                        tabPanels[i].transform.SetAsLastSibling();
                    continue;
                }

                tabPanels[i].SetActive(isSelected);
                if (isSelected)
                    tabPanels[i].transform.SetAsLastSibling();
            }

            for (var i = 0; i < tabButtons.Length; i++)
            {
                if (tabButtons[i] == null)
                    continue;

                tabButtons[i].SetSelected(i == tabIndex);
            }

            var showEconomyUi = tab == GameTabId.Economy;
            if (economyOnlyUi != null)
            {
                foreach (var go in economyOnlyUi)
                {
                    if (go != null)
                        go.SetActive(showEconomyUi);
                }
            }

            if (notify)
                OnTabChanged?.Invoke(tab);
        }

        void TryAutoWire()
        {
            var root = FindUiRoot();
            if (root == null)
                return;

            if (NeedsPanelWire())
                WirePanels(root);

            if (NeedsButtonWire())
                WireButtons(root);

            WireEconomyOnlyUi(root);
        }

        static Transform FindUiRoot()
        {
            var canvas = GameObject.Find("IdleGameCanvas");
            if (canvas == null)
                return null;

            return canvas.transform.Find("Root") ?? canvas.transform;
        }

        bool NeedsPanelWire()
        {
            if (tabPanels == null || tabPanels.Length != GameTabIds.Count)
                return true;

            for (var i = 0; i < tabPanels.Length; i++)
            {
                if (tabPanels[i] == null)
                    return true;
            }

            return false;
        }

        bool NeedsButtonWire()
        {
            if (tabButtons == null || tabButtons.Length != GameTabIds.Count)
                return true;

            for (var i = 0; i < tabButtons.Length; i++)
            {
                if (tabButtons[i] == null)
                    return true;
            }

            return false;
        }

        void WirePanels(Transform root)
        {
            tabPanels = new GameObject[GameTabIds.Count];
            var content = root.Find(ContentAreaName);
            if (content == null)
                return;

            tabPanels[0] = content.Find("Tab_Economy")?.gameObject;
            tabPanels[1] = content.Find("Tab_Chest")?.gameObject;
            tabPanels[2] = content.Find("Tab_Army")?.gameObject;
            tabPanels[3] = content.Find("Tab_Battle")?.gameObject;
            tabPanels[4] = content.Find("Tab_Pet")?.gameObject;
            tabPanels[5] = content.Find("Tab_SpecialBoss")?.gameObject;
        }

        void WireButtons(Transform root)
        {
            tabButtons = new GameTabButton[GameTabIds.Count];
            var bar = root.Find(TabBarName);
            if (bar == null)
                return;

            tabButtons[0] = bar.Find("TabBtn_Economy")?.GetComponent<GameTabButton>();
            tabButtons[1] = bar.Find("TabBtn_Chest")?.GetComponent<GameTabButton>();
            tabButtons[2] = bar.Find("TabBtn_Army")?.GetComponent<GameTabButton>();
            tabButtons[3] = bar.Find("TabBtn_Battle")?.GetComponent<GameTabButton>();
            tabButtons[4] = bar.Find("TabBtn_Pet")?.GetComponent<GameTabButton>();
            tabButtons[5] = bar.Find("TabBtn_SpecialBoss")?.GetComponent<GameTabButton>();
        }

        void WireEconomyOnlyUi(Transform root)
        {
            economyOnlyUi = new[]
            {
                root.Find("AdRewardButton")?.gameObject,
                root.Find("AutomationButton")?.gameObject,
                root.Find("UpgradeButton")?.gameObject,
                root.Find("LevelButton")?.gameObject ?? root.Find("RebirthButton")?.gameObject
            };
        }

        static void SetPanelVisible(GameObject panel, bool visible)
        {
            if (panel == null)
                return;

            var group = panel.GetComponent<CanvasGroup>();
            if (group == null)
                group = panel.AddComponent<CanvasGroup>();

            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }
    }
}
