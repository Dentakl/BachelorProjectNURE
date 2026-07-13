using UnityEngine;

public enum GeneratorType
{
    Developer, // Генерує код
    Marketer   // Продає код
}

[CreateAssetMenu(fileName = "NewGenerator", menuName = "Startup/Generator Data")]
public class GeneratorData : ScriptableObject
{
    [Header("Basic Info")]
    public string workerName;
    [TextArea] public string description;
    public Sprite icon;

    [Header("Role")]
    public GeneratorType type; 

    [Header("Economy")]
    public double baseCost;
    public float costMultiplier = 1.15f;

    [Tooltip("Для Developer: Код в секунду. Для Marketer: Продажі в секунду.")]
    public double baseProductionPerSecond; 

    [Header("Polynomial Cost Scaling")]
    [Tooltip("β — коефіцієнт поліноміальної складової формули вартості")]
    public float polynomialCoeff = 0.04f;
    [Tooltip("γ — степінь поліноміальної складової формули вартості")]
    public float polynomialPower = 2.0f;

    /// <summary>
    /// Гібридна експоненціально-поліноміальна модель вартості:
    /// Cost(n) = B × α^n × (1 + β × n^γ)
    /// де B = baseCost, α = costMultiplier, β = polynomialCoeff, γ = polynomialPower
    /// </summary>
    public double GetCostForLevel(int currentLevel)
    {
        double exponentialPart = System.Math.Pow(costMultiplier, currentLevel);
        double polynomialPart = 1.0 + polynomialCoeff * System.Math.Pow(currentLevel, polynomialPower);
        return baseCost * exponentialPart * polynomialPart;
    }
}
