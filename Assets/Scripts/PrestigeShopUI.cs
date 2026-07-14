using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// UI-менеджер магазину престиж-апгрейдів.
/// Спавнить картки апгрейдів та оновлює баланс акцій.
/// </summary>
public class PrestigeShopUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject shopPanel;          // Основна панель магазину
    [SerializeField] private Transform contentContainer;    // Контейнер для карток (Content у ScrollView)
    [SerializeField] private GameObject cardPrefab;         // Префаб картки PrestigeUpgradeCard
    [SerializeField] private TextMeshProUGUI balanceText;   // Текст балансу акцій
    [SerializeField] private Button closeButton;            // Кнопка закриття

    private List<PrestigeUpgradeItem> spawnedCards = new List<PrestigeUpgradeItem>();
    private bool isPopulated = false;

    private void Awake()
    {
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseShop);
        }
    }

    /// <summary>
    /// Відкрити магазин престиж-апгрейдів
    /// </summary>
    public void OpenShop()
    {
        if (shopPanel == null) return;

        // Спавнимо картки при першому відкритті
        if (!isPopulated)
        {
            PopulateShop();
            isPopulated = true;
        }

        // Оновлюємо UI всіх карток
        foreach (var card in spawnedCards)
        {
            card.UpdateUI();
        }

        UpdateBalanceText();
        shopPanel.SetActive(true);
    }

    /// <summary>
    /// Закрити магазин
    /// </summary>
    public void CloseShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
    }

    /// <summary>
    /// Спавнити картки для всіх престиж-апгрейдів
    /// </summary>
    private void PopulateShop()
    {
        if (PrestigeManager.Instance == null || contentContainer == null || cardPrefab == null) return;

        foreach (var upgradeData in PrestigeManager.Instance.upgradesData)
        {
            if (upgradeData == null) continue;

            GameObject card = Instantiate(cardPrefab, contentContainer);
            PrestigeUpgradeItem item = card.GetComponent<PrestigeUpgradeItem>();
            if (item != null)
            {
                item.Setup(upgradeData);
                spawnedCards.Add(item);
            }
        }
    }

    private void Update()
    {
        // Оновлюємо баланс, якщо магазин відкритий
        if (shopPanel != null && shopPanel.activeSelf)
        {
            UpdateBalanceText();
        }
    }

    private void UpdateBalanceText()
    {
        if (balanceText != null && PrestigeManager.Instance != null)
        {
            balanceText.text = "Available: " + Utilities.FormatNumber(PrestigeManager.Instance.spendableShares) + " Shares";
        }
    }
}
