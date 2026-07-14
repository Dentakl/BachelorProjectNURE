using System.Collections.Generic;
using UnityEngine;

public class PrestigeManager : MonoBehaviour
{
    public static PrestigeManager Instance { get; private set; }

    [Header("Prestige Stats")]
    public double totalShares = 0;      // Загальна кількість зароблених акцій (пасивний бонус, ніколи не зменшується)
    public double spendableShares = 0;  // Баланс для покупки престиж-апгрейдів
    public int totalPrestiges = 0;      // Лічильник ребрендингів

    [Header("Prestige Settings")]
    [Tooltip("Дільник у формулі акцій: prestigeLevel = 100 × √(lifetimeEarnings / divisor)")]
    public double sharesDivisor = 10000;

    [Header("Prestige Upgrades")]
    public PrestigeUpgradeData[] upgradesData; // Всі 7 престиж-апгрейдів (призначаються в Inspector)

    // Поточні рівні кожного престиж-апгрейду (індекс = індекс у upgradesData)
    private Dictionary<string, int> upgradeLevels = new Dictionary<string, int>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // --- ФОРМУЛА АКЦІЙ ---

    /// <summary>
    /// Розрахунок загального рівня престижу на основі lifetimeEarnings.
    /// prestigeLevel = floor(100 × √(lifetimeEarnings / sharesDivisor))
    /// </summary>
    public int CalculatePrestigeLevel()
    {
        double lifetime = GameManager.Instance.lifetimeEarnings;
        if (lifetime < sharesDivisor) return 0;
        return (int)(100.0 * System.Math.Sqrt(lifetime / sharesDivisor));
    }

    /// <summary>
    /// Скільки НОВИХ акцій гравець отримає при наступному престижі
    /// </summary>
    public int CalculatePendingShares()
    {
        int newPrestigeLevel = CalculatePrestigeLevel();
        int pendingShares = newPrestigeLevel - (int)totalShares;
        return System.Math.Max(0, pendingShares);
    }

    /// <summary>
    /// Глобальний множник від акцій: 1.0 + totalShares × 0.01
    /// </summary>
    public double GetPrestigeMultiplier()
    {
        return 1.0 + totalShares * 0.01;
    }

    /// <summary>
    /// Чи може гравець зробити престиж (чи отримає хоча б 1 нову акцію)
    /// </summary>
    public bool CanPrestige()
    {
        return CalculatePendingShares() > 0;
    }

    // --- ГОЛОВНА ФУНКЦІЯ ПРЕСТИЖУ ---

    /// <summary>
    /// Виконати престиж (Pivot / Ребрендинг)
    /// </summary>
    public void DoPrestige()
    {
        if (!CanPrestige()) return;

        // 1. Підрахувати нові акції
        int newShares = CalculatePendingShares();
        totalShares += newShares;
        spendableShares += newShares;
        totalPrestiges++;

        Debug.Log($"[Prestige] Pivot #{totalPrestiges}! +{newShares} shares (Total: {totalShares}, Spendable: {spendableShares})");

        // 2. Скинути прогрес гри
        ResetGameProgress();

        // 3. Зберегти стан гри (щоб акції збереглися)
        GameManager.Instance.SaveGameState();
    }

    /// <summary>
    /// Скидання прогресу гри (гроші, код, працівники, апгрейди)
    /// </summary>
    private void ResetGameProgress()
    {
        // Скидаємо ресурси
        GameManager.Instance.money = 0;
        GameManager.Instance.codeLines = 0;

        // Застосовуємо стартові гроші від престиж-апгрейду (Seed Funding)
        double startingMoney = GetUpgradeBonusTotal(PrestigeUpgradeType.StartingMoney);
        if (startingMoney > 0)
        {
            GameManager.Instance.money = startingMoney;
            Debug.Log($"[Prestige] Seed Funding applied: +${startingMoney}");
        }

        // Скидаємо рівні працівників
        if (ShopManager.Instance != null)
        {
            foreach (var worker in ShopManager.Instance.activeGenerators)
            {
                worker.LoadLevel(0);
            }
        }

        // Скидаємо куплені апгрейди
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.ResetUpgrades();
        }

