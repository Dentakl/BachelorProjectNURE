using UnityEngine;
using System;

[CreateAssetMenu(fileName = "NewDeveloper", menuName = "Startup/Developer Data")]
public class GeneratorData : ScriptableObject
{
    [Header("Developer Info")]
    public string workerName;

    [Header("Economy")]
    public double baseCost; // Початкова ціна найму
    public double baseProductionPerSecond; // Скільки коду пише за секунду

    // Множник ціни (наприклад, 1.15 означає, що кожен наступний розробник цього типу дорожчий на 15%)
    public float costMultiplier = 1.15f;

    // Розрахунок ціни для покупки наступного працівника
    // currentLevel - це кількість працівників, які в нас ВЖЕ є
    public double GetCostForLevel(int currentLevel)
    {
        return baseCost * Math.Pow(costMultiplier, currentLevel);
    }

    // Розрахунок загального доходу від усіх працівників цього типу
    public double GetProductionForLevel(int currentLevel)
    {
        return baseProductionPerSecond * currentLevel;
    }
}
