using UnityEngine;
using System.Collections;

public class PinkMonste : Enemy
{
    [Header("Damage Detection (independent of collision matrix)")]
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float damageRadius = 0.6f;
    [SerializeField] float damagePerSecond = 0.5f;

    [Header("Pink Monster AI Settings")]
    [SerializeField] private float detectionRadius = 4.0f;    // Bán kính vùng phát hiện Player
    [SerializeField] private float climbCheckInterval = 3.0f; // Thời gian giãn cách đổi trạng thái Idle/Climb

    private Animator animator;
    private bool playerDetected = false;
    private bool isClimbing = false;
    //private bool isDead = false; // Cờ kiểm tra quái đã chết hẳn chưa
    private bool wasTouchingPlayer;

    public GameObject coinPrefab; // Kéo Prefab viên xu vào đây
    public Transform spawnPoint;

    protected override void Start()
    {
        base.Start();
        animator = GetComponent<Animator>();

        // Chạy vòng lặp đổi trạng thái Idle/Climb ngẫu nhiên khi chưa phát hiện Player
        StartCoroutine(RandomBehaviorRoutine());
    }

    protected override void Update()
    {
        if (isDead) return;

        base.Update();
        CheckDetectionRange();
    }

    protected override void FixedUpdate()
    {
        if (isDead) return;

        if (player == null)
            player = FindAnyObjectByType<PlayerController>();

        // CHỈ khi đã phát hiện Player (hoặc bị bắn trúng), mới cho phép chạy hàm di chuyển của lớp cha
        if (playerDetected && player != null)
        {
            base.FixedUpdate(); // Gọi MoveToPlayer() từ lớp cha Enemy để đuổi theo
        }
        
        CheckAndDamagePlayer();
    }

    // Cơ chế quét vùng phát hiện Player tự động
    private void CheckDetectionRange()
    {
        if (playerDetected) return; // Nếu đã phát hiện hoặc bị bắn trúng rồi thì không cần quét nữa

        Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRadius, playerLayer);
        if (hit != null)
        {
            TriggerChase();
        }
    }

    // Hàm kích hoạt trạng thái đuổi theo
    private void TriggerChase()
    {
        if (!playerDetected)
        {
            playerDetected = true;
            if (animator != null) animator.SetBool("isPlayerDetected", true);
            
            // Ngừng leo trèo để tập trung chạy
            isClimbing = false;
            if (animator != null) animator.SetBool("isClimbing", false);
        }
    }

    // Vòng lặp đổi hành vi đứng im / leo trèo khi bình thường
    private IEnumerator RandomBehaviorRoutine()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(climbCheckInterval);

            if (!playerDetected && animator != null)
            {
                isClimbing = Random.value > 0.5f;
                animator.SetBool("isClimbing", isClimbing);
            }
        }
    }

    private void CheckAndDamagePlayer()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, damageRadius, playerLayer);
        if (hit == null)
        {
            wasTouchingPlayer = false; // Reset khi player đi ra xa
            return;
        }

        PlayerController pc = hit.GetComponentInParent<PlayerController>();
        if (pc == null) return;

        if (!wasTouchingPlayer)
            pc.TakeDamage(enterDamage);

        pc.TakeDamage(stayDamage * Time.fixedDeltaTime);

        wasTouchingPlayer = true;
    }

    // GHI ĐÈ HÀM NHẬN SÁT THƯƠNG: Giúp quái dù đang Idle/Climb, hễ trúng đạn là lập tức đuổi theo Player
    public override void TakeDamage(float damage)
    {
        if (isDead) return;

        // YÊU CẦU CỦA BẠN: Nếu bị bắn trúng mà chưa chết -> Lập tức bật chế độ đuổi theo
        TriggerChase();

        // Gọi logic trừ máu mặc định của lớp cha Enemy
        base.TakeDamage(damage); 
    }

    // GHI ĐÈ HÀM CHẾT: Chạy animation rồi biến mất, không phá vỡ logic cũ
    protected override void Die()
    {
        isDead = true; 
        
        if (animator != null) animator.SetTrigger("die");

        // Tắt vật lý và va chạm để quái đứng im tại chỗ diễn hoạt cảnh chết, không đụng trúng Player nữa
        Collider2D col = GetComponent<Collider2D>();
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (col != null) col.enabled = false;
        if (rb != null) rb.simulated = false;

        // Chạy Coroutine làm mờ và biến mất hoàn toàn
        StartCoroutine(DeathAndFadeRoutine());

        // Spawn viên xu sau khi chết
        if (coinPrefab != null)
        {
            Instantiate(coinPrefab, spawnPoint.position, Quaternion.identity);
        }
    }

    private IEnumerator DeathAndFadeRoutine()
    {
        yield return new WaitForSeconds(1.0f); // Cho animation Death chạy 1 giây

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

        // Gọi hàm hủy thực sự của lớp cha sau khi đã mờ hẳn
        base.Die(); 
    }

    private void OnDrawGizmosSelected()
    {
        // Vòng tròn đỏ gây sát thương cận chiến 
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, damageRadius);

        // Vòng tròn vàng biểu thị vùng border tự động phát hiện player
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}