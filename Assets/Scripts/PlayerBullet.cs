using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
   
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float lifeTime = 3f; // Thời gian đạn tự biến mất nếu không trúng gì

    
    [SerializeField] private GameObject bloodPrefab; // Kéo Prefab hiệu ứng máu (blood) ngoài Project vào đây

    void Start()
    {
        // Tối ưu bộ nhớ: Tự động xóa viên đạn sau một khoảng thời gian quy định để tránh rác map
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Di chuyển viên đạn bay về phía trước (Phải)
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. TRÚNG QUÁI (ENEMY)
        if (collision.CompareTag("Enemy"))
        {
            // Unity 6 ưu tiên TryGetComponent để tối ưu hóa hiệu năng, tránh tạo rác bộ nhớ
            if (collision.TryGetComponent<Enemy>(out Enemy enemy))
            {
                // Gây sát thương lên quái
                enemy.TakeDamage(damage);

                // TẠO HIỆU ỨNG MÁU (Giống code mẫu cũ trong ảnh của cậu)
                if (bloodPrefab != null)
                {
                    // Tạo hiệu ứng máu tại đúng tọa độ viên đạn chạm vào quái
                    GameObject blood = Instantiate(bloodPrefab, transform.position, Quaternion.identity);

                    // Tự động xóa hiệu ứng máu sau 1 giây để dọn dẹp map (Giống Destroy(blood, 1f) cũ)
                    Destroy(blood, 0.1f);
                }
            }

            // Hủy viên đạn ngay lập tức sau khi trúng mục tiêu
            Destroy(gameObject);
            return;
        }

        // 2. TRÚNG TƯỜNG/ĐỊA HÌNH
        // Nếu chạm vào bất kỳ vật cản cứng nào (Không phải Trigger) và vật cản đó không phải là Player
        if (!collision.isTrigger && !collision.CompareTag("Player"))
        {
            Destroy(gameObject); // Đạn chạm tường sẽ bị vỡ (hủy)
        }
    }
}