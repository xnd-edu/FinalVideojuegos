using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class HUDController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private PlayerLife playerLife;

    private VisualElement hudRoot;
    private VisualElement[] corazones;
    private Label scoreLabel;
    private Label timeLabel;
    private int vidasAnteriores;
    private static HUDController instance;

    void Awake()
    {
        instance = this;
    }

    void OnEnable()
    {
        var uiDocument = GetComponent<UIDocument>();
        hudRoot = uiDocument.rootVisualElement;

        // Obtener referencias a los corazones
        corazones = new VisualElement[3];
        corazones[0] = hudRoot.Q<VisualElement>(GameConstants.UI.Corazon1);
        corazones[1] = hudRoot.Q<VisualElement>(GameConstants.UI.Corazon2);
        corazones[2] = hudRoot.Q<VisualElement>(GameConstants.UI.Corazon3);

        // Obtener referencias a score y time
        scoreLabel = hudRoot.Q<Label>(GameConstants.UI.ScoreLabel);
        timeLabel = hudRoot.Q<Label>(GameConstants.UI.TimeLabel);

        // Buscar PlayerLife si no está asignado
        if (playerLife == null)
        {
            playerLife = FindFirstObjectByType<PlayerLife>();
        }

        // Suscribirse a eventos de score
        ScoreManager.OnScoreChanged += UpdateScore;
        ScoreManager.OnTimeChanged += UpdateTime;

        vidasAnteriores = -1; // Forzar actualización inicial
    }

    void OnDisable()
    {
        // Desuscribirse de eventos
        ScoreManager.OnScoreChanged -= UpdateScore;
        ScoreManager.OnTimeChanged -= UpdateTime;
    }

    void Update()
    {
        if (playerLife == null || corazones[0] == null)
            return;

        int vidasActuales = playerLife.ObtenerVidas();

        // Solo actualizar si las vidas cambiaron
        if (vidasActuales != vidasAnteriores)
        {
            ActualizarCorazones(vidasActuales);
            vidasAnteriores = vidasActuales;
        }
    }

    private void ActualizarCorazones(int vidas)
    {
        for (int i = 0; i < corazones.Length; i++)
        {
            if (i < vidas)
            {
                // Corazón lleno
                corazones[i].RemoveFromClassList(GameConstants.UI.CorazonVacio);
                corazones[i].style.opacity = 1f;
            }
            else
            {
                // Corazón vacío
                corazones[i].AddToClassList(GameConstants.UI.CorazonVacio);
                corazones[i].style.opacity = 0.3f;
            }
        }
    }

    private void UpdateScore(int score)
    {
        if (scoreLabel != null)
        {
            scoreLabel.text = $"Score: {score}";
        }
    }

    private void UpdateTime(float time)
    {
        if (timeLabel != null)
        {
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            timeLabel.text = $"Time: {minutes}:{seconds:00}";
        }
    }

    // ===== PUBLIC STATIC METHODS FOR HUD CONTROL =====

    /// <summary>
    /// Hides the HUD instantly
    /// </summary>
    public static void Hide()
    {
        if (instance != null && instance.hudRoot != null)
        {
            instance.hudRoot.style.opacity = 0f;
            instance.hudRoot.style.display = DisplayStyle.None;
        }
    }

    /// <summary>
    /// Shows the HUD instantly
    /// </summary>
    public static void Show()
    {
        if (instance != null && instance.hudRoot != null)
        {
            instance.hudRoot.style.display = DisplayStyle.Flex;
            instance.hudRoot.style.opacity = 1f;
        }
    }

    /// <summary>
    /// Fades the HUD in or out
    /// </summary>
    /// <param name="fadeIn">True to fade in, false to fade out</param>
    /// <param name="duration">Duration of the fade in seconds</param>
    public static void ToggleHUD(bool fadeIn, float duration)
    {
        if (instance != null)
        {
            instance.StopAllCoroutines();
            instance.StartCoroutine(instance.FadeHUD(fadeIn, duration));
        }
    }

    private IEnumerator FadeHUD(bool fadeIn, float duration)
    {
        if (hudRoot == null)
            yield break;

        // Ensure HUD is visible if fading in
        if (fadeIn)
        {
            hudRoot.style.display = DisplayStyle.Flex;
        }

        float startAlpha = fadeIn ? 0f : 1f;
        float endAlpha = fadeIn ? 1f : 0f;
        float elapsed = 0f;

        // Set initial alpha
        hudRoot.style.opacity = startAlpha;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            hudRoot.style.opacity = alpha;
            yield return null;
        }

        // Ensure final alpha
        hudRoot.style.opacity = endAlpha;

        // Hide if faded out
        if (!fadeIn)
        {
            hudRoot.style.display = DisplayStyle.None;
        }
    }
}
