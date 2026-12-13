using UnityEngine;

public class RangedEnemy : BaseEnemy
{
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private float projectileSpeed = 5f;

    protected override void Attack()
    {
        if (projectilePrefab == null || Player == null) return;

        Vector2 direction = ((Vector2)Player.position - AttackOrigin).normalized;

        EnemyProjectile projectile = Instantiate(projectilePrefab, AttackOrigin, Quaternion.identity);
        projectile.Launch(direction, projectileSpeed, Damage);
    }
}
