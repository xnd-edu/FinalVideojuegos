using UnityEngine;

public class EnemyContoller : MonoBehaviour
{
    private Transform head;

    [Header("Ruta")]
    [SerializeField] private Transform rutaInicio;
    [SerializeField] private Transform rutaFin;

    [Header("Movimiento")]
    [SerializeField] private float velMov = 2f;
    [SerializeField] private float distanciaMinima = 0.1f;
    private bool lookingRight = false;
    private Transform puntoObjetivo;

    [Header("Componentes (Opcional)")]
    [SerializeField] private Rigidbody2D rb2D;
    [SerializeField] private Animator animator;

    [Header("Muerte")]
    [SerializeField] private float fuerzaReboteJugador = 10f;

    private void Start()
    {
        // Obtener componentes si no están asignados
        if (rb2D == null)
            rb2D = GetComponent<Rigidbody2D>();
        
        if (animator == null)
            animator = GetComponent<Animator>();

        // Configurar Rigidbody2D para enemigo
        if (rb2D != null)
        {
            rb2D.gravityScale = 1f;
            rb2D.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        // Validar que tenemos los puntos de ruta
        if (rutaInicio == null || rutaFin == null)
        {
            Debug.LogError($"Enemigo '{gameObject.name}' no tiene puntos de ruta asignados!");
            enabled = false;
            return;
        }

        head = transform.Find(GameConstants.GameObjects.HeadController);
        
        // Configurar el HeadController
        if (head != null)
        {
            // Añadir el script de detección de cabeza si no lo tiene
            if (head.GetComponent<EnemyHead>() == null)
            {
                EnemyHead headScript = head.gameObject.AddComponent<EnemyHead>();
                headScript.enemyController = this;
            }
            
            // Asegurarse de que el collider sea trigger
            Collider2D headCollider = head.GetComponent<Collider2D>();
            if (headCollider != null)
            {
                headCollider.isTrigger = true;
            }
        }
        else
        {
            Debug.LogWarning($"Enemigo '{gameObject.name}' no tiene HeadController como hijo!");
        }

        // Empezar moviéndose hacia el punto final
        puntoObjetivo = rutaFin;
        
        // Posicionar el enemigo en el punto de inicio
        transform.position = rutaInicio.position;
    }

    private void Update()
    {
        if (rutaInicio == null || rutaFin == null)
            return;

        MoverHaciaPunto();
    }

    private void MoverHaciaPunto()
    {
        // Calcular dirección hacia el objetivo
        Vector2 direccion = (puntoObjetivo.position - transform.position).normalized;
        
        // Mover usando Rigidbody2D
        if (rb2D != null)
        {
            rb2D.linearVelocity = new Vector2(direccion.x * velMov, rb2D.linearVelocity.y);
        }
        else
        {
            // Movimiento alternativo sin Rigidbody2D
            transform.position = Vector2.MoveTowards(
                transform.position, 
                new Vector2(puntoObjetivo.position.x, transform.position.y), 
                velMov * Time.deltaTime
            );
        }

        // Voltear sprite según dirección
        if (direccion.x > 0 && !lookingRight)
            Turn();
        else if (direccion.x < 0 && lookingRight)
            Turn();

        // Verificar si llegó al objetivo
        float distancia = Vector2.Distance(
            new Vector2(transform.position.x, 0), 
            new Vector2(puntoObjetivo.position.x, 0)
        );

        if (distancia < distanciaMinima)
        {
            CambiarObjetivo();
        }
    }

    private void CambiarObjetivo()
    {
        // Alternar entre punto inicio y fin
        if (puntoObjetivo == rutaFin)
            puntoObjetivo = rutaInicio;
        else
            puntoObjetivo = rutaFin;

        Debug.Log($"Enemigo cambiando dirección hacia {puntoObjetivo.name}");
    }

    private void Turn()
    {
        lookingRight = !lookingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // Método público para matar al enemigo
    public void Morir(GameObject jugador)
    {
        Debug.Log($"Enemigo '{gameObject.name}' eliminado por el jugador!");

        // Add score for killing enemy
        ScoreManager.AddEnemyKill();

        // Reproducir sonido de muerte del enemigo
        AudioManager.PlaySFX(GameConstants.Audio.EnemyDeath);

        // Dar rebote al jugador
        Rigidbody2D jugadorRb = jugador.GetComponent<Rigidbody2D>();
        if (jugadorRb != null)
        {
            jugadorRb.linearVelocity = new Vector2(jugadorRb.linearVelocity.x, 0);
            jugadorRb.AddForce(Vector2.up * fuerzaReboteJugador, ForceMode2D.Impulse);
        }

        // Destruir el enemigo
        Destroy(gameObject);
    }

    // Visualizar la ruta en el editor
    private void OnDrawGizmos()
    {
        if (rutaInicio != null && rutaFin != null)
        {
            // Línea de la ruta
            Gizmos.color = Color.red;
            Gizmos.DrawLine(rutaInicio.position, rutaFin.position);

            // Esferas en los puntos
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(rutaInicio.position, 0.3f);
            
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(rutaFin.position, 0.3f);
        }
    }
}
