using UnityEngine;

public class RoomSpawner : MonoBehaviour
{
    [Header("monster")]
    public GameObject enemyPrefab;    // Kéo Prefab Enemy của bạn vào đây

    [Header("address spawn")]
    public Transform[] spawnPoints;   // Mảng chứa các vị trí sẽ sinh quái trong phòng

    private bool hasSpawned = false;  // Biến kiểm tra để tránh sinh quái nhiều lần

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem đối tượng bước vào vùng Trigger có phải là Player không
        if (!hasSpawned && collision.CompareTag("Player"))
        {
            hasSpawned = true; // Đánh dấu là đã sinh quái rồi

            // Duyệt qua từng vị trí trong danh sách để tạo quái
            foreach (Transform point in spawnPoints)
            {
                if (point != null && enemyPrefab != null)
                {
                    // Sinh ra quái vật mới tinh tại đúng vị trí góc tọa độ của Point đó
                    Instantiate(enemyPrefab, point.position, Quaternion.identity);
                }
            }

            // Tự hủy Object Trigger này đi để giải phóng bộ nhớ và không bao giờ bị kích hoạt lại
            Destroy(gameObject);
        }
    }
}