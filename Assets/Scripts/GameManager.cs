using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Resources (Банк та Склад)")]
    public double codeLines = 0; // Наш код на "складі"
    public double money = 0;     // Наш баланс

    [Header("Economy Stats")]
    public double totalCodePerSecond = 0;   // Скільки коду пишуть розробники
    public double totalSalesPerSecond = 0;  // Скільки коду продають маркетологи
    public double codePrice = 1.0;          // Скільки коштує 1 рядок коду (наприклад $1)
    private double baseCodePrice;           // Базова ціна для розрахунку бонусів
    
    [Header("Click Stats")]
    public double codePerClick = 1;         // Скільки коду дає 1 клік
    public double sellPerClick = 1;         // Скільки коду продає 1 клік (для кнопки Sell)

    // Глобальні множники для майбутніх апгрейдів
    [HideInInspector] public double globalCodeMultiplier = 1.0;
    [HideInInspector] public double globalSalesMultiplier = 1.0;

    // Множники кліків (керуються апгрейдами ClickCodeBoost / ClickSellBoost)
    [HideInInspector] public double globalClickCodeMultiplier = 1.0;
    [HideInInspector] public double globalClickSellMultiplier = 1.0;

    [Header("Meta Progression (Prestige)")]
    public double founderShares = 0;      // Акції для престижу (legacy, тепер у PrestigeManager)
    public double lifetimeEarnings = 0;   // Зароблено грошей за весь час

    [Header("Offline Production Settings")]
    public double maxOfflineTimeSeconds = 7200; // Ліміт офлайн-часу в секундах (за замовчуванням 2 години)
    [Range(0f, 1f)] public double offlineEfficiency = 0.5; // Коефіцієнт ефективності офлайну (EfficiencyCoefficient у звіті)
    public OfflinePopupUI offlinePopup;         // Посилання на вікно офлайн-прибутку
    private string lastSaveTimeString = "";      // Тимчасова змінна для збереженого часу

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            baseCodePrice = codePrice;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // 1. Спочатку заповнюємо картки працівників у магазині
        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.PopulateShop();
        }

        // 2. Завантажуємо стан гри
        LoadGameState();

        // 3. Тільки ПІСЛЯ завантаження активуємо перевірку доступних апгрейдів
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.CheckUnlocks();
        }

        // 4. Перераховуємо виробництво
        RecalculateProduction();

        // 5. Розраховуємо офлайн-прибуток
        CheckOfflineProduction();
    }

    private void Update()
    {
        // 1. Пасивна генерація коду (Розробники)
        codeLines += totalCodePerSecond * Time.deltaTime;

        // 2. Пасивний продаж коду (Маркетологи)
        if (totalSalesPerSecond > 0 && codeLines > 0)
        {
            // Рахуємо, скільки МАКСИМУМ ми можемо продати в цей кадр
            double maxCodeToSell = totalSalesPerSecond * Time.deltaTime;
            
            // Пляшкове горлечко: ми не можемо продати більше коду, ніж у нас є!
            double actualCodeToSell = System.Math.Min(maxCodeToSell, codeLines);

            // Віднімаємо проданий код і додаємо гроші
            codeLines -= actualCodeToSell;
            double gain = actualCodeToSell * codePrice;
            money += gain;
            lifetimeEarnings += gain; // Трекінг пасивних продажів у lifetimeEarnings
        }
    }

    // --- МЕТОДИ ДЛЯ КНОПОК ---

    // Для кнопки "Write Code"
    public void ClickWriteCode()
    {
        double prestigeMultiplier = 1.0;
        if (PrestigeManager.Instance != null)
        {
            prestigeMultiplier = PrestigeManager.Instance.GetPrestigeMultiplier();
        }

        codeLines += codePerClick * globalClickCodeMultiplier * globalCodeMultiplier * prestigeMultiplier;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(SFXType.KeyboardClick);
        }
    }

    // Для кнопки "Sell Code"
    public void ClickSellCode()
    {
        double prestigeMultiplier = 1.0;
        if (PrestigeManager.Instance != null)
        {
            prestigeMultiplier = PrestigeManager.Instance.GetPrestigeMultiplier();
        }

        // Продаємо код за клік, але не більше, ніж є в наявності
        double amountToSell = System.Math.Min(sellPerClick * globalClickSellMultiplier * globalSalesMultiplier * prestigeMultiplier, codeLines);
        codeLines -= amountToSell;
        double gain = amountToSell * codePrice;
        money += gain;
        lifetimeEarnings += gain; // Додаємо до накопичувального життєвого балансу

        if (AudioManager.Instance != null)
        {
            if (gain > 0)
            {
                AudioManager.Instance.PlaySFX(SFXType.CoinJingle);
            }
            else
            {
                // Якщо коду немає для продажу, програємо просто клацання клавіатури
                AudioManager.Instance.PlaySFX(SFXType.KeyboardClick);
            }
        }
    }

    // --- АВТОМАТИЧНЕ ЗБЕРЕЖЕННЯ / ЗАВАНТАЖЕННЯ ---

    public void SaveGameState()
    {
        SaveData data = new SaveData();
        data.money = money;
        data.codeLines = codeLines;
        data.founderShares = founderShares;
        data.lifetimeEarnings = lifetimeEarnings;
        data.lastSaveTime = System.DateTime.UtcNow.ToString("O"); // Зберігаємо ISO 8601 UTC рядок

        // Зберігаємо рівні працівників
        if (ShopManager.Instance != null)
        {
            foreach (var gen in ShopManager.Instance.activeGenerators)
            {
                data.workers.Add(new WorkerSaveEntry(gen.Data.name, gen.CurrentLevel));
            }
        }

        // Зберігаємо куплені апгрейди
        if (UpgradeManager.Instance != null)
        {
            foreach (var upgrade in UpgradeManager.Instance.purchasedUpgrades)
            {
                data.purchasedUpgrades.Add(upgrade.name);
            }
        }

        // Зберігаємо дані престижу
        if (PrestigeManager.Instance != null)
        {
            PrestigeManager.Instance.SavePrestigeData(data);
        }

        SaveSystem.Save(data);
    }

    public void LoadGameState()
    {
        SaveData data = SaveSystem.Load();
        money = data.money;
        codeLines = data.codeLines;
        founderShares = data.founderShares;
        lifetimeEarnings = data.lifetimeEarnings;
        lastSaveTimeString = data.lastSaveTime; // Отримуємо мітку часу

        // Завантажуємо рівні працівників
        if (ShopManager.Instance != null && data.workers != null)
        {
            foreach (var entry in data.workers)
            {
                var worker = ShopManager.Instance.activeGenerators.Find(w => w.Data.name == entry.workerName);
                if (worker != null)
                {
                    worker.LoadLevel(entry.level);
                }
            }
        }

        // Завантажуємо куплені апгрейди
        if (UpgradeManager.Instance != null && data.purchasedUpgrades != null)
        {
            UpgradeManager.Instance.purchasedUpgrades.Clear();
            foreach (var upgradeName in data.purchasedUpgrades)
            {
                var upgrade = System.Array.Find(UpgradeManager.Instance.upgradesData, u => u.name == upgradeName);
                if (upgrade != null)
                {
                    UpgradeManager.Instance.purchasedUpgrades.Add(upgrade);
                }
            }
        }

        // Завантажуємо дані престижу
        if (PrestigeManager.Instance != null)
        {
            PrestigeManager.Instance.LoadPrestigeData(data);
        }
    }

    /// <summary>
    /// Розрахунок пасивного доходу за час відсутності
    /// </summary>
    public void CheckOfflineProduction()
    {
        if (string.IsNullOrEmpty(lastSaveTimeString)) return;

        try
        {
            System.DateTime lastSave = System.DateTime.Parse(lastSaveTimeString, null, System.Globalization.DateTimeStyles.RoundtripKind);
            double elapsedSeconds = (System.DateTime.UtcNow - lastSave).TotalSeconds;

            // Враховуємо бонус офлайн-годин від престиж-апгрейдів
            double currentMaxOffline = maxOfflineTimeSeconds;
            if (PrestigeManager.Instance != null)
            {
                currentMaxOffline += PrestigeManager.Instance.GetUpgradeBonusTotal(PrestigeUpgradeType.OfflineHours);
            }

            // Нараховуємо офлайн-прогрес, тільки якщо гравець був відсутній більше 20 секунд
            if (elapsedSeconds > 20d && (totalCodePerSecond > 0 || totalSalesPerSecond > 0))
            {
                double activeOfflineTime = System.Math.Min(elapsedSeconds, currentMaxOffline);

                // 1. Рахуємо згенерований код з урахуванням ефективності офлайну
                double codeGenerated = totalCodePerSecond * activeOfflineTime * offlineEfficiency;
                
                // 2. Рахуємо проданий код з урахуванням ефективності офлайну
                double maxSales = totalSalesPerSecond * activeOfflineTime * offlineEfficiency;

                // Враховуємо "пляшкове горлечко": продати більше, ніж було + згенеровано, не можна
                double startingCode = codeLines;
                double codeSold = System.Math.Min(maxSales, startingCode + codeGenerated);

                double moneyEarned = codeSold * codePrice;
                double netCodeGain = codeGenerated - codeSold;

                // Нараховуємо ресурси
                codeLines += netCodeGain;
                money += moneyEarned;
                lifetimeEarnings += moneyEarned;

                // Показуємо віконце прибутку, якщо призначено UI
                if (offlinePopup != null && (codeGenerated > 0 || moneyEarned > 0))
                {
                    offlinePopup.Setup(elapsedSeconds, currentMaxOffline, codeGenerated, moneyEarned);
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[GameManager] Error calculating offline production: {e.Message}");
        }
    }

    private void OnApplicationQuit()
    {
        SaveGameState();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveGameState();
        }
    }

    // --- ПЕРЕРАХУНОК ДОХОДУ (Викликається при покупці будь-чого) ---
    public void RecalculateProduction()
    {
        double newCodePerSec = 0;
        double newSalesPerSec = 0;

        // 1. Скидаємо глобальні множники
        globalCodeMultiplier = 1.0;
        globalSalesMultiplier = 1.0;
        globalClickCodeMultiplier = 1.0;
        globalClickSellMultiplier = 1.0;
        double priceMultiplier = 0.0;

        // 2. Рахуємо глобальні покращення
        if (UpgradeManager.Instance != null)
        {
            foreach (var upgrade in UpgradeManager.Instance.purchasedUpgrades)
            {
                if (upgrade.targetWorker == null)
                {
                    if (upgrade.type == UpgradeType.ProductionBoost)
                    {
                        globalCodeMultiplier += upgrade.bonusValue / 100.0;
                    }
                    else if (upgrade.type == UpgradeType.SalesSpeedBoost)
                    {
                        globalSalesMultiplier += upgrade.bonusValue / 100.0;
                    }
                }

                if (upgrade.type == UpgradeType.PriceBoost)
                {
                    priceMultiplier += upgrade.bonusValue / 100.0;
                }

                // Множники кліків (завжди глобальні, targetWorker ігнорується)
                if (upgrade.type == UpgradeType.ClickCodeBoost)
                {
                    globalClickCodeMultiplier += upgrade.bonusValue / 100.0;
                }
                else if (upgrade.type == UpgradeType.ClickSellBoost)
                {
                    globalClickSellMultiplier += upgrade.bonusValue / 100.0;
                }
            }
        }

        // 2.5. Застосовуємо престиж-апгрейди (постійні бонуси)
        if (PrestigeManager.Instance != null)
        {
            // Dev Accelerator: +X% до виробництва розробників
            globalCodeMultiplier += PrestigeManager.Instance.GetUpgradeBonusTotal(PrestigeUpgradeType.DevProductionBoost) / 100.0;

            // Sales Pipeline: +X% до маркетологів
            globalSalesMultiplier += PrestigeManager.Instance.GetUpgradeBonusTotal(PrestigeUpgradeType.SalesBoost) / 100.0;

            // Mechanical Keyboard: +X% до сили кліку (код)
            globalClickCodeMultiplier += PrestigeManager.Instance.GetUpgradeBonusTotal(PrestigeUpgradeType.ClickCodeBoost) / 100.0;

            // Sales Mastery: +X% до сили продажу (клік)
            globalClickSellMultiplier += PrestigeManager.Instance.GetUpgradeBonusTotal(PrestigeUpgradeType.ClickSellBoost) / 100.0;

            // Premium Pricing: +X% до ціни коду
            priceMultiplier += PrestigeManager.Instance.GetUpgradeBonusTotal(PrestigeUpgradeType.CodePriceBoost) / 100.0;

            // Offline Hours: оновлюємо maxOfflineTimeSeconds
            // (обробляється в CheckOfflineProduction() динамічно)
        }

        // Оновлюємо глобальну ціну коду
        codePrice = baseCodePrice * (1.0 + priceMultiplier);

        // 3. Рахуємо дохід від кожного типу працівників з урахуванням персональних апгрейдів
        foreach (var generator in ShopManager.Instance.activeGenerators)
        {
            double workerMultiplier = 1.0;

            // Перевірка таргетованих апгрейдів для цього конкретного типу працівника
            if (UpgradeManager.Instance != null)
            {
                foreach (var upgrade in UpgradeManager.Instance.purchasedUpgrades)
                {
                    if (upgrade.targetWorker == generator.Data)
                    {
                        if (generator.Data.type == GeneratorType.Developer && upgrade.type == UpgradeType.ProductionBoost)
                        {
                            workerMultiplier += upgrade.bonusValue / 100.0;
                        }
                        else if (generator.Data.type == GeneratorType.Marketer && upgrade.type == UpgradeType.SalesSpeedBoost)
                        {
                            workerMultiplier += upgrade.bonusValue / 100.0;
                        }
                    }
                }
            }

            // Оновлюємо персональний множник працівника
            generator.personalMultiplier = workerMultiplier;

            // Використовуємо чистий OOP-метод для розрахунку загального виробітку цього стеку працівників
            double genProduction = generator.GetCurrentProduction();

            // РОЗПОДІЛ: Хто є хто?
            if (generator.Data.type == GeneratorType.Developer)
            {
                newCodePerSec += genProduction; // Додаємо до генерації
            }
            else if (generator.Data.type == GeneratorType.Marketer)
            {
                newSalesPerSec += genProduction; // Додаємо до продажів
            }
        }

        // 4. Фінальний множник: стандартні апгрейди × престиж-множник
        double prestigeMultiplier = 1.0;
        if (PrestigeManager.Instance != null)
        {
            prestigeMultiplier = PrestigeManager.Instance.GetPrestigeMultiplier();
        }

        totalCodePerSecond = newCodePerSec * globalCodeMultiplier * prestigeMultiplier;
        totalSalesPerSecond = newSalesPerSec * globalSalesMultiplier * prestigeMultiplier;
    }
}