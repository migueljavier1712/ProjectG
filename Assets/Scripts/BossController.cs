using UnityEngine;

public class BossController : MonoBehaviour, IDamageable
{
    [Header("Estadísticas del Jefe")]
    public int health = 15;
    public float moveSpeed = 3f;

    [Header("Distancias de Combate")]
    public float detectionRange = 12f; 
    public float rangedAttackRange = 6f; 
    public float meleeAttackRange = 2.2f;

    [Header("Ataque 2 (Viscosidad a distancia)")]
    public GameObject projectilePrefab;  
    public Transform firePoint;         

    [Header("Tiempos entre ataques")]
    public float attackCooldown = 2.2f;
    private float nextAttackTime = 0f;

    private Transform player;
    private PlayerController playerController;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private void Start()
    {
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
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            float directionToPlayer = Mathf.Sign(player.position.x - transform.position.x);
            FlipSprite(directionToPlayer);

            if (distanceToPlayer <= meleeAttackRange)
            {
                TryAttack(1);
            }
 
            else if (distanceToPlayer <= rangedAttackRange)
            {
                TryAttack(2);
            }

            else
            {
                transform.Translate(Vector2.right * directionToPlayer * moveSpeed * Time.deltaTime);
            }
        }
    }

    private void TryAttack(int attackType)
    {
        if (Time.time < nextAttackTime) return;

        if (attackType == 1)
        {
            if (animator != null) animator.SetTrigger("OnAttack1");
            if (playerController != null) playerController.TakeDamage();
        }
        else if (attackType == 2)
        {
            if (animator != null) animator.SetTrigger("OnAttack2");
        }

        nextAttackTime = Time.time + attackCooldown;
    }

    public void ShootViscosidad()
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
        Debug.Log("Vida del Boss: " + health);

        if (health <= 0)
        {
            Destroy(gameObject, 0.3f);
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

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, rangedAttackRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, meleeAttackRange);
    }
}

