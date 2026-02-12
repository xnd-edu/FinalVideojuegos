using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EndGame : MonoBehaviour
{
    [Header("End Game Settings")]
    [SerializeField] private string completionMessage = "¡Nivel completado!";
    [SerializeField] private float delayBeforeMenu = 5f;
    [SerializeField] private bool disablePlayerControl = true;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasTriggered)
            return;

        if (collision.gameObject.CompareTag(GameConstants.Tags.Player))
        {
            hasTriggered = true;
            StartCoroutine(CompleteLevel(collision.gameObject));
        }
    }

    private IEnumerator CompleteLevel(GameObject player)
    {
        Debug.Log("[EndGame] Nivel completado!");

        ScoreManager.StopTimer();

        if (disablePlayerControl)
        {
            PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (playerMovement != null)
            {
                playerMovement.enabled = false;
            }
            if (rb != null)
            {
                rb.linearVelocityX = 0f;
            }
        }

        // Calcular puntuación y tiempo
        int baseScore = ScoreManager.GetCurrentScore();
        int timeBonus = ScoreManager.GetTimeBonus();
        int finalScore = ScoreManager.GetFinalScore();
        string time = ScoreManager.GetFormattedTime();

        string message = completionMessage + "\n" +
                        "Score: " + ToastManager.Highlight(baseScore.ToString(), ToastColor.Yellow) + "\n" +
                        "Time: " + time + " (+" + ToastManager.Highlight(timeBonus.ToString(), ToastColor.Green) + ")\n" +
                        "Total: " + ToastManager.Highlight(finalScore.ToString(), ToastColor.Orange);
        
        ToastManager.Show(message, delayBeforeMenu);
        
        AudioManager.PlaySFX(GameConstants.Audio.Victory);

        yield return new WaitForSecondsRealtime(delayBeforeMenu);

        // Volver al menú principal
        SceneManager.LoadScene(GameConstants.Scenes.MainMenu);
    }
}
