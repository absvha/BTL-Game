using UnityEngine;

public class bullet2 : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 12f;
    private Rigidbody2D rb;
    private Vector2 lastVelocity;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // Ban đầu đẩy viên đạn đi
        rb.linearVelocity = transform.right * moveSpeed;
        Destroy(gameObject, 3f); // Tự hủy sau 3 giây
    }

    void Update()
    {
        // Lưu lại vận tốc của frame trước để tính toán hướng phản xạ
        lastVelocity = rb.linearVelocity;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 1. Va chạm với Tường (Wall) - dùng OnCollisionEnter2D
        if (collision.gameObject.CompareTag("Wall"))
        {
            Vector2 direction = Vector2.Reflect(lastVelocity.normalized, collision.GetContact(0).normal);
            rb.linearVelocity = direction * moveSpeed;
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        }
        // 2. Va chạm với Quái (Enemy)
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            // Kiểm tra xem quái có hàm TakeDamage không
            if (collision.gameObject.TryGetComponent<Enemy>(out Enemy enemy))
            {
                enemy.TakeDamage(2f); // Thay 10f bằng lượng dame của bạn
            }
            Destroy(gameObject); // Hủy đạn sau khi trúng
        }
    }
}