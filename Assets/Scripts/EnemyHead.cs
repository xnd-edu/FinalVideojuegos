using UnityEngine;

public class EnemyHead : MonoBehaviour
{
    [HideInInspector]
    public EnemyContoller enemyController;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verificar si el objeto que colisionó es el jugador
        if (collision.CompareTag("Player"))
        {
            // Verificar que el jugador esté cayendo (velocidad Y negativa)
            Rigidbody2D playerRb = collision.GetComponent<Rigidbody2D>();
            
            if (playerRb != null && playerRb.linearVelocity.y < 0)
            {
                // El jugador está cayendo, matar al enemigo
                if (enemyController != null)
                {
                    enemyController.Morir(collision.gameObject);
                }
            }
        }
    }
}