        // Перераховуємо виробництво (з урахуванням нового множника престижу)
        GameManager.Instance.RecalculateProduction();
    }

    // --- ПРЕСТИЖ-АПГРЕЙДИ ---

    /// <summary>
    /// Отримати поточний рівень престиж-апгрейду
    /// </summary>
    public int GetUpgradeLevel(PrestigeUpgradeData upgrade)
    {
        if (upgrade == null) return 0;
        return upgradeLevels.TryGetValue(upgrade.name, out int level) ? level : 0;
    }

    /// <summary>
    /// Чи можна купити наступний рівень апгрейду
    /// </summary>
    public bool CanBuyUpgrade(PrestigeUpgradeData upgrade)
    {
        if (upgrade == null) return false;
        int currentLevel = GetUpgradeLevel(upgrade);
        if (currentLevel >= upgrade.maxLevel) return false;
        double cost = upgrade.GetCostForLevel(currentLevel);
        return spendableShares >= cost;
    }

    /// <summary>
    /// Купити наступний рівень престиж-апгрейду
    /// </summary>
    public bool BuyUpgrade(PrestigeUpgradeData upgrade)
    {
        if (!CanBuyUpgrade(upgrade)) return false;

        int currentLevel = GetUpgradeLevel(upgrade);
        double cost = upgrade.GetCostForLevel(currentLevel);

        spendableShares -= cost;
        upgradeLevels[upgrade.name] = currentLevel + 1;

        Debug.Log($"[Prestige] Bought {upgrade.upgradeName} Lv{currentLevel + 1} for {cost} shares (Remaining: {spendableShares})");

        // Перераховуємо виробництво з новими бонусами
        GameManager.Instance.RecalculateProduction();

        // Зберігаємо стан
        GameManager.Instance.SaveGameState();

        return true;
    }

    /// <summary>
    /// Отримати сумарний бонус від конкретного типу престиж-апгрейду
    /// </summary>
    public double GetUpgradeBonusTotal(PrestigeUpgradeType type)
    {
        double totalBonus = 0;
        foreach (var upgrade in upgradesData)
        {
            if (upgrade != null && upgrade.type == type)
            {
                int level = GetUpgradeLevel(upgrade);
                if (type == PrestigeUpgradeType.StartingMoney)
                {
                    // Для стартових грошей використовуємо кумулятивну формулу
                    // Lv1: 500, Lv2: 2000, Lv3: 10000, Lv4: 50000, Lv5: 250000
                    totalBonus += GetStartingMoneyForLevel(level);
                }
                else
                {
                    totalBonus += upgrade.bonusPerLevel * level;
                }
            }
        }
        return totalBonus;
    }

    /// <summary>
    /// Стартові гроші за рівень Seed Funding (наростаюча шкала)
    /// </summary>
    private double GetStartingMoneyForLevel(int level)
    {
        if (level <= 0) return 0;
        return 100.0 * System.Math.Pow(5.0, level);
    }

    // --- ЗБЕРЕЖЕННЯ / ЗАВАНТАЖЕННЯ ---

    /// <summary>
    /// Зберегти дані престижу у SaveData
    /// </summary>
    public void SavePrestigeData(SaveData data)
    {
        data.totalShares = totalShares;
        data.spendableShares = spendableShares;
        data.totalPrestiges = totalPrestiges;
        data.lifetimeEarnings = GameManager.Instance.lifetimeEarnings;

        data.prestigeUpgrades.Clear();
        foreach (var kvp in upgradeLevels)
        {
            data.prestigeUpgrades.Add(new PrestigeUpgradeSaveEntry(kvp.Key, kvp.Value));
        }
    }

    /// <summary>
    /// Завантажити дані престижу з SaveData
    /// </summary>
    public void LoadPrestigeData(SaveData data)
    {
        totalShares = data.totalShares;
        spendableShares = data.spendableShares;
        totalPrestiges = data.totalPrestiges;

        upgradeLevels.Clear();
        if (data.prestigeUpgrades != null)
        {
            foreach (var entry in data.prestigeUpgrades)
            {
                upgradeLevels[entry.upgradeName] = entry.level;
            }
        }
    }
}
