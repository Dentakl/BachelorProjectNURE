using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    [Header("UI References")]
    public Transform upgradesContent; 
    public GameObject upgradePrefab; 

    [Header("Data (Upgrades)")]
    public UpgradeData[] upgradesData; // Всі існуючі апгрейди в грі

    [HideInInspector] public List<UpgradeData> purchasedUpgrades = new List<UpgradeData>();
    private List<UpgradeData> spawnedUpgrades = new List<UpgradeData>(); // Ті, що зараз висять у магазині

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }



    //  ГОЛОВНА ЛОГІКА: Перевірка умов
    public void CheckUnlocks()
    {
        foreach (var upgrade in upgradesData)
        {
            // Якщо апгрейд вже куплений або вже висить у магазині — пропускаємо
            if (upgrade == null || purchasedUpgrades.Contains(upgrade) || spawnedUpgrades.Contains(upgrade)) continue;

            bool isUnlocked = false;

            // Якщо умов немає — відкриваємо одразу
            if (upgrade.requiredGenerator == null || upgrade.requiredCount <= 0)
            {
                isUnlocked = true;
            }
            else
            {
                // Шукаємо потрібного працівника серед куплених
                WorkerItem worker = ShopManager.Instance.activeGenerators.Find(w => w.Data == upgrade.requiredGenerator);
                
                // Якщо він є і його кількість >= необхідній умові
                if (worker != null && worker.CurrentLevel >= upgrade.requiredCount)
                {
                    isUnlocked = true;
                }
            }

            if (isUnlocked)
            {
                SpawnUpgradeCard(upgrade);
            }
        }
    }

    private void SpawnUpgradeCard(UpgradeData data)
    {
        GameObject newObj = Instantiate(upgradePrefab, upgradesContent);
        UpgradeItem item = newObj.GetComponent<UpgradeItem>();
        item.Setup(data);
        spawnedUpgrades.Add(data); // Додаємо у список відображених
    }

    // Метод для реєстрації успішної покупки
    public void PurchaseUpgrade(UpgradeData upgrade, GameObject uiCard)
    {
        purchasedUpgrades.Add(upgrade);
        spawnedUpgrades.Remove(upgrade); // Прибираємо з вітрини
        Destroy(uiCard); // Знищуємо саму UI-картку

        // Перераховуємо економіку (GameManager сам підтягне бонус зі списку purchasedUpgrades)
        GameManager.Instance.RecalculateProduction();
    }

    /// <summary>
    /// Скидання всіх апгрейдів при престижі
    /// Очищує списки та знищує UI-картки
    /// </summary>
    public void ResetUpgrades()
    {
        purchasedUpgrades.Clear();

        // Знищуємо всі UI-картки в панелі апгрейдів
        if (upgradesContent != null)
        {
            for (int i = upgradesContent.childCount - 1; i >= 0; i--)
            {
                Destroy(upgradesContent.GetChild(i).gameObject);
            }
        }

        spawnedUpgrades.Clear();

        // Перевіряємо умови заново (деякі базові апгрейди можуть бути доступні одразу)
        CheckUnlocks();
    }
}