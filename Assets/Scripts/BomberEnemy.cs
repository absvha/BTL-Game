using System.Collections;
using UnityEngine;

public class BomberEnemy : Enemy
{
    [Header("Bomb Configuration")]
    [SerializeField] private GameObject explosionPrefab; // Kéo Prefab vòng tròn nổ vào đây
    [SerializeField] private float fuseDelay = 0.3f;       // Thời gian đếm ngược (nếu muốn chạm phát nổ ngay thì để = 0)

    private bool isDetonating = false; // Trạng thái kiểm tra đã kích nổ hay chưa

    protected override bool IsReadyToAttack()
    {
        if (playerTransform == null) return false;
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        // Tự động kích nổ khi chủ động đi bộ đến sát tầm đánh stopDistance
        return distanceToPlayer <= stopDistance && !isDetonating;
    }

    protected override void AttackTarget()
    {
        StartCoroutine(DetonationRoutine());
    }

    private IEnumerator DetonationRoutine()
    {
        isDetonating = true;
        rb.linearVelocity = Vector2.zero;

        if (GetAnimator() != null)
        {
            GetAnimator().SetTrigger("Attack"); // Chạy hoạt ảnh nhấp nháy chuẩn bị nổ
        }

        yield return new WaitForSeconds(fuseDelay);

        // Đủ thời gian chờ -> Nổ tung gây sát thương
        ExecuteExplosion();
    }

    // --- SỬA LOGIC VA CHẠM THÂN XÁC ---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Chỉ kích nổ khi đâm sầm vào phần Collider cứng của Player
        if (collision.CompareTag("Player") && !collision.isTrigger)
        {
            if (isDetonating) return;

          
            ExecuteExplosion();
        }
    }

    // --- SỬA CHÍ MẠNG: KHI BỊ BẮN CHẾT DỌC ĐƯỜNG ---
    protected override void Die()
    {
        
        
        base.Die();
    }

    // Hàm phụ trách nổ tung và dọn dẹp quái
    private void ExecuteExplosion()
    {
        isDetonating = true;

        // Sinh ra Prefab vòng tròn gây sát thương
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        // Xóa quái ngay lập tức sau khi nổ thành công
        Destroy(gameObject);
    }
}