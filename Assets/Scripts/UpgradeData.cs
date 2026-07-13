using UnityEngine;
using UnityEngine.Serialization;

public enum UpgradeType
{
    SalesSpeedBoost, // Для маркетингу
    PriceBoost,      // Для ціни за рядок коду
    ProductionBoost, // Для ефективності розробників
    ClickCodeBoost,  // Для кнопки "Write Code" (множник сили кліку)
    ClickSellBoost   // Для кнопки "Sell Code" (множник сили продажу за клік)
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
    public float costMultiplier = 1.5f; 

    [Header("Bonus Settings")]
    public UpgradeType type;
    public double bonusValue; 

    [Header("Targeting (Для кого цей апгрейд)")]
    [System.Obsolete("Use targetWorker != null instead")]
    public bool isTargeted; // Чи діє тільки на одного типу працівників?
    
    [FormerlySerializedAs("targetGenerator")]
    public GeneratorData targetWorker; // Якщо порожньо, діє на весь стартап

    [Header("Unlock Conditions (Коли з'явиться в магазині)")]
    [Tooltip("Залиш порожнім, якщо апгрейд доступний одразу")]
    public GeneratorData requiredGenerator; 
    public int requiredCount = 0;

}