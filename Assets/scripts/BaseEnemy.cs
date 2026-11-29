using UnityEngine;

[requireComponent(typeof(Rigidbody2D))]
public abstract class BaseEnemy : MonoBehaviour
{

    [SerializeField] private Transform Player;
    [SerializeField] private LayerMask PlayerLayer;
    [SerializeField] private LayerMask visionBlockerMask;
    [SerializeField] private Transform eyePoint;
    
    [SerializeField] private Transform patrolPoinnt1;
    [SerializeField] private Transform patrolPoinnt2;
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float arrivalDistance = 0.1f;

    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private int damage = 10f;
    [SerializeField] private transform attrackPoint;


    [SerializeField] private int maxHealth = 100;

    private int current Health

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private Vector3 currentPatrolTarget;

    private bool isAttacking;
    private float nextAttackTime;

    protected Transform Player => player;
    protected Vector2 AttackOrigin => attackPoint != ? attackPoint.position : transform.position;
    
    protected LayerMask PlayerLayer => playerLayer

    protected int Damage => damage

    protected float AttackRange => attackRange

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>()
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }
    }

    currentHealth = maxHealth;
    currentPatrolTarget = patrolPoinnt1.position;

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        bool canSeePlayer = CanSeePlayer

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

        RaycastHit2d RaycastHit2d = Physics2D.linecast(origin,player.position, visionBlockerMask)

        return hit,colayder == null
    }
}

