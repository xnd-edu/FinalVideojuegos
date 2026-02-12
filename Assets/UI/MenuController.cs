using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuControllerMB : MonoBehaviour
{
    [Header("Animación de Aparición")]
    [SerializeField] private float delayEntreElementos = 10f;
    [SerializeField] private float delayInicial = 2f;

    [Header("Fade Transition")]
    [SerializeField] private UIDocument fadeUIDocument;
    [SerializeField] private float fadeOutDuration = 1f;

    private Button playBtn;
    private Button salirBtn;
    private VisualElement fadeOverlay;

    void OnEnable()
    {
        var uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;

        playBtn = root.Q<Button>(GameConstants.UI.PlayBtn);
        salirBtn = root.Q<Button>(GameConstants.UI.SalirBtn);

        // Eventos de click
        playBtn.clicked += OnPlayClicked;
        salirBtn.clicked += OnExitClicked;

        // Eventos de hover (mouse enter)
        playBtn.RegisterCallback<MouseEnterEvent>(OnButtonHover);
        salirBtn.RegisterCallback<MouseEnterEvent>(OnButtonHover);

        // Get fade overlay from UI Toolkit if assigned
        if (fadeUIDocument != null)
        {
            var fadeRoot = fadeUIDocument.rootVisualElement;
            fadeOverlay = fadeRoot.Q<VisualElement>(GameConstants.UI.FadeOverlay);
            
            if (fadeOverlay != null)
            {
                // Ensure fade is hidden initially
                fadeOverlay.style.opacity = 0f;
                fadeOverlay.style.display = DisplayStyle.None;
            }
        }

        StartCoroutine(AnimarAparicionBotones());
    }

    void Start()
    {
        AudioManager.PlayMusic(GameConstants.Audio.MenuTheme);
    }

    private IEnumerator AnimarAparicionBotones()
    {
        yield return new WaitForSeconds(delayInicial);

        playBtn.AddToClassList(GameConstants.UI.ButtonVisible);
        
        yield return new WaitForSeconds(delayEntreElementos);
        
        salirBtn.AddToClassList(GameConstants.UI.ButtonVisible);
    }

    // Método que se ejecuta cuando el mouse entra en un botón
    private void OnButtonHover(MouseEnterEvent evt)
    {
        AudioManager.PlaySFX(GameConstants.Audio.Click);
    }

    private void OnPlayClicked()
    {
        AudioManager.PlaySFX(GameConstants.Audio.Confirm);
        Debug.Log("Cargando escena principal...");
        
        // Start fade out transition
        StartCoroutine(FadeToScene(GameConstants.Scenes.Level1));
    }

    private void OnExitClicked()
    {
        AudioManager.PlaySFX(GameConstants.Audio.Cancel);
        Debug.Log("Saliendo del juego...");
        
        // Start fade out before exiting
        StartCoroutine(FadeToExit());
    }

    private IEnumerator FadeToScene(string sceneName)
    {
        // Fade to black
        if (fadeOverlay != null)
        {
            fadeOverlay.style.display = DisplayStyle.Flex;
            
            float elapsed = 0f;
            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(0f, 1f, elapsed / fadeOutDuration);
                fadeOverlay.style.opacity = alpha;
                yield return null;
            }
            
            fadeOverlay.style.opacity = 1f;
        }
        else
        {
            // If no fade overlay, just wait a bit
            yield return new WaitForSeconds(0.5f);
        }
        
        // Load scene
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeToExit()
    {
        // Fade to black
        if (fadeOverlay != null)
        {
            fadeOverlay.style.display = DisplayStyle.Flex;
            
            float elapsed = 0f;
            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(0f, 1f, elapsed / fadeOutDuration);
                fadeOverlay.style.opacity = alpha;
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(0.5f);
        }
        
        // Exit application
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }
}
