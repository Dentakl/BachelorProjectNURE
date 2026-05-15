using UnityEngine;

// Типи бонусів для майбутнього розширення
public enum UpgradeType
{
    SalesSpeedBoost, // Для маркетингу
    PriceBoost,      // Для ціни за рядок коду
    ProductionBoost  // Для ефективності розробників
}

[CreateAssetMenu(fileName = "NewUpgrade", menuName = "Startup/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    [Header("Basic Info")]
    public string upgradeName;
    [TextArea]
    public string description;

    [Header("Economy")]
    public double baseCost;
    public float costMultiplier = 1.5f; // Апгрейди зазвичай дорожчають швидше за юнітів

    [Header("Bonus Settings")]
    public UpgradeType type;
    public double bonusValue; // Значення бонусу (наприклад, +2 до швидкості або +0.5 до ціни)

    // Метод для отримання ціни наступного рівня (аналогічно розробникам)
    public double GetCostForLevel(int currentLevel)
    {
        return baseCost * System.Math.Pow(costMultiplier, currentLevel);
    }
}