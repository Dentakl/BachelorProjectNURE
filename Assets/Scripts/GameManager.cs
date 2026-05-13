using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Startup Resources")]
    // Рядки коду, які написав гравець або працівники
    public double codeLines = 0; 
    // Накопичений капітал стартапу
    public double money = 0;     

    [Header("Economy Settings")]
    // Ціна, за яку продається 1 рядок коду (на початку $1.0)
    public double codeToMoneyRate = 1.0; 
    // Скільки рядків коду автоматично перетворюється на гроші щосекунди
    public double salesSpeed = 1.0;      

    void Update()
    {
        SellCodeAutomatically();
    }

    private void SellCodeAutomatically()
    {
        // Якщо у нас є написаний код, "відділ продажів" починає роботу (на початку продає за логікою сам персонаж гравця,
        // але далі буде можливість купляти працівників відділу маркетингу, які будуть збільшувати codeToMoneyRate 
        // та salesSpeed)
        if (codeLines > 0)
        {
            // Розраховуємо об'єм продажу залежно від часу, що минув з минулого кадру
            double codeToSell = salesSpeed * Time.deltaTime; 
            
            // Запобіжник: не продаємо більше, ніж маємо
            if (codeToSell > codeLines) 
            {
                codeToSell = codeLines;
            }

            codeLines -= codeToSell;
            money += codeToSell * codeToMoneyRate;
        }
    }
}