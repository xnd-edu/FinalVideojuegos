using UnityEngine;

public class ToastManager : MonoBehaviour
{
    private static ToastManager instance;
    private ToastMessage toastMessage;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            toastMessage = GetComponent<ToastMessage>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void Show(string message)
    {
        if (instance != null && instance.toastMessage != null)
        {
            instance.toastMessage.Show(message);
        }
        else
        {
            Debug.LogWarning("ToastManager not initialized!");
        }
    }

    public static void Show(string message, float duration)
    {
        if (instance != null && instance.toastMessage != null)
        {
            instance.toastMessage.Show(message, duration);
        }
        else
        {
            Debug.LogWarning("ToastManager not initialized!");
        }
    }

    public static string Highlight(string text, ToastColor color = ToastColor.Yellow)
    {
        return ToastMessage.ColorText(text, color);
    }

    public static string Highlight(string text, string hexColor)
    {
        return ToastMessage.ColorText(text, hexColor);
    }
}
