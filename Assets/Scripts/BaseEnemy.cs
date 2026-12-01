using UnityEngine;

public abstract class BaseEnemy : MonoBehaviour, IDamageable
{
    public int health = 3;
    public float detectionRange = 5f;
    public float attackCooldown = 1.5f;

    protected float nextAttackTime = 0f;
    protected Transform player;
    protected PlayerController playerController;
    protected SpriteRenderer spriteRenderer;
    protected Animator animator;

    [Header("Configuración ScriptableObject")]
    public EnemyStatsSO stats;

    protected virtual void Start()
    {
        if (stats != null)
        {
            health = stats.maxHealth;
            detectionRange = stats.detectionRange;
            attackCooldown = stats.attackCooldown;
        }

        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerController = playerObj.GetComponent<PlayerController>();
        }
    }


    protected virtual void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        HandleBehavior(distanceToPlayer);
    }

    protected abstract void HandleBehavior(float distanceToPlayer);

    public virtual void TakeDamage()
    {
        health--;

        if (animator != null)
        {
            animator.SetTrigger("OnHit");
        }

        if (health <= 0)
        {
            Destroy(gameObject, 0.25f);
        }
    }

    protected void FlipSprite(float dir)
    {
        if (spriteRenderer == null) return;
        spriteRenderer.flipX = (dir < 0);
    }
}
