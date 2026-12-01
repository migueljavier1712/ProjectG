using UnityEngine;

public class BossController : BaseEnemy
{
    public float moveSpeed = 3f;
    public float rangedAttackRange = 7.5f;
    public float meleeAttackRange = 4.0f;
    public GameObject projectilePrefab;
    public Transform firePoint;

    protected override void HandleBehavior(float distanceToPlayer)
    {
        if (distanceToPlayer > detectionRange) return;

        float dir = Mathf.Sign(player.position.x - transform.position.x);
        FlipSprite(dir);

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
            transform.Translate(Vector2.right * dir * moveSpeed * Time.deltaTime);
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

        Projectile script = proj.GetComponent<Projectile>();
        if (script != null)
        {
            script.SetDirection((player.position - spawnPos).normalized);
        }
    }

    public override void TakeDamage()
    {
        health--;
        if (health <= 0) Destroy(gameObject, 0.3f);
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
