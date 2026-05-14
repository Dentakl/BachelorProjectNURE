using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [Header("Data")]
    // Масив усіх працівників, яких можна найняти
    public GeneratorData[] availableWorkers; 

    [Header("UI References")]
    // Посилання на щойно створений префаб
    public GameObject workerItemPrefab; 
    // Панель, куди ми будемо "складати" ці префаби
    public Transform shopPanel; 

    void Start()
    {
        GenerateShopItems();
    }

    private void GenerateShopItems()
    {
        // Проходимося по кожному файлу даних у нашому масиві
        foreach (GeneratorData workerData in availableWorkers)
        {
            // Створюємо копію префабу і робимо shopPanel його батьківським об'єктом
            GameObject newWorkerCard = Instantiate(workerItemPrefab, shopPanel);

            // Отримуємо компонент WorkerItem і передаємо йому дані
            WorkerItem itemScript = newWorkerCard.GetComponent<WorkerItem>();
            itemScript.Setup(workerData);
        }
    }
}
