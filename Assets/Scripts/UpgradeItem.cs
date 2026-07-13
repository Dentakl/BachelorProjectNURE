using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradeItem : MonoBehaviour
{
    private UpgradeData data;

    [Header("UI References")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI statsText;
    public Button buyButton;

    [Header("Optional UI References")]
    public Image targetIconElement; // Необов'язкове поле для іконки працівника

    public void Setup(UpgradeData upgradeData)
    {
        data = upgradeData;
        UpdateUI();
    }

    // Викликається кнопкою "Buy" на картці
    public void BuyUpgrade()
    {
        double cost = data.baseCost; // Ціна тепер статична

        if (GameManager.Instance.money >= cost)
        {
            GameManager.Instance.money -= cost;

            // Кажемо менеджеру, що ми купили це, і передаємо свій GameObject для знищення
            if (UpgradeManager.Instance != null)
            {
                UpgradeManager.Instance.PurchaseUpgrade(data, gameObject);
            }
        }
    }

    private void UpdateUI()
    {
        nameText.text = data.upgradeName;
        
        // 1. Текст для кого призначений апгрейд
        string targetText = data.targetWorker != null ? $"For: {data.targetWorker.workerName}" : "Global Effect";
        
        // 2. Форматування опису бонусу
        string bonusText = "";
        switch (data.type)
        {
            case UpgradeType.ProductionBoost:
                bonusText = $"+{data.bonusValue}% Code Production";
                break;
            case UpgradeType.SalesSpeedBoost:
                bonusText = $"+{data.bonusValue}% Sales Speed";
                break;
            case UpgradeType.PriceBoost:
                bonusText = $"+{data.bonusValue}% Code Price";
                break;
            case UpgradeType.ClickCodeBoost:
                bonusText = $"+{data.bonusValue}% Write Code Power";
                break;
            case UpgradeType.ClickSellBoost:
                bonusText = $"+{data.bonusValue}% Sell Code Power";
                break;
        }

        descriptionText.text = $"{data.description}\n<color=yellow>{targetText}</color>\n<color=#88ff88>{bonusText}</color>";
        statsText.text = $"Cost: ${Utilities.FormatNumber(data.baseCost)}";

        // 3. Відображення іконки цілі (якщо вона перетягнута і налаштована)
        if (targetIconElement != null)
        {
            if (data.targetWorker != null && data.targetWorker.icon != null)
            {
                targetIconElement.sprite = data.targetWorker.icon;
                targetIconElement.gameObject.SetActive(true);
            }
            else
            {
                targetIconElement.gameObject.SetActive(false);
            }
        }
    }
}