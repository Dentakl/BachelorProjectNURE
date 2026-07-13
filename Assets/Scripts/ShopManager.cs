using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    [Header("UI References")]
    public Transform shopContent; // Панель для карток розробників
    public Transform marketersContent;  // Панель для карток маркетологів
    [Tooltip("Сюди перетягни ТІЛЬКИ префаб WorkItem_UI")]
    public GameObject generatorPrefab; 

    [Header("Data (Генератори)")]
    public GeneratorData[] developersData; // Джуни, Мідли (Генерують код)
    public GeneratorData[] marketersData;  // Стажери, Секретарі (Генерують продажі)

    [HideInInspector]
    public List<WorkerItem> activeGenerators = new List<WorkerItem>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        PopulateShop();
    }

    private void PopulateShop()
    {
        // Очищуємо будь-які залишкові об'єкти (плейсхолдери або дублікати) перед спавном
        ClearContentChildren(shopContent);
        ClearContentChildren(marketersContent);

        // Резервний варіант: якщо панель для маркетингу не призначена, спавнимо все в панель розробників
        if (marketersContent == null)
        {
            marketersContent = shopContent;
            Debug.LogWarning("Marketers Content panel is not assigned in ShopManager. Marketers will be spawned in the Developers panel.");
        }

        // 1. Спавнимо картки розробників у shopContent
        foreach (var data in developersData)
        {
            if (data == null) continue; // Захист від порожніх слотів в Unity
            CreateGeneratorCard(data, shopContent);
        }

        // 2. Спавнимо картки маркетологів у marketersContent
        foreach (var data in marketersData)
        {
            if (data == null) continue; 
            CreateGeneratorCard(data, marketersContent);
        }
    }

    private void ClearContentChildren(Transform parent)
    {
        if (parent == null) return;
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
    }

    private void CreateGeneratorCard(GeneratorData data, Transform parentContent)
    {
        if (parentContent == null)
        {
            Debug.LogError($"Батьківська панель для {data.workerName} дорівнює null!");
            return;
        }

        GameObject newObj = Instantiate(generatorPrefab, parentContent);
        WorkerItem item = newObj.GetComponent<WorkerItem>();
        
        if (item != null)
        {
            item.Setup(data);
            activeGenerators.Add(item);
        }
        else
        {
            Debug.LogError($"На префабі {generatorPrefab.name} немає скрипта WorkerItem!");
        }
    }
}