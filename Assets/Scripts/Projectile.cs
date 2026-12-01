using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 8f;
    public float lifeTime = 3f;

    private Vector2 moveDirection;

    public void SetDirection(Vector2 dir)
    {
        moveDirection = dir.normalized;

        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    [Header("Configuración ScriptableObject")]
    public ProjectileStatsSO stats;

    private void Start()
    {
        float life = (stats != null) ? stats.lifeTime : lifeTime;
        Destroy(gameObject, life);
    }

    private void Update()
    {
        float currentSpeed = (stats != null) ? stats.speed : speed;
        transform.Translate(moveDirection * currentSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage();
            }
            Destroy(gameObject);
        }

        else if (collision.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
