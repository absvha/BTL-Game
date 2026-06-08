using System.Collections;
using UnityEngine;

public class TrumpetFlower : Enemy
{
    [Header("trumpet")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private int bulletCount = 8;

    private bool isAttacking = false;
    private float cooldownTimer = 0f;

    protected override void Start()
    {
        base.Start();
        // Ép quái hoa cắm rễ đứng im một chỗ bằng Kinematic
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
        }
    }

    // SỬA TẠI ĐÂY: Dùng Update thông thường để trừ thời gian hồi chiêu cho chính xác
    protected virtual void Update()
    {
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }
    }

    // SỬA CHÍ MẠNG Ở ĐÂY: Trả lại quyền chạy AI quét Player cho lớp cha Enemy!
    protected override void FixedUpdate()
    {
        if (IsDead) return;

        // BẮT BUỘC: Gọi hàm của lớp cha để nó chạy logic quét khoảng cách và kích hoạt tấn công!
        base.FixedUpdate();

        // Khóa triệt để vận tốc vật lý, đề phòng trường hợp lớp cha cố tình đẩy quái di chuyển
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    // ĐIỀU KIỆN BẮN: Lớp cha sẽ liên tục check hàm này trong base.FixedUpdate()
    protected override bool IsReadyToAttack()
    {
        // Nếu không tìm thấy Player, đang bận bắn, hoặc đang trong thời gian hồi chiêu thì không bắn
        if (playerTransform == null || isAttacking || cooldownTimer > 0) return false;

        // Tính khoảng cách thực tế giữa Hoa kèn và Player ngoài bản đồ
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        // Trả về true nếu Player lọt vào đúng tầm bắn (stopDistance)
        return distanceToPlayer <= stopDistance;
    }

    // LỚP CHA TỰ ĐỘNG GỌI HÀM NÀY KHI PHÁT HIỆN PLAYER ĐỦ TẦM BẮN
    protected override void AttackTarget()
    {
        if (!isAttacking && cooldownTimer <= 0)
        {
            StartCoroutine(ShootRingRoutine());
        }
    }

    private IEnumerator ShootRingRoutine()
    {
        isAttacking = true;
        cooldownTimer = attackCooldown; // Lấy biến cooldown từ lớp cha

        Debug.Log("🎺 Hoa kèn phát hiện mục tiêu -> Bắt đầu tụ lực!");

        // Kích hoạt hoạt ảnh há mồm phun đạn
        if (GetAnimator() != null)
        {
            GetAnimator().SetTrigger("Attack");
        }

        // Chờ hoạt ảnh há mồm to nhất (Khớp với chuỗi hình ảnh tụ lực của cậu)
        yield return new WaitForSeconds(0.2f);

        if (!IsDead)
        {
            SpawnBulletRing();
        }

        // Chờ nốt hoạt ảnh thu người về trạng thái nghỉ ban đầu
        yield return new WaitForSeconds(0.3f);
        isAttacking = false;
    }

    private void SpawnBulletRing()
    {
        Transform spawnPoint = firePoint != null ? firePoint : transform;

        float angleStep = 360f / bulletCount;
        float currentAngle = 0f;

        for (int i = 0; i < bulletCount; i++)
        {
            Quaternion bulletRotation = Quaternion.Euler(0f, 0f, currentAngle);

            if (bulletPrefab != null)
            {
                Instantiate(bulletPrefab, spawnPoint.position, bulletRotation);
            }

            currentAngle += angleStep;
        }
    }
}