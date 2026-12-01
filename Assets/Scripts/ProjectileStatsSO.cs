using UnityEngine;

[CreateAssetMenu(fileName = "NewProjectileStats", menuName = "Game Data/Projectile Stats")]
public class ProjectileStatsSO : ScriptableObject
{
    public float speed = 8f;
    public float lifeTime = 3f;
}
