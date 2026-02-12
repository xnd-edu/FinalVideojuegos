using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class ToastMessage : MonoBehaviour
{
    [Header("Toast Settings")]
    [SerializeField] private float displayDuration = 5f;
    [SerializeField] private float fadeInDuration = 0.3f;
    [SerializeField] private float fadeOutDuration = 0.3f;

    private UIDocument uiDocument;
    private Label toastLabel;
    private VisualElement root;
    private Coroutine currentToast;

    private void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
    }

    private void OnEnable()
    {
        root = uiDocument.rootVisualElement;
        toastLabel = root.Q<Label>(GameConstants.UI.ToastLabel);

        // Ocultar al inicio
        if (root != null)
        {
            root.style.display = DisplayStyle.None;
            root.style.opacity = 0;
        }
    }

    public void Show(string message)
    {
        Show(message, displayDuration);
    }

    public void Show(string message, float duration)
    {
        // Detener cualquier toast actual
        if (currentToast != null)
        {
            StopCoroutine(currentToast);
        }

        currentToast = StartCoroutine(ShowToastCoroutine(message, duration));
    }

    private IEnumerator ShowToastCoroutine(string message, float duration)
    {
        toastLabel.text = message;
        
        root.style.display = DisplayStyle.Flex;

        // Fade in
        float elapsed = 0;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            root.style.opacity = Mathf.Lerp(0, 1, elapsed / fadeInDuration);
            yield return null;
        }
        root.style.opacity = 1;

        yield return new WaitForSeconds(duration);

        // Fade out
        elapsed = 0;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            root.style.opacity = Mathf.Lerp(1, 0, elapsed / fadeOutDuration);
            yield return null;
        }

        root.style.opacity = 0;
        root.style.display = DisplayStyle.None;
        
        currentToast = null;
    }

    public static string ColorText(string text, string hexColor)
    {
        return $"<color={hexColor}>{text}</color>";
    }

    public static string ColorText(string text, ToastColor color)
    {
        string hexColor = color switch
        {
            ToastColor.Red => "#FF4444",
            ToastColor.Green => "#44FF44",
            ToastColor.Blue => "#4444FF",
            ToastColor.Yellow => "#FFFF44",
            ToastColor.Orange => "#FFAA44",
            ToastColor.Purple => "#AA44FF",
            ToastColor.Cyan => "#44FFFF",
            _ => "#FFFFFF"
        };
        
        return ColorText(text, hexColor);
    }
}

public enum ToastColor
{
    White,
    Red,
    Green,
    Blue,
    Yellow,
    Orange,
    Purple,
    Cyan
}
