using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class BaseEnemy : MonoBehaviour, IDamageable
{

    [SerializeField] private Transform player;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private LayerMask visionBlockerMask;
    [SerializeField] private Transform eyePoint;
    
    [SerializeField] private Transform patrolPoinnt1;
    [SerializeField] private Transform patrolPoinnt2;
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float arrivalDistance = 0.1f;

    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private int damage = 10;
    [SerializeField] private Transform attackPoint;


    [SerializeField] private int maxHealth = 100;

    private int currentHealth;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private Vector3 currentPatrolTarget;

    private bool isAttacking;
    private float nextAttackTime;

    protected Transform Player => player;
    protected Vector2 AttackOrigin => attackPoint != null ? attackPoint.position : transform.position;
    
    protected LayerMask PlayerLayer => playerLayer;

    protected int Damage => damage;

    protected float AttackRange => attackRange;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }
        currentHealth = maxHealth;
        currentPatrolTarget = patrolPoinnt1.position;

    }
    

    

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        bool canSeePlayer = CanSeePlayer();

        float distanceToPlyaer = Vector2.Distance(AttackOrigin, player.position);

        isAttacking = canSeePlayer && distanceToPlyaer <= attackRange;

        if (isAttacking && Time.time >= nextAttackTime) {
            Attack();
            nextAttackTime = Time.time + attackCooldown;
        }
        

    }

    private void FixedUpdate(){
        if (isAttacking) {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        } else {
            Patrol();
        }
    }

    private bool CanSeePlayer() {
        Vector2 origin = eyePoint != null ? eyePoint.position : transform.position;
        float distanceToPlayer = Vector2.Distance(origin, player.position);
        
        if (distanceToPlayer > detectionRange) {
            return false;
        }

        RaycastHit2D hit = Physics2D.Linecast(origin,player.position, visionBlockerMask);

        return hit.collider == null;
    }

    private void Patrol()
    {
        if (patrolPoinnt1 == null || patrolPoinnt2 == null) return;

        float direction = Mathf.Sign(currentPatrolTarget.x - transform.position.x);

        if (Mathf.Abs(currentPatrolTarget.x - transform.position.x) <= arrivalDistance)
        {
            currentPatrolTarget =
                currentPatrolTarget == patrolPoinnt1.position
                ? patrolPoinnt2.position
                : patrolPoinnt1.position;
            direction = Mathf.Sign(currentPatrolTarget.x - transform.position.x);

        }
        rb.linearVelocity = new Vector2(direction * patrolSpeed, rb.linearVelocity.y);

        if (spriteRenderer != null && direction != 0)
        {
            spriteRenderer.flipX = direction < 0;
        }
    }

    protected abstract void Attack();

    private void OnDrawGizmosSelected()     
    {         
        Vector3 origin = eyePoint != null             
        ? eyePoint.position             
        : transform.position;          
        Gizmos.color = Color.yellow;         
        Gizmos.DrawWireSphere(origin, detectionRange);           
        Gizmos.color = Color.red;         
        Gizmos.DrawWireSphere(AttackOrigin, attackRange);           
        if (patrolPoinnt1 != null && patrolPoinnt2 != null)         
        {             
            Gizmos.color = Color.green;              
            Gizmos.DrawLine(patrolPoinnt1.position,patrolPoinnt2.position);              
            Gizmos.DrawSphere(patrolPoinnt1.position, 0.08f);             
            Gizmos.DrawSphere(patrolPoinnt2.position, 0.08f);         
        }     
    }

    public void TakeDamage(int damage){
        if (currentHealth == 0) return;
        
            currentHealth = currentHealth - damage;
            if (currentHealth <= 0){
                currentHealth = 0;
                Die();
        }
        
    }

    private void Die(){
        Debug.Log("Enemy Died");
        Destroy(gameObject);
    }    
}

