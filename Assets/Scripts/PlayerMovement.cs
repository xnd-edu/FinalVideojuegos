using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb2D;
    private Animator animator;

    [Header("Movement")]
    private float movH = 0f;
    private bool sprint = false;
    [SerializeField] private float velMov = 400;
    [Range(0, 0.3f)][SerializeField] private float movSoftening = 0.1f;
    [SerializeField] private float sprintMul = 1.5f;
    private Vector3 vel = Vector3.zero;
    private bool lookingRight = true;

    [Header("Jump")]
    [SerializeField] private float jumpStrength = 600;
    [SerializeField] private LayerMask floorType;
    [SerializeField] private Transform floorController;
    [SerializeField] private Vector3 boxDimensions;
    [SerializeField] private bool onFloor;
    [SerializeField] private bool canJump = true;
    private bool jump = false;

    [Header("Audio")]
    [SerializeField] private string jumpSoundName = GameConstants.Audio.Jump;

    private void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        movH = Input.GetAxisRaw("Horizontal") * velMov;

        onFloor = Physics2D.OverlapBox(floorController.position, boxDimensions, 0f, floorType);

        bool sprintPressed = Input.GetButton("Sprint");

        if (onFloor && sprintPressed)
            sprint = true;
        else if (!sprintPressed)
            sprint = false;

        if (Input.GetButtonDown("Jump") && onFloor && canJump)
        {
            jump = true;
            
            // Reproducir sonido de salto
            AudioManager.PlaySFX(jumpSoundName);
        }

        // Actualizar animaciones basándose en el estado actual
        ActualizarAnimaciones();
    }

    private void FixedUpdate()
    {
        Move(movH * Time.fixedDeltaTime, jump, sprint);
        jump = false;
    }

    private void ActualizarAnimaciones()
    {
        // Parámetros del Animator
        animator.SetBool(GameConstants.AnimatorParams.IsGrounded, onFloor);
        animator.SetFloat(GameConstants.AnimatorParams.VelocityY, rb2D.linearVelocity.y);

        // Lógica de animaciones
        if (!onFloor)
        {
            // En el aire - animación de salto
            animator.SetBool(GameConstants.AnimatorParams.IsJumping, true);
            animator.SetBool(GameConstants.AnimatorParams.IsRunning, false);
        }
        else if (Mathf.Abs(movH) > 0.01f)
        {
            // En el suelo y moviéndose - animación de correr
            animator.SetBool(GameConstants.AnimatorParams.IsRunning, true);
            animator.SetBool(GameConstants.AnimatorParams.IsJumping, false);
        }
        else
        {
            // En el suelo y quieto - animación idle
            animator.SetBool(GameConstants.AnimatorParams.IsRunning, false);
            animator.SetBool(GameConstants.AnimatorParams.IsJumping, false);
        }
    }

    private void Move(float move, bool jumping, bool sprinting)
    {
        Vector3 objVel = new Vector2(move, rb2D.linearVelocity.y);

        if (sprinting)
            objVel = new Vector2(move * sprintMul, rb2D.linearVelocity.y);

        rb2D.linearVelocity = Vector3.SmoothDamp(rb2D.linearVelocity, objVel, ref vel, movSoftening);

        if (move > 0 && !lookingRight)
            Turn();
        else if (move < 0 && lookingRight)
            Turn();

        if (onFloor && jumping)
        {
            onFloor = false;
            rb2D.AddForce(new Vector2(0f, jumpStrength));
        }
    }

    private void Turn()
    {
        lookingRight = !lookingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    public void ToggleJump(bool canJump)
    {
        this.canJump = canJump;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(floorController.position, boxDimensions);
    }
}
