using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{   
    [SerializeField] private float gravityScale = 0f;
    private Rigidbody2D rb;
    private int damage;

    private void Awake()
    {
       rb = GetComponent<Rigidbody2D>();
        
    }
    
    public void Launch(Vector2 direction, float speed, int damage)
    {
        this.damage = damage;
        rb.gravityScale = gravityScale;
        rb.linearVelocity = direction * speed;
        Destroy(gameObject, 5f);
    }
    private void OnTriggerEnter2D(Collider2D Collision)
    {
        IDamageable target = Collision.GetComponent<IDamageable>();
        if (target != null && target is not RangedEnemy) 
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
