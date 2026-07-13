using UnityEngine;
using TMPro;

public class OfflinePopupUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI codeText;
    [SerializeField] private TextMeshProUGUI moneyText;

    /// <summary>
    /// Налаштування та відображення вікна офлайн-прибутку
    /// </summary>
    public void Setup(double elapsedSeconds, double maxOfflineSeconds, double codeEarned, double moneyEarned)
    {
        // Форматуємо час відсутності
        System.TimeSpan t = System.TimeSpan.FromSeconds(elapsedSeconds);
        string timeFormatted = "";
        
        if (t.Days > 0) timeFormatted += $"{t.Days}d ";
        if (t.Hours > 0 || t.Days > 0) timeFormatted += $"{t.Hours}h ";
        timeFormatted += $"{t.Minutes}m";

        System.TimeSpan maxT = System.TimeSpan.FromSeconds(maxOfflineSeconds);
        string maxTimeFormatted = $"{maxT.Hours}h";

        timeText.text = $"You were away for <b>{timeFormatted}</b>\n<size=80%>(Max offline limit: {maxTimeFormatted})</size>";
        codeText.text = $"+{Utilities.FormatNumber(codeEarned)} c";
        moneyText.text = $"+${Utilities.FormatNumber(moneyEarned)}";

        // Робимо панель активною
        gameObject.SetActive(true);
    }

    /// <summary>
    /// Закриття вікна (призначається на кнопку)
    /// </summary>
    public void ClosePopup()
    {
        gameObject.SetActive(false);
    }
}
