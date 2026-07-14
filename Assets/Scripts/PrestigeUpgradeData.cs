using UnityEngine;

public enum PrestigeUpgradeType
{
    OfflineHours,        // +N секунд до maxOfflineTime
    DevProductionBoost,  // +X% до виробництва розробників
    SalesBoost,          // +X% до маркетологів
    ClickCodeBoost,      // +X% до сили кліку (код)
    StartingMoney,       // Стартові гроші після престижу
    CodePriceBoost,      // +X% до ціни коду
    ClickSellBoost       // +X% до сили продажу (клік)
}

[CreateAssetMenu(fileName = "NewPrestigeUpgrade", menuName = "Startup/Prestige Upgrade Data")]
public class PrestigeUpgradeData : ScriptableObject
{
    [Header("Basic Info")]
    public string upgradeName;
    [TextArea]
    public string description;

    [Header("Type & Scaling")]
    public PrestigeUpgradeType type;
    public int maxLevel = 5;

    [Header("Cost (in Shares)")]
    [Tooltip("Ціна першого рівня в акціях")]
    public double baseCost = 50;
    [Tooltip("Множник ціни за кожен наступний рівень (×2 за замовчуванням)")]
    public double costMultiplier = 2.0;

    [Header("Bonus")]
    [Tooltip("Бонус за кожен рівень (в % для множників, в $ для StartingMoney, в секундах для OfflineHours)")]
    public double bonusPerLevel;

    /// <summary>
    /// Розрахунок ціни для конкретного рівня
    /// Cost = baseCost × costMultiplier^currentLevel
    /// </summary>
    public double GetCostForLevel(int currentLevel)
    {
        return baseCost * System.Math.Pow(costMultiplier, currentLevel);
    }
}
