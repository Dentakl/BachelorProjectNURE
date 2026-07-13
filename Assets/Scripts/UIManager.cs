using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Serialization;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Currency UI")]
    [SerializeField] private TextMeshProUGUI codeLinesText;
    [SerializeField] private TextMeshProUGUI moneyText;

    [Header("Shop Main Window")]
    [SerializeField] private GameObject shopContainerPanel;

    [Header("Tabs Content Panels")]
    [SerializeField] private GameObject shopTabContent;  // Панель розробників (раніше shopTabContent)
    [SerializeField] private GameObject marketersTabContent;   // Панель маркетингу
    [SerializeField] private GameObject upgradesTabContent;    // Панель апгрейдів

    [Header("Tab Buttons (For Visual States)")]
    [SerializeField] private Button shopTabButton; // Кнопка розробників (раніше shopTabButton)
    [SerializeField] private Button marketersTabButton;
    [SerializeField] private Button upgradesTabButton;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Знадобиться для Save/Load системи при зміні сцен
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // При старті гри магазин завжди закритий
        CloseShop();
    }

    private void Update()
    {
        if (GameManager.Instance != null)
        {
            string codeAmt = Utilities.FormatNumber(GameManager.Instance.codeLines);
            string codeRate = Utilities.FormatNumber(GameManager.Instance.totalCodePerSecond);
            // Виводимо код + генерацію (c/s) меншим шрифтом знизу
            codeLinesText.text = $"Lines: {codeAmt}\n<size=50%><color=#88ff88>(+{codeRate} c/s)</color></size>";
            
            // Виводимо гроші + продажі ($/s)
            string moneyAmt = Utilities.FormatNumber(GameManager.Instance.money);
            double moneyPerSec = GameManager.Instance.totalSalesPerSecond * GameManager.Instance.codePrice;
            string moneyRate = Utilities.FormatNumber(moneyPerSec);
            moneyText.text = $"Money: ${moneyAmt}\n<size=50%><color=#88ff88>(+${moneyRate} /s)</color></size>";
        }
    }

    // --- Керування вікном магазину ---
    public void OpenShop()
    {
        shopContainerPanel.SetActive(true);
        OpenDevelopersTab(); // За замовчуванням відкриваємо першу вкладку
    }

    public void CloseShop()
    {
        shopContainerPanel.SetActive(false);
    }

    // --- Перемикання вкладок всередині магазину ---
    
    // Зворотна сумісність: якщо стара кнопка викликала цей метод
    public void OpenShopTab()
    {
        OpenDevelopersTab();
    }

    public void OpenDevelopersTab()
    {
        if (shopTabContent != null) shopTabContent.SetActive(true);
        if (marketersTabContent != null) marketersTabContent.SetActive(false);
        if (upgradesTabContent != null) upgradesTabContent.SetActive(false);

        UpdateButtonVisuals(shopTabButton, true);
        UpdateButtonVisuals(marketersTabButton, false);
        UpdateButtonVisuals(upgradesTabButton, false);
    }

    public void OpenMarketersTab()
    {
        // Якщо панель маркетингу не призначена, залишаємо панель розробників активною
        if (marketersTabContent != null)
        {
            if (shopTabContent != null) shopTabContent.SetActive(false);
            marketersTabContent.SetActive(true);
        }
        else
        {
            if (shopTabContent != null) shopTabContent.SetActive(true);
            Debug.LogWarning("Marketers Tab Content is not assigned in UIManager. Staying on Developers tab.");
        }
        
        if (upgradesTabContent != null) upgradesTabContent.SetActive(false);

        UpdateButtonVisuals(shopTabButton, false);
        UpdateButtonVisuals(marketersTabButton, true);
        UpdateButtonVisuals(upgradesTabButton, false);
    }

    public void OpenUpgradesTab()
    {
        if (shopTabContent != null) shopTabContent.SetActive(false);
        if (marketersTabContent != null) marketersTabContent.SetActive(false);
        if (upgradesTabContent != null) upgradesTabContent.SetActive(true);

        UpdateButtonVisuals(shopTabButton, false);
        UpdateButtonVisuals(marketersTabButton, false);
        UpdateButtonVisuals(upgradesTabButton, true);
    }

    // Затемнюємо неактивну вкладку, щоб гравець розумів де він знаходиться
    private void UpdateButtonVisuals(Button button, bool isActive)
    {
        if (button == null) return;
        
        ColorBlock cb = button.colors;
        cb.normalColor = isActive ? Color.white : new Color(0.6f, 0.6f, 0.6f, 1f);
        button.colors = cb;
    }
}