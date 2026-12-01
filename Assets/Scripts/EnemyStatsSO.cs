using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyStats", menuName = "Game Data/Enemy Stats")]
public class EnemyStatsSO : ScriptableObject
{
    [Header("Estadísticas Base")]
    public int maxHealth = 3;
    public float detectionRange = 5f;
    public float attackCooldown = 1.5f;

    [Header("Velocidades")]
    public float moveSpeed = 3f;
}
