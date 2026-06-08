using UnityEngine;

public class Skeleton : Enemy
{
    // 1. Kiểm tra điều kiện đâm sầm ColliderBox riêng của Skeleton
    [Header("Loot Settings Extra")]
    [SerializeField] private GameObject potionPrefab; // Kéo bình máu vào đây
    [SerializeField][Range(0f, 1f)] private float dropRate = 0.5f; // 50% tỉ lệ rơi
    protected override bool IsReadyToAttack()
    {
        if (col == null || playerCollider == null) return false;

        // Tính khoảng cách rìa hộp: Chỉ khi áp sát mặt đối mặt (distance <= 0.05) mới tính là chạm
        ColliderDistance2D colliderDist = col.Distance(playerCollider);
        return colliderDist.isOverlapped || colliderDist.distance <= 0.05f;
    }

    // 2. Kích hoạt hoạt ảnh chém riêng của Skeleton khi đủ tầm
    protected override void AttackTarget()
    {
        Animator skeletonAnim = GetAnimator();
        if (skeletonAnim != null)
        {
            skeletonAnim.SetTrigger("Attack"); // Chỉ con Skeleton mới gọi Trigger "Attack" này
        }

        // Gây sát thương lên người chơi
        if (playerController != null)
        {
            playerController.TakeDamage(attackDamage);
        }
    }

    // 3. ĐẶC BIỆT: Khi Player chạy ra ngoài rìa ColliderBox, lập tức xóa sạch lệnh chém cũ
    protected override void OnOutofAttackRange()
    {
        Animator skeletonAnim = GetAnimator();
        if (skeletonAnim != null)
        {
            // Hủy lệnh chém đang chờ để Skeleton dừng chém ngay lập tức và tập trung đuổi theo!
            skeletonAnim.ResetTrigger("Attack");
        }
    }
    protected override void Die()
    {
        // Gọi hàm Die gốc của Enemy để xử lý vàng và animation
        base.Die();

        // Thêm logic rơi bình máu riêng cho Skeleton
        if (potionPrefab != null && Random.value <= dropRate)
        {
            Vector3 offset = transform.up * 2 * 0.2f;
            Instantiate(potionPrefab, transform.position+offset, Quaternion.identity);
        }
    }
}