using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class WorkerItem : MonoBehaviour
{
    public GeneratorData data;
    private int currentLevel = 0;

    public GeneratorData Data => data;
    public int CurrentLevel => currentLevel;

    // Персональний множник (на старті 1.0 = 100%)
    public double personalMultiplier = 1.0;

    [Header("UI References")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI statsText;
    public Button buyButton;

    // Метод, який викликає ShopManager при створенні картки
    public void Setup(GeneratorData workerData)
    {
        data = workerData;
        UpdateUI();
    }

    public void LoadLevel(int level)
    {
        currentLevel = level;
        UpdateUI();
    }

    public double GetCurrentProduction()
    {
        return data.baseProductionPerSecond * currentLevel * personalMultiplier;
    }

    public void BuyWorker()
    {
        double cost = data.GetCostForLevel(currentLevel);

        if (GameManager.Instance.money >= cost)
        {
            // Знімаємо гроші
            GameManager.Instance.money -= cost;
            
            // Збільшуємо кількість працівників
            currentLevel++;

            GameManager.Instance.RecalculateProduction();

            // Оновлюємо текст на картці
            UpdateUI();

            GameManager.Instance.RecalculateProduction();

            if (UpgradeManager.Instance != null) UpgradeManager.Instance.CheckUnlocks();

            // Відтворюємо звук покупки
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(SFXType.PurchaseUp);
            }
        }
    }

    public void UpdateUI()
    {
        nameText.text = data.workerName;
        
        // double nextCost = data.GetCostForLevel(currentLevel);
        // double prod = data.baseProductionPerSecond;
        
        // // Виводимо: Ціна: $50 | Дохід: +1/с (Всього: 5)
        // statsText.text = $"Cost: ${Utilities.FormatNumber(nextCost)} | +{prod}/s (Own: {currentLevel})";

        // Визначаємо правильний суфікс залежно від того, розробник це чи маркетолог
        string suffix = Data.type == GeneratorType.Developer ? "c/s" : "sales/s";
        
        // Подвійна перевірка, чи не забув ти додати FormatNumber і тут
        double currentCost = Data.GetCostForLevel(CurrentLevel);
        double currentProd = Data.baseProductionPerSecond; // Тут може бути множник, якщо ти вже додав

        statsText.text = $"Prod: {Utilities.FormatNumber(currentProd)} {suffix}\nCost: ${Utilities.FormatNumber(currentCost)} | Lvl: {CurrentLevel}";
    }

    private void UpdateGameManagerProduction()
    {
        GameManager.Instance.RecalculateProduction();
    }
}