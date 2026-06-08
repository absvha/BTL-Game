using UnityEngine;

public class Explosion : MonoBehaviour
{
   
    [SerializeField] private float damage = 25f; // Sát thương mặc định của vụ nổ

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. XỬ LÝ KHI VỤ NỔ CHẠM PHẢI PLAYER
        if (collision.CompareTag("Player"))
        {
           
            if (collision.TryGetComponent<PlayerController>(out PlayerController player))
            {
                player.TakeDamage(damage);
               
            }
        }

        // 2. XỬ LÝ KHI VỤ NỔ CHẠM PHẢI ENEMY KHÁC (Nổ lan trúng quái khác)
        if (collision.CompareTag("Enemy"))
        {
            // Kiểm tra xem có phải va vào chính cái xác quái vừa nổ không (tránh tự gây damage lên chính nó)
            if (collision.gameObject != civilObject())
            {
                if (collision.TryGetComponent<Enemy>(out Enemy enemy))
                {
                    enemy.TakeDamage(damage);
                   
                }
            }
        }
    }

    // Hàm bổ trợ kiểm tra thực thể để tránh lỗi tự nổ chính mình
    private GameObject civilObject()
    {
        return this.gameObject;
    }

    // 3. HÀM TỰ HỦY: Được gọi ở frame cuối cùng của Animation vòng tròn nổ ngoài Editor
    public void DestroyExplosion()
    {
        // Trước khi hủy Object, ta tắt Collider để đảm bảo không dính thêm một hit ma nào ở khung hình cuối
        if (TryGetComponent<Collider2D>(out Collider2D col))
        {
            col.enabled = false;
        }

        Destroy(gameObject);
    }
}