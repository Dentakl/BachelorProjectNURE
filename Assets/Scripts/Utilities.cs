using System;
using UnityEngine;

public class Utilities
{
    private static readonly string[] suffixes = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };
    
    public static string FormatNumber(double value)
    {
        // Якщо число менше 100, показуємо один знак після коми (напр. 0.5, 10.5)
        if (value < 100d)
        {
            return value.ToString("F1");
        }

        // Від 100 до 999 — ціле число без десяткових
        if (value < 1000d)
        {
            return Mathf.FloorToInt((float)value).ToString();
        }

        // Обчислюємо ступінь (кожні 3 нулі)
        int exponent = (int)(Math.Log10(value) / 3);
    
        // Отримуємо базове число для виводу (наприклад, 1.5 для 1500)
        double formatValue = value / Math.Pow(10, exponent * 3);

        // Якщо у нас є суфікс для цього ступеня (до Decillion)
        if (exponent < suffixes.Length)
        {
            return formatValue.ToString("F2") + suffixes[exponent]; // Виведе, наприклад, 1.50M
        }
        else
        {
            // Якщо число більше за всі наші суфікси, використовуємо наукову нотацію (напр., 1.50e38)
            return value.ToString("0.##e+0"); 
        }
    }
    
}
