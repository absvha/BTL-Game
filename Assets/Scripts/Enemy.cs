using UnityEngine;
using UnityEngine.UI;

public abstract class Enemy : MonoBehaviour
{
    [Header("Base Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] protected float stopDistance = 0.8f; // Cấu hình khoảng cách cho quái tầm xa

    [Header("Base Combat")]
    [SerializeField] protected float attackDamage = 10f;
    [SerializeField] public float attackCooldown = 1.5f;
    protected float nextAttackTime = 0f;

    [Header("Base Stats & UI")]
    [SerializeField] protected float maxHp = 50f;
    protected float currentHp;
    [SerializeField] protected Image hpBar;

    [Header("Detection")]
    [SerializeField] private float detectionRange = 5f; // Bán kính vòng tròn tầm nhìn
    [SerializeField] private LayerMask playerLayer;     // Layer kiểm tra xem có phải Player không

    [Header("Loot Settings")] 
    [SerializeField] private GameObject goldPrefab; // Kéo Prefab vàng vào đây
  

    protected Transform playerTransform;
    protected PlayerController playerController;
    protected Collider2D playerCollider; // Collider của Player để các lớp con lấy dữ liệu

    protected Rigidbody2D rb;
    protected Collider2D col; // Collider của chính con quái này
    private Animator anim;
    protected bool isDead = false;

    public bool IsDead => isDead;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        col = GetComponent<Collider2D>();
        currentHp = maxHp;
        UpdateHpBar();

        PlayerController p = FindAnyObjectByType<PlayerController>();
        if (p != null)
        {
            playerTransform = p.transform;
            playerController = p;
            playerCollider = p.GetComponent<Collider2D>();
        }

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    protected virtual void FixedUpdate()
    {
        if (isDead || playerTransform == null || rb == null) return;

        HandleBehavior();
        FlipTowardsPlayer();
    }

    // Hàm kiểm tra xem Player có lọt vào tầm nhìn của quái hay không
    private bool IsPlayerInDetectionRange()
    {
        if (playerTransform == null) return false;

        // Quét một vùng tròn vật lý xung quanh tâm của quái xem có chạm trúng Layer của Player không
        Collider2D hitPlayer = Physics2D.OverlapCircle(transform.position, detectionRange, playerLayer);
        return hitPlayer != null;
    }

    private void HandleBehavior()
    {
        // TRƯỜNG HỢP 1: Player CHƯA vào tầm nhìn -> Đứng im Idle thở
        if (!IsPlayerInDetectionRange())
        {
            rb.linearVelocity = Vector2.zero; // Triệt tiêu mọi vận tốc vật lý để quái đứng im

            if (anim != null)
            {
                anim.SetFloat("Speed", 0f); // Ép Speed về 0 để chuyển về trạng thái Idle
            }
            return; // Thoát sớm khỏi hàm, không chạy logic đuổi theo hay tấn công phía dưới
        }

        // TRƯỜNG HỢP 2: Player ĐÃ lọt vào tầm nhìn -> Tính toán Đuổi hoặc Đánh
        if (!IsReadyToAttack())
        {
            // ---------------------------------------------------------------------------------
            // TRẠNG THÁI: CHƯA ĐỦ TẦM ĐÁNH -> DI CHUYỂN ĐUỔI THEO PLAYER
            // ---------------------------------------------------------------------------------
            Vector2 direction = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;

            // Dùng linearVelocity (vận tốc vật lý) giúp quái trượt mượt mà khi va chạm tường
            rb.linearVelocity = direction * moveSpeed;

            if (anim != null)
            {
                anim.SetFloat("Speed", 1f); // Ép Speed lên 1 để chuyển sang trạng thái di chuyển (move)
            }

            // Gọi hàm xử lý khi ở ngoài tầm đánh (để quái con tự tắt hoạt ảnh riêng của nó nếu cần)
            OnOutofAttackRange();
        }
        else
        {
            // ---------------------------------------------------------------------------------
            // TRẠNG THÁI: ĐÃ ĐỦ TẦM ĐÁNH -> ĐỨNG IM VÀ TIẾN HÀNH TẤN CÔNG
            // ---------------------------------------------------------------------------------
            rb.linearVelocity = Vector2.zero; // Dừng hẳn lực vật lý khi đứng im chém

            if (anim != null)
            {
                anim.SetFloat("Speed", 0f); // Ép Speed về 0 để quái đứng im thực hiện đòn đánh
            }

            // Kiểm tra thời gian hồi chiêu độc lập
            if (Time.time >= nextAttackTime && playerController != null)
            {
                AttackTarget();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }

    // HÀM HỖ TRỢ: Để quái con có thể lấy thành phần Animator của lớp cha
    protected Animator GetAnimator() => anim;

    // --- CÁC HÀM ẢO BẮT BUỘC LỚP CON PHẢI ĐỊNH NGHĨA ---
    protected abstract bool IsReadyToAttack();
    protected abstract void AttackTarget();

    // Hàm ảo không bắt buộc (Virtual): Lớp con nào cần xử lý khi Player chạy thoát thì Override lại
    protected virtual void OnOutofAttackRange() { }

    private void FlipTowardsPlayer()
    {
        if (playerTransform.position.x < transform.position.x)
            transform.localScale = new Vector3(-1f, 1f, 1f);
        else
            transform.localScale = new Vector3(1f, 1f, 1f);
    }

    public virtual void TakeDamage(float damage)
    {
        if (isDead) return;
        currentHp = Mathf.Max(currentHp - damage, 0);
        UpdateHpBar();
        if (anim != null) anim.SetTrigger("Hit");
        if (currentHp <= 0) Die();
    }

    protected virtual void Die()
    {
        isDead = true;

        DropLoot(); // THÊM DÒNG NÀY ĐỂ GỌI HÀM RỚT VÀNG

        if (anim != null) anim.SetTrigger("Die");
        if (rb != null) rb.simulated = false;
        Destroy(gameObject, 1.5f);
    }

    private void UpdateHpBar()
    {
        if (hpBar != null) hpBar.fillAmount = currentHp / maxHp;
    }

    // Tự động vẽ vòng tròn tầm nhìn màu vàng bao quanh quái trong cửa sổ Scene giúp dễ căn chỉnh bằng mắt
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
    protected virtual void DropLoot()
    {
        if (goldPrefab == null) return;

       
        int amount = 1;

        for (int i = 0; i < amount; i++)
        {
            GameObject gold = Instantiate(goldPrefab, transform.position, Quaternion.identity);

            Rigidbody2D goldRb = gold.GetComponent<Rigidbody2D>();
            if (goldRb != null)
            {
                // Vẫn giữ lực đẩy để viên xu văng ra đẹp mắt
                Vector2 randomForce = new Vector2(Random.Range(-1f, 1f), Random.Range(1f, 2f));
                goldRb.AddForce(randomForce, ForceMode2D.Impulse);
            }
            Destroy(gold, 50f);
        }
    }
}