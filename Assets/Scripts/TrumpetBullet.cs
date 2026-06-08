using UnityEngine;

public class TrumpetBullet : MonoBehaviour
{
    [Header(" TRUMPET BULLET ")]
    [SerializeField] private float moveSpeed = 5f;       // Tốc độ đạn bay tỏa ra bên ngoài
    [SerializeField] private float damage = 15f;         // Sát thương đạn gây ra
    [SerializeField] private float lifeTime = 4f;        // Tự hủy sau 4 giây nếu bay ra rìa map

    void Start()
    {
        // Tối ưu hóa bộ nhớ: Tự xóa viên đạn nếu không trúng gì
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Đạn tiến thẳng theo đúng hướng mũi tên của góc xoay đó!
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime, Space.Self);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. TRÚNG PLAYER (Chống dính vùng trigger ma)
        if (collision.CompareTag("Player") && !collision.isTrigger)
        {
            // Lấy component PlayerController để thực hiện trừ máu Player
            if (collision.TryGetComponent<PlayerController>(out PlayerController player))
            {
                player.TakeDamage(damage);
                Debug.Log($"🎯 Đạn vòng tròn đánh trúng Player và gây {damage} damage!");
            }

            Destroy(gameObject); // Đạn chạm trúng người sẽ biến mất
            return; // Thoát sớm để không chạy logic chạm tường phía dưới
        }

        // 2. TRÚNG TƯỜNG (Tag: Wall)
        if (collision.CompareTag("Wall"))
        {
            Debug.Log($"💥 Đạn vòng tròn chạm trúng Tường (Wall) và biến mất!");
            Destroy(gameObject); // Đạn găm vào tường tự hủy
            return;
        }

        // 3. TRÚNG CÁC VẬT CẢN CỨNG KHÁC (Không phải Enemy, Player)
        if (!collision.isTrigger && !collision.CompareTag("Enemy") && !collision.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}