using UnityEngine;
using System;

public class ScoreManager : MonoBehaviour
{
    private static ScoreManager instance;

    [Header("Score Settings")]
    [SerializeField] private int maxTimeBonus = 1000;
    [SerializeField] private float timeBonusDuration = 300f;
    
    [Header("Point Values")]
    [SerializeField] private int enemyKillPoints = 50;
    [SerializeField] private int coinPoints = 10;
    [SerializeField] private int damagePoints = -20;

    private int currentScore = 0;
    private float elapsedTime = 0f;
    private bool isCounting = true;

    public static event Action<int> OnScoreChanged;
    public static event Action<float> OnTimeChanged;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ResetScore();
    }

    private void Update()
    {
        if (isCounting)
        {
            elapsedTime += Time.deltaTime;
            OnTimeChanged?.Invoke(elapsedTime);
        }
    }

    // =====

    public static void AddScore(int points)
    {
        if (instance != null)
        {
            instance.currentScore += points;
            OnScoreChanged?.Invoke(instance.currentScore);
            Debug.Log($"[ScoreManager] Score: +{points} = {instance.currentScore}");
        }
    }

    public static void AddEnemyKill()
    {
        if (instance != null)
        {
            AddScore(instance.enemyKillPoints);
        }
    }

    public static void AddCoin()
    {
        if (instance != null)
        {
            AddScore(instance.coinPoints);
        }
    }

    public static void AddDamage()
    {
        if (instance != null)
        {
            AddScore(instance.damagePoints);
        }
    }

    // Calcula el bonus de tiempo basado en el tiempo transcurrido
    public static int GetTimeBonus()
    {
        if (instance == null)
            return 0;

        float ratio = Mathf.Clamp01(1f - (instance.elapsedTime / instance.timeBonusDuration));
        return Mathf.RoundToInt(instance.maxTimeBonus * ratio);
    }

    public static int GetFinalScore()
    {
        if (instance == null)
            return 0;

        return instance.currentScore + GetTimeBonus();
    }


    // Puntuación sin bonus de tiempo
    public static int GetCurrentScore()
    {
        return instance != null ? instance.currentScore : 0;
    }

    public static float GetElapsedTime()
    {
        return instance != null ? instance.elapsedTime : 0f;
    }

    // Formato para el HUD
    public static string GetFormattedTime()
    {
        if (instance == null)
            return "0:00";

        int minutes = Mathf.FloorToInt(instance.elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(instance.elapsedTime % 60f);
        return $"{minutes}:{seconds:00}";
    }

    public static void StopTimer()
    {
        if (instance != null)
        {
            instance.isCounting = false;
            Debug.Log($"[ScoreManager] Timer stopped at {GetFormattedTime()}");
        }
    }

    public static void ResetScore()
    {
        if (instance != null)
        {
            instance.currentScore = 0;
            instance.elapsedTime = 0f;
            instance.isCounting = true;
            OnScoreChanged?.Invoke(0);
            OnTimeChanged?.Invoke(0f);
            Debug.Log("[ScoreManager] Score and time reset");
        }
    }
}
