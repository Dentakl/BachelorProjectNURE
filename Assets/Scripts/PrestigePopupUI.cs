using UnityEngine;
using TMPro;

public class PrestigePopupUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI currentSharesText;
    [SerializeField] private TextMeshProUGUI newSharesText;
    [SerializeField] private TextMeshProUGUI bonusText;
    [SerializeField] private TextMeshProUGUI warningText;

    /// <summary>
    /// Налаштування та відображення вікна підтвердження престижу
    /// </summary>
    public void Setup()
    {
        if (PrestigeManager.Instance == null) return;

        int pendingShares = PrestigeManager.Instance.CalculatePendingShares();
        double currentTotal = PrestigeManager.Instance.totalShares;
        double newTotal = currentTotal + pendingShares;
        double currentMultiplier = PrestigeManager.Instance.GetPrestigeMultiplier();
        double newMultiplier = 1.0 + newTotal * 0.01;

        currentSharesText.text = $"Current Shares: <b>{currentTotal:F0}</b>\nBonus: <b>x{currentMultiplier:F2}</b>";
        newSharesText.text = $"New Shares: <b>+{pendingShares}</b>\nTotal: <b>{newTotal:F0}</b>";
        bonusText.text = $"New Bonus: <b>x{newMultiplier:F2}</b> production & sales";
        warningText.text = "WARNING: All money, code, workers, and upgrades will be reset!";

        // Робимо панель активною
        gameObject.SetActive(true);
    }

    /// <summary>
    /// Підтвердження престижу (призначається на кнопку "Confirm Pivot")
    /// </summary>
    public void ConfirmPrestige()
    {
        if (PrestigeManager.Instance != null)
        {
            PrestigeManager.Instance.DoPrestige();
        }
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Скасування (призначається на кнопку "Cancel")
    /// </summary>
    public void CancelPrestige()
    {
        gameObject.SetActive(false);
    }
}
