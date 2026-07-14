using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI-картка для одного престиж-апгрейду в магазині акцій.
/// Показує назву, опис, поточний рівень, ціну та кнопку покупки.
/// </summary>
public class PrestigeUpgradeItem : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI costText;
    public Button buyButton;

    private PrestigeUpgradeData data;

    public void Setup(PrestigeUpgradeData upgradeData)
    {
        data = upgradeData;
        UpdateUI();
    }

    public void BuyUpgrade()
    {
        if (PrestigeManager.Instance != null && data != null)
        {
            if (PrestigeManager.Instance.BuyUpgrade(data))
            {
                UpdateUI();
            }
        }
    }

    public void UpdateUI()
    {
        if (data == null || PrestigeManager.Instance == null) return;

        int currentLevel = PrestigeManager.Instance.GetUpgradeLevel(data);
        bool isMaxed = currentLevel >= data.maxLevel;

        nameText.text = data.upgradeName;
        descriptionText.text = data.description;

        levelText.text = isMaxed
            ? "Lv " + currentLevel + " (MAX)"
            : "Lv " + currentLevel + " / " + data.maxLevel;

        if (isMaxed)
        {
            costText.text = "MAXED";
            buyButton.interactable = false;
        }
        else
        {
            double cost = data.GetCostForLevel(currentLevel);
            costText.text = Utilities.FormatNumber(cost) + " Shares";
            buyButton.interactable = PrestigeManager.Instance.CanBuyUpgrade(data);
        }
    }

    private void Update()
    {
        // Оновлюємо стан кнопки кожен кадр (щоб реагувати на зміну балансу акцій)
        if (data != null && PrestigeManager.Instance != null)
        {
            int currentLevel = PrestigeManager.Instance.GetUpgradeLevel(data);
            bool isMaxed = currentLevel >= data.maxLevel;
            buyButton.interactable = !isMaxed && PrestigeManager.Instance.CanBuyUpgrade(data);
        }
    }
}
