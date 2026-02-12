using UnityEngine;

public class CoinController : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verificar si el objeto que colisionó es el jugador
        if (collision.CompareTag("Player"))
        {
            ScoreManager.AddCoin();
            AudioManager.PlaySFX(GameConstants.Audio.Coin);
            // Destruir la moneda después de ser recogida
            Destroy(gameObject);
        }
    }
}
