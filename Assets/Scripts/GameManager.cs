using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{

    // Синглтон для легкого доступу з інших скриптів
    public static GameManager instance;

    [Header("Startup Resources")]
    // Рядки коду, які написав гравець або працівники
    public double codeLines = 0; 
    // Накопичений капітал стартапу
    public double money = 0;     

    [Header("Economy Settings")]
    // Ціна, за яку продається 1 рядок коду (на початку $1.0)
    public double codeToMoneyRate = 1.0; 
    // Скільки рядків коду автоматично перетворюється на гроші щосекунди
    public double baseSalesSpeed = 1.0;   
    public double salesSpeedBonus = 0;


    // Сума БАЗОВОГО доходу від усіх куплених юнітів
    public double baseCodeProduction = 0; 
    // Множник ефективності (курси, залізо тощо). 1.0 = 100%
    public double productionMultiplier = 1.0;

    // Динамічний показник: база * множник
    public double CurrentCodeProduction => baseCodeProduction * productionMultiplier;
    public double CurrentSalesSpeed => baseSalesSpeed + salesSpeedBonus;

    [Header("UI Elements")]
    public TextMeshProUGUI codeText;
    public TextMeshProUGUI moneyText;

    private void Awake()
    {
        instance = this;
    }

    void Update()
    {
        // Автоматичне написання коду розробниками
        codeLines += CurrentCodeProduction * Time.deltaTime;
        
        SellCodeAutomatically();
        UpdateUI();
    }

    private void SellCodeAutomatically()
    {
        // Якщо у нас є написаний код, "відділ продажів" починає роботу (на початку продає за логікою сам персонаж гравця,
        // але далі буде можливість купляти працівників відділу маркетингу, які будуть збільшувати codeToMoneyRate 
        // та salesSpeed)
        if (codeLines > 0)
        {
            // Розраховуємо об'єм продажу залежно від часу, що минув з минулого кадру
            double codeToSell = CurrentSalesSpeed * Time.deltaTime; 
            
            // Запобіжник: не продаємо більше, ніж маємо
            if (codeToSell > codeLines) 
            {
                codeToSell = codeLines;
            }

            codeLines -= codeToSell;
            money += codeToSell * codeToMoneyRate;
        }
    }

    private void UpdateUI()
    {
        // Запобіжник, щоб Unity не видавав помилку, якщо тексти ще не підключені
        if (codeText != null && moneyText != null)
        {
            // Використовуємо наш підготовлений форматер
            codeText.text = $"Lines of code: {Utilities.FormatNumber(codeLines)}";
            moneyText.text = $"Money: ${Utilities.FormatNumber(money)}"; 
        }
    }

    public void WriteCode()
    {
        codeLines += 1;
        UpdateUI();
    }
}