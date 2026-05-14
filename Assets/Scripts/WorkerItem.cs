using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class WorkerItem : MonoBehaviour
{
    private GeneratorData data;
    private int currentLevel = 0;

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

    public void BuyWorker()
    {
        double cost = data.GetCostForLevel(currentLevel);

        if (GameManager.instance.money >= cost)
        {
            // Знімаємо гроші
            GameManager.instance.money -= cost;
            
            // Збільшуємо кількість працівників
            currentLevel++;

            // Оновлюємо загальний дохід у GameManager
            UpdateGameManagerProduction();

            // Оновлюємо текст на картці
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        nameText.text = data.workerName;
        
        double nextCost = data.GetCostForLevel(currentLevel);
        double prod = data.baseProductionPerSecond;
        
        // Виводимо: Ціна: $50 | Дохід: +1/с (Всього: 5)
        statsText.text = $"Cost: ${Utilities.FormatNumber(nextCost)} | +{prod}/s (Own: {currentLevel})";
    }

    private void UpdateGameManagerProduction()
    {
        // Нам потрібно перерахувати весь дохід. 
        // Але простіше: просто додаємо базовий дохід одного працівника до загального пулу
        GameManager.instance.totalCodeProduction += data.baseProductionPerSecond;
    }
}