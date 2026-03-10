using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;

    [Header("Death & Respawn")]
    [SerializeField] private float deathHeight = -10f;           
    [SerializeField] private Transform spawnPoint;               

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private bool isGrounded = true;
    private Vector2 startPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        // Сохраняем стартовую позицию
        if (spawnPoint != null)
            startPosition = spawnPoint.position;
        else
            startPosition = transform.position;
    }

    private void Update()
    {
        // === ДВИЖЕНИЕ ===
        float horizontal = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(horizontal * moveSpeed, rb.velocity.y);

        // === ПОВОРОТ СПРАЙТА (flipX) ===
        if (horizontal != 0)
        {
            spriteRenderer.flipX = horizontal < 0;
        }

        // === ПРЫЖОК ===
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        // === АНИМАЦИИ ===
        animator.SetBool("isGrounded", isGrounded);
        animator.SetFloat("Speed", Mathf.Abs(horizontal * moveSpeed));   
        animator.SetFloat("VelocityY", rb.velocity.y);                   

        // === РЕСПАВН (падение в пропасть) ===
        if (transform.position.y < deathHeight)
        {
            Respawn();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }

    // ====================== TODO ======================
    public void UpgradeSpeed(float multiplier)
    {
        moveSpeed *= multiplier;
        Debug.Log($"Скорость увеличена! Новая = {moveSpeed}");
    }

    private void Respawn()
    {
        transform.position = startPosition;
        rb.velocity = Vector2.zero;
        Debug.Log("Игрок упал! Респавн...");
    }
}