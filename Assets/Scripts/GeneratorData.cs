using UnityEngine;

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
}
