using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerLife : MonoBehaviour
{
    [Header("Sistema de Vidas")]
    [SerializeField] private int maxVidas = 3;
    private int vidasActuales;

    [Header("Configuración de Daño")]
    [SerializeField] private float tiempoInvencibilidad = 1.5f;
    private bool esInvencible = false;
    private float tiempoInvencibilidadRestante;

    [Header("Efectos Visuales (Opcional)")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color colorDaño = Color.red;
    private Color colorOriginal;

    void Start()
    {
        vidasActuales = maxVidas;
        
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer != null)
            colorOriginal = spriteRenderer.color;
    }

    void Update()
    {
        // Actualizar temporizador de invencibilidad
        if (esInvencible)
        {
            tiempoInvencibilidadRestante -= Time.deltaTime;
            
            if (tiempoInvencibilidadRestante <= 0)
            {
                esInvencible = false;
                if (spriteRenderer != null)
                    spriteRenderer.color = colorOriginal;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(GameConstants.Tags.Spike) && !esInvencible)
        {
            PerderVida();
        }

        if (collision.CompareTag(GameConstants.Tags.Void))
        {
            PerderVida();
            Respawn();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // También detectar colisiones (en caso de que uses Collider2D sin trigger)
        if (collision.gameObject.CompareTag(GameConstants.Tags.Enemy) && !esInvencible)
        {
            PerderVida();
        }

        if (collision.gameObject.CompareTag(GameConstants.Tags.Void))
        {
            PerderVida();
            Respawn();
        }
    }

    private void PerderVida()
    {
        vidasActuales--;
        Debug.Log("Vidas restantes: " + vidasActuales);

        // Reproducir sonido de daño
        AudioManager.PlaySFX(GameConstants.Audio.Damage);

        ScoreManager.AddDamage();

        // Activar invencibilidad temporal
        esInvencible = true;
        tiempoInvencibilidadRestante = tiempoInvencibilidad;

        // Efecto visual de daño
        if (spriteRenderer != null)
            spriteRenderer.color = colorDaño;

        // Verificar Game Over
        if (vidasActuales <= 0)
        {
            GameOver();
        }
    }

    private void Respawn()
    {
        Transform puntoRespawn = GameObject.Find(GameConstants.GameObjects.RespawnPoint).transform;
        if (puntoRespawn != null)
        {
            transform.position = puntoRespawn.position;
            AudioManager.PlaySFX(GameConstants.Audio.Respawn);
            Debug.Log("Jugador respawneado.");
        }
    }

    private void GameOver()
    {
        Debug.Log("Game Over!");
        AudioManager.PlaySFX(GameConstants.Audio.Death);
        SceneManager.LoadScene(GameConstants.Scenes.MainMenu);

        vidasActuales = maxVidas; // Reiniciar vidas para la próxima vez
    }

    // Método público para obtener las vidas actuales (útil para UI)
    public int ObtenerVidas()
    {
        return vidasActuales;
    }

    // Método público para curar al jugador (opcional)
    public void CurarVida(int cantidad)
    {
        vidasActuales = Mathf.Min(vidasActuales + cantidad, maxVidas);
        Debug.Log("Vida recuperada. Vidas actuales: " + vidasActuales);
    }
}
