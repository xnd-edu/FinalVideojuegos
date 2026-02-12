using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

/// <summary>
/// Handles level intro fade using UI Toolkit
/// </summary>
public class LevelIntro : MonoBehaviour
{
    [Header("Camera References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private PlayerCamera playerCameraScript;
    [SerializeField] private Transform player;
    
    [Header("Intro Settings")]
    [SerializeField] private Transform introFocusPoint;
    [SerializeField] private float fadeOutDuration = 1.5f;
    [SerializeField] private float holdOnIntroDuration = 1.5f;
    [SerializeField] private float cameraTransitionDuration = 2f;
    [SerializeField] private AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    [Header("Player Control")]
    [SerializeField] private bool disablePlayerControl = true;
    
    [Header("UI Toolkit Fade")]
    [SerializeField] private UIDocument fadeUIDocument;
    
    [Header("Tutorial Toast")]
    [SerializeField] private bool showTutorialToast = true;
    [SerializeField] private string tutorialMessage = "Presiona A y D para moverte";
    [SerializeField] private float toastDelay = 0.5f;
    [SerializeField] private float toastDuration = 4f;
    
    private VisualElement fadeOverlay;
    private PlayerMovement playerMovement;
    private bool introComplete = false;

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogError("[LevelIntro] No Main Camera found in scene!");
            }
        }
        
        if (playerCameraScript == null && mainCamera != null)
        {
            playerCameraScript = mainCamera.GetComponent<PlayerCamera>();
            if (playerCameraScript == null)
            {
                Debug.LogError("[LevelIntro] PlayerCamera script not found on Main Camera!");
            }
            else
            {
                Debug.Log("[LevelIntro] PlayerCamera script found automatically");
            }
        }
        
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag(GameConstants.Tags.Player)?.transform;
            if (player == null)
            {
                Debug.LogError("[LevelIntro] Player not found! Make sure the player has the 'Player' tag.");
            }
        }
        
        if (player != null)
        {
            playerMovement = player.GetComponent<PlayerMovement>();
            if (playerMovement == null)
            {
                Debug.LogWarning("[LevelIntro] PlayerMovement script not found on Player. Player won't be disabled during intro.");
            }
        }
        
        if (fadeUIDocument != null)
        {
            var root = fadeUIDocument.rootVisualElement;
            fadeOverlay = root.Q<VisualElement>(GameConstants.UI.FadeOverlay);
            
            if (fadeOverlay == null)
            {
                Debug.LogError("[LevelIntro] FadeOverlay element not found in UI Document! Make sure the UXML has an element with name 'FadeOverlay'");
            }
        }
        else
        {
            Debug.LogError("[LevelIntro] Fade UI Document not assigned!");
        }
    }

    private void Start()
    {
        if (introFocusPoint != null)
        {
            HUDController.Hide();
            StartCoroutine(PlayIntroSequence());
        }
        else
        {
            EnablePlayerCamera();
        }
    }

    private IEnumerator PlayIntroSequence()
    {
        if (playerCameraScript != null)
            playerCameraScript.enabled = false;
        
        if (disablePlayerControl && playerMovement != null)
            playerMovement.enabled = false;
        
        if (fadeOverlay != null)
        {
            fadeOverlay.style.opacity = 1f;
            fadeOverlay.style.display = DisplayStyle.Flex;
        }
        
        Vector3 cameraZ = new Vector3(0, 0, mainCamera.transform.position.z);
        mainCamera.transform.position = (Vector3)introFocusPoint.position + cameraZ;
        
        AudioManager.PlayMusic(GameConstants.Audio.LevelOne);

        // Transiciones
        yield return StartCoroutine(FadeFromBlack());
        yield return new WaitForSeconds(holdOnIntroDuration);
        yield return StartCoroutine(TransitionCameraToPlayer());
        
        EnablePlayerCamera();
        
        if (disablePlayerControl && playerMovement != null)
            playerMovement.enabled = true;
        
        HUDController.ToggleHUD(true, 1f);

        // Empezar el contador al finalizar la intro
        ScoreManager.ResetScore();
        
        if (showTutorialToast)
        {
            yield return new WaitForSeconds(toastDelay);
            ShowTutorialToast();
        }
        
        introComplete = true;
    }

    private IEnumerator FadeFromBlack()
    {
        float elapsed = 0f;
        
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeOutDuration);
            
            if (fadeOverlay != null)
            {
                fadeOverlay.style.opacity = alpha;
            }
            
            yield return null;
        }
        
        if (fadeOverlay != null)
        {
            fadeOverlay.style.opacity = 0f;
            fadeOverlay.style.display = DisplayStyle.None;
        }
    }

    private IEnumerator TransitionCameraToPlayer()
    {
        if (player == null)
            yield break;
        
        Vector3 startPosition = mainCamera.transform.position;
        Vector3 cameraZ = new Vector3(0, 0, startPosition.z);
        
        float elapsed = 0f;
        
        while (elapsed < cameraTransitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / cameraTransitionDuration;
            float curveValue = transitionCurve.Evaluate(t);
            
            Vector3 targetPosition = (Vector3)player.position + cameraZ;
            mainCamera.transform.position = Vector3.Lerp(startPosition, targetPosition, curveValue);
            
            yield return null;
        }
    }

    private void EnablePlayerCamera()
    {
        if (playerCameraScript != null)
        {
            playerCameraScript.enabled = true;
        }
    }

    private void ShowTutorialToast()
    {
        string highlightedA = ToastManager.Highlight("A", ToastColor.Orange);
        string highlightedD = ToastManager.Highlight("D", ToastColor.Orange);
        
        string formattedMessage = tutorialMessage
            .Replace("A", highlightedA)
            .Replace("D", highlightedD);
        
        ToastManager.Show(formattedMessage, toastDuration);
    }

    public void SkipIntro()
    {
        if (!introComplete)
        {
            StopAllCoroutines();
            
            if (fadeOverlay != null)
            {
                fadeOverlay.style.opacity = 0f;
                fadeOverlay.style.display = DisplayStyle.None;
            }
            
            EnablePlayerCamera();
            
            if (disablePlayerControl && playerMovement != null)
                playerMovement.enabled = true;
            
            HUDController.Show();

            // Empezar el contador al saltar la intro
            ScoreManager.ResetScore();
            
            introComplete = true;
        }
    }

    private void Update()
    {
        if (!introComplete && Input.GetKeyDown(KeyCode.Space))
        {
            SkipIntro();
        }
    }
}
