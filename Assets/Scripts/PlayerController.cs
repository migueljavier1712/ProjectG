using System;
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 8f;
    public float jumpForce = 5f;
    public float dashSpeed = 18f;
    public float dashDuration = 0.2f;
    public int maxDashes = 2;
    public float dashCooldown = 1.5f;

    private int currentDashes;
    private bool isDashOnCooldown;
    private Coroutine rechargeCoroutine;

    [Header("Ground Check")]
    public bool isGrounded;
    public float MoveInput;

    [Header("Combat")]
    public float AttackRadius;
    public float attackCooldown = 0.35f;
    private float nextAttackTime = 0f;

    [Header("Salud y Game Over")]
    public int maxHealth = 5;
    private int currentHealth;
    public GameOverManager gameOverManager;

    private Rigidbody2D rb;
    private float facingDirection = 1f;
    private bool isDashing;

    public static event Action OnHit;
    public static event Action<bool> OnGround;
    public static event Action<int> OnAttackPerformed;

    private void OnEnable()
    {
        InputManagerController.OnMove += Move;
        InputManagerController.OnJump += Jump;
        InputManagerController.OnAttack += HandleAttack1;
        InputManagerController.OnAttack2 += HandleAttack2;
        InputManagerController.OnDash += Dash;
    }

    private void OnDisable()
    {
        InputManagerController.OnMove -= Move;
        InputManagerController.OnJump -= Jump;
        InputManagerController.OnAttack -= HandleAttack1;
        InputManagerController.OnAttack2 -= HandleAttack2;
        InputManagerController.OnDash -= Dash;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        currentDashes = maxDashes;
    }

    private void Start()
    {
        if (PlayerPrefs.HasKey("CheckpointX") && PlayerPrefs.HasKey("CheckpointY"))
        {
            float x = PlayerPrefs.GetFloat("CheckpointX");
            float y = PlayerPrefs.GetFloat("CheckpointY");
            transform.position = new Vector2(x, y);
        }
    }

    private void FixedUpdate()
    {
        if (isDashing) return;
        rb.linearVelocity = new Vector2(MoveInput * speed, rb.linearVelocity.y);
    }

    private void Move(Vector2 input)
    {
        MoveInput = input.x;
        if (input.x != 0)
        {
            facingDirection = Mathf.Sign(input.x);
        }
    }

    private void Jump()
    {
        if (PauseManager.IsPaused || !isGrounded) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    private void Dash()
    {
        if (PauseManager.IsPaused || isDashing || isDashOnCooldown || currentDashes <= 0) return;

        currentDashes--;
        StartCoroutine(DashCoroutine());

        if (rechargeCoroutine != null)
        {
            StopCoroutine(rechargeCoroutine);
        }
        rechargeCoroutine = StartCoroutine(RechargeDashesCoroutine());
    }

    private IEnumerator DashCoroutine()
    {
        isDashing = true;
        rb.linearVelocity = new Vector2(facingDirection * dashSpeed, 0f);
        yield return new WaitForSeconds(dashDuration);
        isDashing = false;
    }

    private IEnumerator RechargeDashesCoroutine()
    {
        if (currentDashes <= 0)
        {
            isDashOnCooldown = true;
        }

        yield return new WaitForSeconds(dashCooldown);

        currentDashes = maxDashes;
        isDashOnCooldown = false;
    }

    private void HandleAttack1() => TryAttack(1);
    private void HandleAttack2() => TryAttack(2);

    private void TryAttack(int attackType)
    {
        if (PauseManager.IsPaused) return;
        if (Time.time < nextAttackTime) return;

        nextAttackTime = Time.time + attackCooldown;
        OnAttackPerformed?.Invoke(attackType);

        Collider2D[] Coll = Physics2D.OverlapCircleAll(transform.position, AttackRadius);

        foreach (Collider2D coll in Coll)
        {
            if (coll.gameObject.GetComponent<IDamageable>() != null)
            {
                coll.gameObject.GetComponent<IDamageable>().TakeDamage();
            }
        }
    }

    public void TakeDamage()
    {
        TakeDamage(1);
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        OnHit?.Invoke();
        Debug.Log("Vida restante del Player: " + currentHealth);

        if (currentHealth <= 0 && gameOverManager != null)
        {
            gameOverManager.ShowGameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<IDamageable>() != null)
        {
            OnHit?.Invoke();
        }
        ICollectable collectable = collision.GetComponent<ICollectable>();
        if (collectable != null)
        {
            collectable.Collect();
        }
        IInteractable interactable = collision.GetComponent<IInteractable>();
        if (interactable != null)
        {
            interactable.Interact();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            OnGround?.Invoke(true);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            OnGround?.Invoke(false);
        }
    }
}
