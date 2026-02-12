using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;
    
    [Header("Configuración")]
    [SerializeField] private string carpetaMusica = "Music";
    [SerializeField] private string carpetaSFX = "SFX";
    [SerializeField] [Range(0f, 1f)] private float volumenMusica = 0.5f;
    [SerializeField] [Range(0f, 1f)] private float volumenSFX = 0.7f;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private Dictionary<string, AudioClip> audioCache;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudio();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeAudio()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = volumenMusica;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.volume = volumenSFX;

        audioCache = new Dictionary<string, AudioClip>();
        
        Debug.Log("AudioManager initialized successfully");
    }

    // Load and cache audio on demand
    private AudioClip LoadAudio(string folder, string fileName)
    {
        string key = $"{folder}/{fileName}";
        
        // If already cached, return it
        if (audioCache.ContainsKey(key))
        {
            return audioCache[key];
        }

        // Load from Resources
        AudioClip clip = Resources.Load<AudioClip>(key);
        
        if (clip != null)
        {
            audioCache[key] = clip;
        }
        else
        {
            Debug.LogWarning($"Audio not found: Resources/{key}");
        }

        return clip;
    }

    // =====

    public static void PlayMusic(string fileName)
    {
        if (instance == null)
        {
            Debug.LogError("AudioManager instance is null! Make sure AudioManager GameObject exists in the scene.");
            return;
        }

        AudioClip clip = instance.LoadAudio(instance.carpetaMusica, fileName);
        if (clip != null)
        {
            if (instance.musicSource.clip != clip)
            {
                instance.musicSource.clip = clip;
                instance.musicSource.Play();
                Debug.Log($"Playing music: {fileName}");
            }
        }
        else
        {
            Debug.LogError($"Failed to load music: {fileName} from Resources/{instance.carpetaMusica}/");
        }
    }

    public static void PlaySFX(string fileName)
    {
        if (instance == null) return;

        AudioClip clip = instance.LoadAudio(instance.carpetaSFX, fileName);
        if (clip != null)
        {
            instance.sfxSource.PlayOneShot(clip);
        }
    }

    public static void StopMusic()
    {
        if (instance != null)
        {
            instance.musicSource.Stop();
        }
    }

    public static void SetMusicVolume(float volume)
    {
        if (instance != null)
        {
            instance.musicSource.volume = Mathf.Clamp01(volume);
        }
    }

    public static void SetSFXVolume(float volume)
    {
        if (instance != null)
        {
            instance.sfxSource.volume = Mathf.Clamp01(volume);
        }
    }
}