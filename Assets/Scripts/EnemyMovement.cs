using UnityEngine;

public class EnemyMovement : BaseEnemy
{
    [Header("Tipo de Enemigo")]
    public bool isFlying = false;
    public bool isRanged = false;

    [Header("Ataque a Distancia (Avispa)")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Recompensa")]
    public GameObject coinPrefab;

    [Header("Patrulla")]
    public float patrolSpeed = 2f;
    public float patrolDistance = 3f;

    [Header("Persecución y Rango de Ataque")]
    public float chaseSpeed = 4f;
    public float attackRange = 4f;

    private Vector2 startPosition;
    private int direction = 1;

    protected override void Start()
    {
        base.Start();
        startPosition = transform.position;
    }

    protected override void Update()
    {
        if (player == null)
        {
            Patrol();
            return;
        }
        base.Update();
    }


    protected override void HandleBehavior(float distanceToPlayer)
    {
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

    public override void TakeDamage()
    {
        health--;

        if (animator != null)
        {
            animator.SetTrigger("OnHit");
        }

        if (health <= 0)
        {
            if (coinPrefab != null)
            {
                Instantiate(coinPrefab, transform.position, Quaternion.identity);
            }
            Destroy(gameObject, 0.25f);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}

