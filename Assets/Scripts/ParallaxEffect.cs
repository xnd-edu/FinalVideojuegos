using UnityEngine;

public class ParalaxEffect : MonoBehaviour
{
    private float _startingPosX;
    private float _startingPosY;
    private float _lengthOfSprite;
    
    [Header("Parallax Settings")]
    [Tooltip("Amount of parallax scroll on X axis (0 = moves with camera, 1 = static)")]
    public float AmountOfParallaxX = 0.5f;
    
    [Tooltip("Amount of parallax scroll on Y axis (0 = moves with camera, 1 = static)")]
    public float AmountOfParallaxY = 0.5f;
    
    [Header("References")]
    public Camera MainCamera;

    void Start()
    {
        // Getting the starting position of sprite
        _startingPosX = transform.position.x;
        _startingPosY = transform.position.y;

        // Sacar el largo del sprite para calcular el loop (si es necesario)
        _lengthOfSprite = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void LateUpdate()
    {
        Vector3 cameraPosition = MainCamera.transform.position;
        
        float distanceX = cameraPosition.x * AmountOfParallaxX;
        float distanceY = cameraPosition.y * AmountOfParallaxY;

        Vector3 newPosition = new Vector3(
            _startingPosX + distanceX, 
            _startingPosY + distanceY, 
            transform.position.z
        );

        transform.position = newPosition;
    }
}
