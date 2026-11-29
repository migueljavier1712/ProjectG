using UnityEngine;

public class EnemyMovement : MonoBehaviour, IDamageable
{
    [Header("Tipo de Enemigo")]
    public bool isFlying = false; 
    public bool isRanged = false;

    [Header("Ataque a Distancia (Avispa)")]
    public GameObject projectilePrefab;
    public Transform firePoint;       

    [Header("Estadísticas y Vida")]
    public int health = 2;

    [Header("Patrulla")]
    public float patrolSpeed = 2f;
    public float patrolDistance = 3f;

    [Header("Detección y Persecución")]
    public float chaseSpeed = 4f;
    public float detectionRange = 5f;
    public float attackRange = 4f; 

    [Header("Ataque")]
    public float attackCooldown = 2f;
    private float nextAttackTime = 0f;

    private Transform player;
    private PlayerController playerController;
    private Vector2 startPosition;
    private int direction = 1;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private void Start()
    {
        startPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerController = playerObj.GetComponent<PlayerController>();
        }
    }

    private void Update()
    {
        if (player == null)
        {
            Patrol();
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            ChaseAndAttack(distanceToPlayer);
        }
        else
        {
            Patrol();
        }
    }

    private void Patrol()
    {
        transform.Translate(Vector2.right * direction * patrolSpeed * Time.deltaTime);

        if (transform.position.x >= startPosition.x + patrolDistance)
        {
            direction = -1;
        }
        else if (transform.position.x <= startPosition.x - patrolDistance)
        {
            direction = 1;
        }

        FlipSprite(direction);
    }

    private void ChaseAndAttack(float distanceToPlayer)
    {
        float directionToPlayer = Mathf.Sign(player.position.x - transform.position.x);
        FlipSprite(directionToPlayer);

        if (distanceToPlayer > attackRange)
        {
            if (isFlying)
            {
                transform.position = Vector2.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
            }
            else
            {
                transform.Translate(Vector2.right * directionToPlayer * chaseSpeed * Time.deltaTime);
            }
        }
        else
        {
            if (Time.time >= nextAttackTime)
            {
                AttackPlayer();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }

    private void AttackPlayer()
    {
        if (animator != null)
        {
            animator.SetTrigger("OnAttack");
        }

        if (!isRanged && playerController != null)
        {
            playerController.TakeDamage();
        }
    }

    public void ShootProjectile()
    {
        if (projectilePrefab == null || player == null) return;

        Vector3 spawnPos = (firePoint != null) ? firePoint.position : transform.position;
        GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);

        Vector2 dirToPlayer = (player.position - spawnPos).normalized;

        Projectile projectileScript = proj.GetComponent<Projectile>();
        if (projectileScript != null)
        {
            projectileScript.SetDirection(dirToPlayer);
        }
    }

    public void TakeDamage()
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

    private void FlipSprite(float dir)
    {
        if (spriteRenderer == null) return;
        spriteRenderer.flipX = (dir < 0);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}

