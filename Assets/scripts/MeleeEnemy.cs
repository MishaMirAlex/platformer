using UnityEngine;

public class MeleeEnemy : BaseEnemy
{
    protected override void Attack()
    {
        Collider2D hit = Physics2D.OverlapCircle(AttackOrigin, AttackRange, PlayerLayer);
        if (hit == null) return;

        IDamageable target = hit.GetComponent<IDamageable>();
        
        if (target != null)
        {
            target.TakeDamage(Damage);
        }
    }
}
