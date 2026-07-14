using UnityEngine;
using System.Collections.Generic;

public enum SFXType
{
    KeyboardClick,
    CoinJingle,
    PurchaseUp
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music Settings")]
    [Tooltip("Масив фонових треків (призначаються в Inspector з Assets/Music)")]
    public AudioClip[] musicTracks;
    
    private int currentTrackIndex = -1;
    private float musicVolume = 0.5f;
    private float sfxVolume = 0.5f;

    // Кешовані процедурні кліпи, щоб не генерувати їх щоразу
    private Dictionary<SFXType, AudioClip> sfxClips = new Dictionary<SFXType, AudioClip>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudioSources();
            LoadVolumeSettings();
            GenerateAllProceduralSFX();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayNextTrack();
    }

    private bool isManuallyPaused = false;

    private void Update()
    {
        // Якщо музика не грає, гра не згорнута, і є треки — переходимо до наступного
        if (musicSource != null && !musicSource.isPlaying && !isManuallyPaused && musicTracks != null && musicTracks.Length > 0)
        {
            PlayNextTrack();
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (musicSource == null) return;

        if (pauseStatus)
        {
            musicSource.Pause();
            isManuallyPaused = true;
        }
        else
        {
            musicSource.UnPause();
            isManuallyPaused = false;
        }
    }

    private void InitializeAudioSources()
    {
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = false; // AudioManager сам перемикає треки
            musicSource.playOnAwake = false;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
        }
    }

    private void LoadVolumeSettings()
    {
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.5f);

        if (musicSource != null) musicSource.volume = musicVolume;
        if (sfxSource != null) sfxSource.volume = sfxVolume;
    }

    // --- КЕРУВАННЯ ГУЧНІСТЮ ---

    public float GetMusicVolume() => musicVolume;
    public float GetSFXVolume() => sfxVolume;

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicSource != null) musicSource.volume = musicVolume;
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null) sfxSource.volume = sfxVolume;
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
    }

    // --- МУЗИЧНИЙ ПЛЕЙЛИСТ ---

    private void PlayNextTrack()
    {
        if (musicTracks == null || musicTracks.Length == 0) return;

        currentTrackIndex = (currentTrackIndex + 1) % musicTracks.Length;
        AudioClip nextTrack = musicTracks[currentTrackIndex];

        if (nextTrack != null && musicSource != null)
        {
            musicSource.clip = nextTrack;
            musicSource.volume = musicVolume;
            musicSource.Play();
            Debug.Log($"[Audio] Playing track: {nextTrack.name}");
        }
    }

    // --- ПРОЦЕДУРНЕ SFX ЯДРО ---

    public void PlaySFX(SFXType type)
    {
        if (sfxSource == null) return;

        if (sfxClips.TryGetValue(type, out AudioClip clip) && clip != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume);
        }
        else
        {
            // Якщо раптом немає в кеші — генеруємо знову
            AudioClip newClip = GenerateProceduralSFX(type);
            if (newClip != null)
            {
                sfxClips[type] = newClip;
                sfxSource.PlayOneShot(newClip, sfxVolume);
            }
        }
    }

    private void GenerateAllProceduralSFX()
    {
        sfxClips[SFXType.KeyboardClick] = GenerateProceduralSFX(SFXType.KeyboardClick);
        sfxClips[SFXType.CoinJingle] = GenerateProceduralSFX(SFXType.CoinJingle);
        sfxClips[SFXType.PurchaseUp] = GenerateProceduralSFX(SFXType.PurchaseUp);
    }

    private AudioClip GenerateProceduralSFX(SFXType type)
    {
        int sampleRate = 44100;
        float duration = 0.1f;
        
        if (type == SFXType.CoinJingle) duration = 0.25f;
        if (type == SFXType.PurchaseUp) duration = 0.35f;

        int samplesCount = (int)(sampleRate * duration);
        float[] samples = new float[samplesCount];

        switch (type)
        {
            case SFXType.KeyboardClick:
                // Звук механічного перемикача: короткий шум із експоненціальним затуханням
                for (int i = 0; i < samplesCount; i++)
                {
                    float progress = (float)i / samplesCount;
                    float whiteNoise = Random.Range(-1.0f, 1.0f);
                    // Швидке затухання
                    float envelope = Mathf.Exp(-progress * 25f);
                    samples[i] = whiteNoise * envelope * 0.4f; // обмежуємо амплітуду
                }
                break;

            case SFXType.CoinJingle:
                // Звук монети: дві високі синусоїди (B5 + E6) із дзвоновим затуханням
                float freq1 = 987.77f;
                float freq2 = 1318.51f;
                for (int i = 0; i < samplesCount; i++)
                {
                    float progress = (float)i / samplesCount;
                    float time = (float)i / sampleRate;

                    float wave1 = Mathf.Sin(2f * Mathf.PI * freq1 * time);
                    float wave2 = Mathf.Sin(2f * Mathf.PI * freq2 * time);

                    float envelope = Mathf.Exp(-progress * 6f); // плавне дзвонове затухання
                    samples[i] = (wave1 * 0.5f + wave2 * 0.5f) * envelope * 0.5f;
                }
                break;

            case SFXType.PurchaseUp:
                // Арпеджіо з трьох нот: C5 (523Hz), E5 (659Hz), G5 (784Hz)
                float[] notes = { 523.25f, 659.25f, 783.99f };
                float noteDuration = duration / 3.0f;
                int samplesPerNote = (int)(sampleRate * noteDuration);

                for (int i = 0; i < samplesCount; i++)
                {
                    int noteIndex = Mathf.Min((int)(i / samplesPerNote), notes.Length - 1);
                    float currentFreq = notes[noteIndex];
                    float time = (float)i / sampleRate;

                    float wave = Mathf.Sin(2f * Mathf.PI * currentFreq * time);
                    // Затухання всередині кожної ноти
                    float noteProgress = (float)(i % samplesPerNote) / samplesPerNote;
                    float envelope = Mathf.Exp(-noteProgress * 4f);

                    samples[i] = wave * envelope * 0.4f;
                }
                break;
        }

        AudioClip clip = AudioClip.Create($"SFX_{type}", samplesCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
