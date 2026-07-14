using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsPopupUI : MonoBehaviour
{
    [Header("UI Sliders")]
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    [Header("Reset Section")]
    [SerializeField] private Button resetSaveButton;
    [SerializeField] private GameObject confirmResetPanel; // Додаткова плашка підтвердження скидання
    [SerializeField] private Button confirmResetButton;
    [SerializeField] private Button cancelResetButton;

    [Header("Navigation")]
    [SerializeField] private Button closeButton;

    private void Awake()
    {
        // Кнопка закриття
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseSettings);
        }

        // Початкова гучність
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXSliderChanged);
        }

        // Секція Hard Reset
        if (resetSaveButton != null)
        {
            resetSaveButton.onClick.AddListener(ShowResetConfirmation);
        }

        if (confirmResetButton != null)
        {
            confirmResetButton.onClick.AddListener(ExecuteHardReset);
        }

        if (cancelResetButton != null)
        {
            cancelResetButton.onClick.AddListener(HideResetConfirmation);
        }
    }

    private void OnEnable()
    {
        // Завантажуємо поточні значення гучності при відкритті панелі
        if (AudioManager.Instance != null)
        {
            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.value = AudioManager.Instance.GetMusicVolume();
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.value = AudioManager.Instance.GetSFXVolume();
            }
        }

        HideResetConfirmation();
    }

    public void OpenSettings()
    {
        gameObject.SetActive(true);
    }

    public void CloseSettings()
    {
        gameObject.SetActive(false);
        
        // Програємо звук кліку при закритті
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(SFXType.KeyboardClick);
        }
    }

    private void OnMusicSliderChanged(float val)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(val);
        }
    }

    private void OnSFXSliderChanged(float val)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(val);
        }
    }

    // --- Hard Reset ---

    private void ShowResetConfirmation()
    {
        if (confirmResetPanel != null)
        {
            confirmResetPanel.SetActive(true);
        }
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(SFXType.KeyboardClick);
        }
    }

    private void HideResetConfirmation()
    {
        if (confirmResetPanel != null)
        {
            confirmResetPanel.SetActive(false);
        }
    }

    private void ExecuteHardReset()
    {
        Debug.Log("[Settings] Executing Hard Reset...");

        // 1. Видаляємо файл збереження
        SaveSystem.DeleteSave();

        // 2. Перезавантажуємо поточну сцену
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
}
