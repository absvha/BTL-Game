using UnityEngine;

public class EnergyBall : MonoBehaviour
{
    [Header("--- ENERGY BALL SETTINGS ---")]
    [SerializeField] private float moveSpeed = 7f;       // Tốc độ quả cầu ma thuật bay thẳng về phía Player
    [SerializeField] private float damage = 10f;        // Số sát thương viên đạn gây ra cho Player
    [SerializeField] private float lifeTime = 5f;       // Tự hủy sau 5 giây nếu bay ra ngoài map để tránh rác bộ nhớ

    void Start()
    {
        // Tối ưu hóa bộ nhớ: Tự xóa viên đạn nếu không trúng gì sau khoảng thời gian lifeTime
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Giống chiêu 2: Vì đạn đã được Boss tính toán xoay sẵn hướng về Player lúc khởi tạo,
        // Lệnh Vector2.right kết hợp Space.Self này sẽ đẩy viên đạn lao thẳng theo hướng mũi tên góc xoay đó!
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime, Space.Self);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // CHỐNG DÍNH TRIGGER GIẢ: Nếu va chạm trúng một Collider Trigger khác (như vùng nhìn, vùng check của quái/player), bỏ qua không xử lý
        if (collision.isTrigger) return;

        // 1. TRÚNG PLAYER
        if (collision.CompareTag("Player"))
        {
            // Lấy component PlayerController để thực hiện trừ máu Player
            if (collision.TryGetComponent<PlayerController>(out PlayerController player))
            {
                player.TakeDamage(damage);
                Debug.Log($"🔮 Quả cầu ma thuật đánh trúng Player và gây {damage} damage!");
            }

            Destroy(gameObject); // Đạn chạm trúng người sẽ biến mất ngay
            return; // Thoát sớm để không chạy logic chạm tường phía dưới
        }

        // 2. TRÚNG TƯỜNG (Tag: Wall)
        if (collision.CompareTag("Wall"))
        {
            Debug.Log($"💥 Quả cầu ma thuật chạm trúng Tường (Wall) và tự hủy!");
            Destroy(gameObject); // Đạn găm vào tường tự hủy
            return;
        }

        // 3. TRÚNG CÁC VẬT CẢN CỨNG KHÁC (Không phải Enemy, Player)
        if (!collision.CompareTag("Enemy") && !collision.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}