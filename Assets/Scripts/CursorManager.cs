using UnityEngine;
using UnityEngine.InputSystem;

public class CursorManager : MonoBehaviour
{
    [Header("Cursor Textures")]
    [SerializeField] private Texture2D cursorNormal;
    [SerializeField] private Texture2D cursorShoot;
    [SerializeField] private Texture2D cursorReLoad;

    [Header("Settings")]
    [SerializeField] private Vector2 hotspot = new Vector2(16, 16); 
    [SerializeField] private float reloadVisualDuration = 0.5f; 

    private float reloadTimer;
    private bool isReloadingVisual;

    void Start()
    {
        // Đặt con trỏ mặc định khi vào game
        Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
    }

    void Update()
    {
       
        if (Mouse.current == null) return;

        // 1. Xử lý logic thời gian hiển thị nạp đạn 
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            isReloadingVisual = true;
            reloadTimer = reloadVisualDuration;
            Cursor.SetCursor(cursorReLoad, hotspot, CursorMode.Auto);
        }

        if (isReloadingVisual)
        {
            reloadTimer -= Time.deltaTime;
            if (reloadTimer <= 0)
            {
                isReloadingVisual = false;
                // Nếu không bấm giữ chuột trái thì quay về con trỏ bình thường
                if (!Mouse.current.leftButton.isPressed)
                {
                    Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
                }
            }
            return; 
        }

       
        if (Mouse.current.leftButton.isPressed)
        {
            Cursor.SetCursor(cursorShoot, hotspot, CursorMode.Auto);
        }
    
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
        }
    }
}