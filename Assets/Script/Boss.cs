using UnityEngine;
using System.Collections;

public class Boss : Enemy
{
    [Header("Damage Detection (independent of collision matrix)")]
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float damageRadius = 0.6f;

    [Header("Pink Monster AI Settings")]
    [SerializeField] private float detectionRadius = 4.0f;    // Bán kính vùng phát hiện Player
    [SerializeField] private float attackOffset = 0.7f;       // Khoảng cách từ tâm quái ra đến răng quái

    private Animator animator;
    private bool playerDetected = false;
    private bool wasTouchingPlayer;
    public GameObject coinPrefab; // Kéo Prefab viên xu vào đây
    public Transform spawnPoint;

    protected override void Start()
    {
        base.Start();
        animator = GetComponent<Animator>();
    }

    protected override void Update()
    {
        if (isDead) return;

        // Tự xử lý lật mặt ở lớp con, không gọi base.Update() nữa
        FlipEnemy();
        CheckDetectionRange();
    }

    protected override void FixedUpdate()
    {
        if (isDead) return;

        if (player == null)
            player = FindAnyObjectByType<PlayerController>();

        if (player != null)
        {
            // 1. Tính khoảng cách thực tế từ CÁI ĐẦU của Boss tới Player
            float facingDirection = transform.localScale.x; 
            Vector2 attackPosition = (Vector2)transform.position + new Vector2(attackOffset * facingDirection, 0f);
            float distanceToPlayer = Vector2.Distance(attackPosition, player.transform.position);

            // 2. Nếu Player lọt vào tầm răng (khoảng cách nhỏ hơn hoặc bằng bán kính damage)
            if (distanceToPlayer <= damageRadius)
            {
                // ÉP BUỘC: Đứng im tại chỗ và thực hiện cắn
                ExecuteAttack();
            }
            // 3. Nếu chưa chạm tới Player nhưng đã phát hiện ra Player thì mới đuổi theo
            else if (playerDetected)
            {
                UpdateAnimationStates(walk: true, attack: false);
                base.FixedUpdate(); // Gọi hàm di chuyển MoveToPlayer() từ lớp cha Enemy
                wasTouchingPlayer = false; // Reset trạng thái chạm
            }
        }
    }

    private void CheckDetectionRange()
    {
        if (playerDetected) return; 

        Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRadius, playerLayer);
        if (hit != null)
        {
            TriggerChase();
        }
    }

    private void TriggerChase()
    {
        if (!playerDetected)
        {
            playerDetected = true;
            UpdateAnimationStates(walk: true, attack: false);
        }
    }

    // Hàm xử lý riêng biệt cho hành động CẮN
    private void ExecuteAttack()
    {
        // Bật hoạt ảnh cắn, tắt hoạt ảnh đi bộ
        UpdateAnimationStates(walk: false, attack: true);

        // Gây sát thương lên Player
        if (player != null)
        {
            if (!wasTouchingPlayer)
            {
                player.TakeDamage(enterDamage); // Sát thương phát đầu tiên
                wasTouchingPlayer = true;
            }
            
            // Sát thương duy trì (cắn liên tục khi áp sát)
            player.TakeDamage(stayDamage * Time.fixedDeltaTime);
        }
    }

    // SỬA LỖI QUAY MẶT: Đồng bộ hoàn hảo với Sprite quay sang bên trái mặc định
    protected new void FlipEnemy()
    {
        if (player != null)
        {
            // Nếu Player nằm bên trái Boss -> Scale X = 1 (Giữ nguyên hướng sprite gốc quay sang trái)
            // Nếu Player nằm bên phải Boss -> Scale X = -1 (Lật ảnh sang phải)
            float scaleX = player.transform.position.x < transform.position.x ? 1f : -1f;
            transform.localScale = new Vector3(scaleX, 1f, 1f);
        }
    }

    private void UpdateAnimationStates(bool walk, bool attack)
    {
        if (animator == null) return;
        
        animator.SetBool("isWalk", walk);
        animator.SetBool("isAttack", attack);
    }

    public override void TakeDamage(float damage)
    {
        if (isDead) return;

        TriggerChase();
        base.TakeDamage(damage); 
    }

    protected override void Die()
    {
        isDead = true; 
        
        if (animator != null) 
        {
            animator.SetBool("isWalk", false);
            animator.SetBool("isAttack", false);
            animator.SetTrigger("die");
        }

        // Spawn viên xu sau khi chết
        if (coinPrefab != null)
        {
            Instantiate(coinPrefab, spawnPoint.position, Quaternion.identity);
        }

        Collider2D col = GetComponent<Collider2D>();
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (col != null) col.enabled = false;
        if (rb != null) rb.simulated = false;

        StartCoroutine(DeathAndFadeRoutine());
    }

    private IEnumerator DeathAndFadeRoutine()
    {
        yield return new WaitForSeconds(1.0f); 

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null)
        {
            Color originalColor = sprite.color;
            float duration = 0.5f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
                sprite.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
                yield return null;
            }
        }

        base.Die(); 
    }

    private void OnDrawGizmosSelected()
    {
        float facingDirection = transform.localScale.x;
        Vector2 attackPosition = (Vector2)transform.position + new Vector2(attackOffset * facingDirection, 0f);

        // Vòng tròn đỏ: Tầm cắn thực tế (di chuyển theo đầu quái)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPosition, damageRadius);

        // Vòng tròn vàng: Tầm phát hiện
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}