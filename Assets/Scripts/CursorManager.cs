using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class CursorManager : MonoBehaviour
{
    [Header("Cursor Textures")]
    [SerializeField] private Texture2D cursorNormal;
    [SerializeField] private Texture2D cursorShoot;
    [SerializeField] private Texture2D cursorReLoad;

    [Header("Settings")]
    [SerializeField] private Vector2 hotspot = new Vector2(16, 16);
    [SerializeField] private float reloadVisualDuration = 0.5f;

    [Header("UI Reference")]
    [SerializeField] private GameObject shopPanel;

    private float reloadTimer;
    private bool isReloadingVisual;

    void Start()
    {
        Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
    }

    void Update()
    {
        if (Mouse.current == null) return;

        // 1. Kiểm tra trạng thái UI
        bool isShopOpen = shopPanel != null && shopPanel.activeInHierarchy;
        bool isPointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        // NẾU ĐANG TRONG UI: Không làm gì cả, để Event Trigger tự xử lý
        if (isShopOpen || isPointerOverUI) return;

        // 2. NẾU ĐANG TRONG GAME: Thực hiện logic con trỏ bắn/nạp đạn
        HandleGameCursor();
    }

    private void HandleGameCursor()
    {
        // Logic Nạp đạn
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
                Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
            }
            return;
        }

        // Logic Bắn
        if (Mouse.current.leftButton.isPressed)
        {
            Cursor.SetCursor(cursorShoot, hotspot, CursorMode.Auto);
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
        }
    }

    // CÁC HÀM NÀY GẮN VÀO EVENT TRIGGER CỦA BUTTON
    public void SetNormalArrowCursor(BaseEventData eventData)
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    public void SetInGameCursor(BaseEventData eventData)
    {
        // Chỉ trả về tâm ngắm nếu shop đang đóng
        if (shopPanel == null || !shopPanel.activeInHierarchy)
        {
            Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
        }
    }
}