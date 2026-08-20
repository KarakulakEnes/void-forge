using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class CurrencyDisplay : MonoBehaviour
    {
        [SerializeField] Text moneyText;
        [SerializeField] Text cardsText;
        [SerializeField] string prefix = "Altın: ";

        void Awake()
        {
            EnsureCardsLine();
        }

        void OnEnable()
        {
            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.OnMoneyChanged += RefreshMoney;
                RefreshMoney(CurrencyManager.Instance.Money);
            }

            if (CardCurrencyManager.Instance != null)
            {
                CardCurrencyManager.Instance.OnItemCardsChanged += OnItemCardsChanged;
                CardCurrencyManager.Instance.OnPetCardsChanged += OnPetCardsChanged;
                RefreshCards();
            }
        }

        void OnDisable()
        {
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged -= RefreshMoney;

            if (CardCurrencyManager.Instance != null)
            {
                CardCurrencyManager.Instance.OnItemCardsChanged -= OnItemCardsChanged;
                CardCurrencyManager.Instance.OnPetCardsChanged -= OnPetCardsChanged;
            }
        }

        void OnItemCardsChanged(int _) => RefreshCards();
        void OnPetCardsChanged(int _) => RefreshCards();

        void RefreshMoney(double amount)
        {
            if (moneyText != null)
                moneyText.text = prefix + NumberFormatUtility.Format(amount);
        }

        void RefreshCards()
        {
            if (cardsText == null)
                return;

            var cards = CardCurrencyManager.Instance;
            if (cards == null)
            {
                cardsText.text = string.Empty;
                return;
            }

            cardsText.text = "Eşya kartı: " + cards.ItemCards + "  ·  Pet kartı: " + cards.PetCards;
        }

        void EnsureCardsLine()
        {
            if (cardsText != null || moneyText == null)
                return;

            var go = new GameObject("CardsText", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(moneyText.transform.parent, false);

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(1f, 0.5f);
            rect.offsetMin = new Vector2(8f, 4f);
            rect.offsetMax = new Vector2(-8f, 0f);

            cardsText = go.GetComponent<Text>();
            cardsText.font = moneyText.font;
            cardsText.fontSize = Mathf.Max(22, moneyText.fontSize - 14);
            cardsText.alignment = TextAnchor.MiddleCenter;
            cardsText.color = new Color(0.78f, 0.84f, 0.92f, 1f);
            cardsText.supportRichText = false;

            var moneyRect = moneyText.rectTransform;
            moneyRect.anchorMin = new Vector2(0f, 0.5f);
            moneyRect.anchorMax = new Vector2(1f, 1f);
            moneyRect.offsetMin = new Vector2(8f, 0f);
            moneyRect.offsetMax = new Vector2(-8f, -4f);
        }
    }
}
