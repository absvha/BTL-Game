using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra xem người nhặt có phải Player không
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(-3); // Gọi hàm hồi máu trong PlayerController
            Destroy(gameObject);     // Hủy bình máu sau khi nhặt
        }
    }
}