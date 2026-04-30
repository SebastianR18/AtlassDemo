using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float speed = 5f;
    [SerializeField] float jumpForce = 12f;
    
    [Header("Detection Settings")]
    [SerializeField] LayerMask groundLayer; // Selecciona "Ground" en el Inspector
    [SerializeField] Transform groundCheck; // Crea un objeto vacío a los pies del jugador
    [SerializeField] float checkRadius = 0.2f;

    [Header("Input References")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference jump;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 moveDirection;
    private bool jumpRequested;
    private bool isFacingRight = true;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        moveDirection = move.action.ReadValue<Vector2>();

        // Chequeo de suelo mediante un pequeño círculo invisible
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        if (jump.action.WasPressedThisFrame() && isGrounded) 
            jumpRequested = true;

        if (moveDirection.x > 0 && !isFacingRight) Flip();
        else if (moveDirection.x < -0.1f && isFacingRight) Flip();
    }

private void FixedUpdate()
{
    // 1. OBTENER VELOCIDAD OBJETIVO
    float targetSpeed = moveDirection.x * speed;

    // 2. CALCULAR DIFERENCIA (¿Qué tan rápido vamos vs qué tan rápido queremos ir?)
    float speedDif = targetSpeed - rb.linearVelocity.x;

    // 3. ACELERACIÓN DINÁMICA
    // Usamos un valor alto para que se sienta instantáneo al caminar, 
    // pero permitimos que el retroceso gane por un momento.
    float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? 10f : 5f; 

    // 4. APLICAR LA FUERZA
    // Multiplicamos por la masa para que el empuje sea consistente
    float movement = speedDif * accelRate;
    rb.AddForce(Vector2.right * movement, ForceMode2D.Force);

    // 5. SALTO (Mantenemos tu lógica original)
    if (jumpRequested)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0); 
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        jumpRequested = false;
    }

    ActualizarAnimaciones();
}


    [Header("Visual References")]
    [SerializeField] private Transform characterVisuals; // Arrastra aquí a "AdiraMain" desde la Jerarquía

    // ... resto del script ...

    private void Flip()
    {
        isFacingRight = !isFacingRight;

        // YA NO GIRAMOS AL PADRE (transform).
        // GIRAMOS SOLO AL HIJO QUE TIENE EL GRÁFICO (characterVisuals).
        
        Vector3 scaler = characterVisuals.localScale;
        scaler.x *= -1;
        characterVisuals.localScale = scaler;

        // Como HandAnchor es hijo de characterVisuals, 
        // se moverá "a la otra mano" automáticamente.
    }
    private void ActualizarAnimaciones()
    {
        if (animator == null) return;

        bool isMoving = Mathf.Abs(moveDirection.x) > 0.1f;
        
        animator.SetBool("isWalking", isMoving);
        animator.SetBool("isIdle", !isMoving);
        
        // Ahora isJump es más preciso porque sabe si NO está en el suelo
        animator.SetBool("isJump", !isGrounded);
    }

    // Para ver el radio del check en el editor (útil para ajustar)
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
    }
}