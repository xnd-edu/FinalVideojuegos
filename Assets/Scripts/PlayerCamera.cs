using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private Transform objetivo;
    [Tooltip("Si no se asigna, buscará automáticamente el objeto con tag 'Player'")]
    
    [Header("Suavizado de Movimiento")]
    [SerializeField] private float tiempoSuavizado = 0.15f;
    [Tooltip("Tiempo que tarda la cámara en alcanzar el objetivo (0.1 = rápido, 0.5 = lento)")]
    
    [Header("Offset de Cámara")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);
    [Tooltip("Distancia de la cámara respecto al jugador (solo X e Y se usan para seguimiento)")]
    
    [Header("Límites de Cámara (Opcional)")]
    [SerializeField] private bool usarLimites = false;
    [SerializeField] private float limiteIzquierdo = -10f;
    [SerializeField] private float limiteDerecho = 10f;
    [SerializeField] private float limiteInferior = -5f;
    [SerializeField] private float limiteSuperior = 5f;

    private float zInicial;
    private Vector3 velocidad = Vector3.zero;

    void Start()
    {
        // Guardar la posición Z inicial de la cámara
        zInicial = transform.position.z;
        
        // Si no se asignó un objetivo manualmente, buscar el jugador
        if (objetivo == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                objetivo = player.transform;
                Debug.Log("Cámara encontró al jugador automáticamente");
            }
            else
            {
                Debug.LogWarning("No se encontró ningún objeto con tag 'Player'. Asigna el objetivo manualmente o añade el tag 'Player' al jugador.");
            }
        }
    }

    void LateUpdate()
    {
        if (objetivo == null)
            return;

        // Calcular la posición deseada SOLO en X e Y
        Vector3 posicionDeseada = new Vector3(
            objetivo.position.x + offset.x,
            objetivo.position.y + offset.y,
            zInicial  // Mantener el Z inicial de la cámara
        );

        // Aplicar límites si están activados
        if (usarLimites)
        {
            posicionDeseada.x = Mathf.Clamp(posicionDeseada.x, limiteIzquierdo, limiteDerecho);
            posicionDeseada.y = Mathf.Clamp(posicionDeseada.y, limiteInferior, limiteSuperior);
        }

        // Usar SmoothDamp para un movimiento más suave
        Vector3 posicionSuavizada = Vector3.SmoothDamp(
            transform.position, 
            posicionDeseada, 
            ref velocidad, 
            tiempoSuavizado
        );
        
        // Asegurar que el Z siempre es el inicial
        posicionSuavizada.z = zInicial;
        
        // Actualizar la posición de la cámara
        transform.position = posicionSuavizada;
    }

    // Método para cambiar el objetivo de la cámara en tiempo de ejecución
    public void CambiarObjetivo(Transform nuevoObjetivo)
    {
        objetivo = nuevoObjetivo;
    }

    // Método para configurar límites en tiempo de ejecución
    public void ConfigurarLimites(float izq, float der, float inf, float sup)
    {
        usarLimites = true;
        limiteIzquierdo = izq;
        limiteDerecho = der;
        limiteInferior = inf;
        limiteSuperior = sup;
    }

    // Visualizar los límites en el editor (opcional)
    private void OnDrawGizmos()
    {
        if (usarLimites)
        {
            Gizmos.color = Color.cyan;
            Vector3 centro = new Vector3(
                (limiteIzquierdo + limiteDerecho) / 2f,
                (limiteInferior + limiteSuperior) / 2f,
                transform.position.z
            );
            Vector3 tamaño = new Vector3(
                limiteDerecho - limiteIzquierdo,
                limiteSuperior - limiteInferior,
                0f
            );
            Gizmos.DrawWireCube(centro, tamaño);
        }
    }
}
