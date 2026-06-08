using UnityEngine;

public class Door : MonoBehaviour
{
    // Mảng lưu trữ tất cả các Collider và SpriteRenderer của cả cha lẫn con
    private Collider2D[] allColliders;
    private SpriteRenderer[] allSprites;

    private void Awake()
    {
        // GetComponentsInChildren giúp quét sạch sành sanh từ thằng cha đến mọi thằng con bên trong
        allColliders = GetComponentsInChildren<Collider2D>();
        allSprites = GetComponentsInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        // Vừa vào game, tự động ẩn toàn bộ cụm cọc xuống ngay lập tức
        OpenDoor();
    }

    // Hàm đóng cửa (Dựng đồng loạt toàn bộ cọc con lên để chặn đường)
    public void CloseDoor()
    {
        // Duyệt qua từng cái Collider con để BẬT va chạm
        foreach (Collider2D col in allColliders)
        {
            if (col != null) col.enabled = true;
        }

        // Duyệt qua từng cái ảnh Sprite con để HIỆN hình ảnh
        foreach (SpriteRenderer sprite in allSprites)
        {
            if (sprite != null) sprite.enabled = true;
        }

        Debug.Log(gameObject.name + " -> Đã DỰNG đồng loạt tất cả cọc con!");
    }

    // Hàm mở cửa (Ẩn đồng loạt toàn bộ cọc con đi để mở đường)
    public void OpenDoor()
    {
        // Duyệt qua từng cái Collider con để TẮT va chạm
        foreach (Collider2D col in allColliders)
        {
            if (col != null) col.enabled = false;
        }

        // Duyệt qua từng cái ảnh Sprite con để ẨN hình ảnh
        foreach (SpriteRenderer sprite in allSprites)
        {
            if (sprite != null) sprite.enabled = false;
        }

        Debug.Log(gameObject.name + " -> Đã ẨN đồng loạt tất cả cọc con!");
    }
}