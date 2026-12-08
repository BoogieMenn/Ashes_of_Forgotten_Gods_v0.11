using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Настройки движения")]
    public float moveSpeed = 5f;
    public float climbSpeed = 3f;
    public float gravityScale = 3f;

    [Header("Список лестниц")]
    public Collider2D[] ladders;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private float horizontalInput;
    private float verticalInput;
    private bool isClimbing = false;
    private bool isOnLadder = false;
    private float ladderCenterX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        horizontalInput = input.x;
        verticalInput = input.y;
    }

    void Update()
    {
        // --- ЛОГИКА ЛЕСТНИЦЫ ---
        if (isOnLadder)
        {
            // 1. Начинаем лезть по W/S
            if (Mathf.Abs(verticalInput) > 0.1f)
            {
                isClimbing = true;
            }
            // 2. Автоматическое хватание при падении
            else if (rb.linearVelocity.y < -0.1f && !isClimbing)
            {
                isClimbing = true;
            }

            // 3. ВЫХОД С ЛЕСТНИЦЫ ВБОК (самое важное!)
            // Если мы лезем, но нажимаем вбок (и не жмем вверх/вниз),
            // мы отпускаем лестницу, чтобы можно было сойти на пол.
            if (isClimbing && Mathf.Abs(horizontalInput) > 0.1f && Mathf.Abs(verticalInput) < 0.1f)
            {
                isClimbing = false;
                rb.gravityScale = gravityScale;
            }
        }
        else
        {
            isClimbing = false;
        }

        // --- ПОВОРОТ ПЕРСОНАЖА ---
        if (isClimbing)
        {
            spriteRenderer.flipX = false;
        }
        else
        {
            if (horizontalInput > 0.1f) spriteRenderer.flipX = false;
            else if (horizontalInput < -0.1f) spriteRenderer.flipX = true;
        }

        // --- АНИМАЦИИ ---
        if (anim != null)
        {
            if (isClimbing)
            {
                anim.SetFloat("Speed", 0f);
                anim.SetFloat("ClimbDir", verticalInput);

                if (Mathf.Abs(verticalInput) < 0.1f)
                    anim.speed = 0f;
                else
                    anim.speed = 1f;
            }
            else
            {
                anim.speed = 1f;
                anim.SetFloat("Speed", Mathf.Abs(horizontalInput));
            }
            anim.SetBool("IsClimbing", isClimbing);
        }
    }

    void FixedUpdate()
    {
        if (isClimbing)
        {
            rb.gravityScale = 0f;

            // Двигаемся строго по центру лестницы только если мы на ней
            float newX = Mathf.MoveTowards(rb.position.x, ladderCenterX, moveSpeed * Time.fixedDeltaTime);
            float newY = rb.position.y + (verticalInput * climbSpeed * Time.fixedDeltaTime);

            rb.MovePosition(new Vector2(newX, newY));
        }
        else
        {
            // Если мы не на лестнице, мы можем свободно двигаться по X и падать по Y
            rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
            rb.gravityScale = gravityScale;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        foreach (Collider2D ladder in ladders)
        {
            if (collision == ladder)
            {
                isOnLadder = true;
                ladderCenterX = ladder.bounds.center.x;
                break;
            }
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        foreach (Collider2D ladder in ladders)
        {
            if (collision == ladder)
            {
                isOnLadder = false;
                isClimbing = false;
                rb.gravityScale = gravityScale;
                anim.speed = 1f;
                break;
            }
        }
    }
}