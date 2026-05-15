using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradeItem : MonoBehaviour
{
    private UpgradeData data;
    private int currentLevel = 0;

    [Header("UI References")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI statsText;
    public Button buyButton;

    public void Setup(UpgradeData upgradeData)
    {
        data = upgradeData;
        UpdateUI();
    }

    public void BuyUpgrade()
    {
        double cost = data.GetCostForLevel(currentLevel);

        if (GameManager.instance.money >= cost)
        {
            GameManager.instance.money -= cost;
            currentLevel++;

            ApplyBonus();
            UpdateUI();
        }
    }

    private void ApplyBonus()
    {
        // Перевіряємо тип апгрейду та додаємо бонус до GameManager
        if (data.type == UpgradeType.SalesSpeedBoost)
        {
            GameManager.instance.salesSpeedBonus += data.bonusValue;
        }
        // Тут пізніше можна додати логіку для PriceBoost або ProductionBoost
    }

    private void UpdateUI()
    {
        nameText.text = data.upgradeName;
        descriptionText.text = data.description;
        
        double nextCost = data.GetCostForLevel(currentLevel);
        statsText.text = $"Cost: ${Utilities.FormatNumber(nextCost)} | Lvl: {currentLevel}";
    }
}