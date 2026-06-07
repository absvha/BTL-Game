using UnityEngine;
using UnityEngine.UI;

public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected float moveSpeed = 2f;
    protected PlayerController player;
    private Rigidbody2D rb;
    private Collider2D col;
    [Header("Anti-clump")]
    [SerializeField] private float stopDistance = 0.2f;
    [SerializeField] private float separationRadius = 0.8f;
    [SerializeField] private float separationWeight = 1.5f;
    [Header("Wall Avoidance")]
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float castPadding = 0.05f;
    [SerializeField] private float avoidTurnAngle = 35f;
    [SerializeField] protected float maxHp = 50f;
    protected float currentHp;
    [SerializeField] private Image hpBar;

    [SerializeField] protected float enterDamage = 1f;
    [SerializeField] protected float stayDamage = 0.01f;
    
    [SerializeField] private float hitCooldown = 1f;
    private float nextHitTime;

    // THÊM: Biến kiểm tra quái đã chết chưa để ngừng mọi logic hành vi
    protected bool isDead = false; 

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        player = FindAnyObjectByType<PlayerController>();
        currentHp = maxHp;
        UpdateHpBar();

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
    }

    protected virtual void Update()
    {
        if (isDead) return; // THÊM: Chết rồi thì không lật mặt nữa
        FlipEnemy();
    }

    protected virtual void FixedUpdate()
    {
        if (isDead) return; // THÊM: Chết rồi thì đứng im
        MoveToPlayer();
    }

    protected void MoveToPlayer()
    {
        if (player != null && rb != null)
        {
            Vector2 currentPos = rb.position;
            Vector2 playerPos = player.transform.position;
            Vector2 toPlayer = playerPos - currentPos;

            if (toPlayer.sqrMagnitude <= stopDistance * stopDistance)
            {
                return;
            }

            Vector2 chaseDir = toPlayer.normalized;
            Vector2 separationDir = GetSeparationDirection();
            Vector2 desiredDir = (chaseDir + separationDir * separationWeight).normalized;
            Vector2 moveDir = GetDirectionAvoidingWall(currentPos, desiredDir);

            if (moveDir == Vector2.zero)
                return;

            Vector2 nextPos = currentPos + moveDir * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(nextPos);
        }
    }
    
    private Vector2 GetSeparationDirection()
    {
        Collider2D[] neighbors = Physics2D.OverlapCircleAll(transform.position, separationRadius);
        Vector2 separation = Vector2.zero;
        int count = 0;

        foreach (Collider2D col in neighbors)
        {
            Enemy otherEnemy = col.GetComponent<Enemy>();
            if (otherEnemy == null || otherEnemy == this)
                continue;

            Vector2 away = (Vector2)transform.position - (Vector2)otherEnemy.transform.position;
            float dist = away.magnitude;
            if (dist < 0.001f)
                continue;

            separation += away / (dist * dist);
            count++;
        }

        if (count == 0)
            return Vector2.zero;

        return separation.normalized;
    }

    private Vector2 GetDirectionAvoidingWall(Vector2 fromPos, Vector2 desiredDir)
    {
        if (desiredDir == Vector2.zero)
            return Vector2.zero;

        if (!IsBlocked(fromPos, desiredDir))
            return desiredDir;

        Vector2 left = Rotate(desiredDir, avoidTurnAngle);
        if (!IsBlocked(fromPos, left))
            return left.normalized;

        Vector2 right = Rotate(desiredDir, -avoidTurnAngle);
        if (!IsBlocked(fromPos, right))
            return right.normalized;

        Vector2 leftWide = Rotate(desiredDir, avoidTurnAngle * 2f);
        if (!IsBlocked(fromPos, leftWide))
            return leftWide.normalized;

        Vector2 rightWide = Rotate(desiredDir, -avoidTurnAngle * 2f);
        if (!IsBlocked(fromPos, rightWide))
            return rightWide.normalized;

        return Vector2.zero;
    }

    private bool IsBlocked(Vector2 fromPos, Vector2 dir)
    {
        if (col == null)
            return false;

        float castDistance = moveSpeed * Time.fixedDeltaTime + castPadding;
        RaycastHit2D hit = Physics2D.CircleCast(fromPos, GetCastRadius(), dir, castDistance, obstacleMask);
        return hit.collider != null && hit.collider != col;
    }

    private float GetCastRadius()
    {
        if (col is CircleCollider2D circle)
        {
            return circle.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y) * 0.9f;
        }

        if (col is CapsuleCollider2D capsule)
        {
            return Mathf.Min(capsule.size.x * transform.lossyScale.x, capsule.size.y * transform.lossyScale.y) * 0.45f;
        }

        Bounds b = col.bounds;
        return Mathf.Min(b.extents.x, b.extents.y) * 0.9f;
    }

    private static Vector2 Rotate(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
    }

    protected void FlipEnemy()
    {
        if (player != null)
        {
            transform.localScale = new Vector3(player.transform.position.x < transform.position.x ? -1 : 1, 1, 1);
        }
    }

    public virtual void TakeDamage(float damage)
    {
        if (isDead) return; // Không nhận thêm sát thương nếu đã chết

        currentHp -= damage;
        currentHp = Mathf.Max(currentHp, 0);
        UpdateHpBar();
        if (currentHp <= 0)
        {
            Die();
        }
    }

    // SỬA: Đổi thành `protected virtual void Die()` để lớp con PinkMonste có thể override ghi đè lại hành vi chết
    protected virtual void Die()
    {
        Destroy(gameObject);
    }

    protected void UpdateHpBar()
    {
        if (hpBar != null)
        {
            hpBar.fillAmount = currentHp / maxHp;
        }
    }
}