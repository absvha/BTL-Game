using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems; // BẮT BUỘC: Thêm thư viện này để kiểm tra chuột trên UI

public class CursorManager : MonoBehaviour
{
    [Header("Cursor Textures")]
    [SerializeField] private Texture2D cursorNormal;
    [SerializeField] private Texture2D cursorShoot;
    [SerializeField] private Texture2D cursorReLoad;

    [Header("Settings")]
    [SerializeField] private Vector2 hotspot = new Vector2(16, 16); 
    [SerializeField] private float reloadVisualDuration = 0.5f; 

    [Header("=== KẾT NỐI SHOP ===")]
    [SerializeField] private GameObject shopPanel; // Kéo Object ShopPanel màu xám vào đây

    private float reloadTimer;
    private bool isReloadingVisual;
    private bool wasShopOpen; // Biến cờ dùng để theo dõi trạng thái cũ của Shop

    void Start()
    {
        // Đặt con trỏ mặc định khi vào game
        Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
        if (shopPanel != null) wasShopOpen = shopPanel.activeInHierarchy;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        // Kiểm tra xem trạng thái hiện tại của Shop là gì
        bool isShopOpenNow = shopPanel != null && shopPanel.activeInHierarchy;

        // BỔ SUNG: Kiểm tra xem con trỏ chuột có đang chỉ vào bất kỳ UI nào không (Nút Shop, ShopPanel, Nút mua...)
        bool isMouseOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        // NÂNG CẤP ĐIỀU KIỆN: Chỉ cần Shop đang mở HOẶC chuột đang nằm trong khu vực UI/Nút bấm
        if (isShopOpenNow || isMouseOverUI)
        {
            // Ép con trỏ luôn luôn là hình mũi tên Windows bình thường
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            isReloadingVisual = false;

            // Nếu Shop thực sự đang mở, đóng băng toàn bộ logic nhận chuột bắn/nạp đạn ở dưới
            if (isShopOpenNow) return;
        }

        // CHỈ ĐỔI CHUỘT 1 LẦN KHI SHOP VỪA ĐƯỢC MỞ HOẶC VỪA ĐƯỢC ĐÓNG
        if (isShopOpenNow != wasShopOpen)
        {
            wasShopOpen = isShopOpenNow; // Cập nhật lại trạng thái cũ

            if (isShopOpenNow)
            {
                // Khi Shop vừa mở -> Trả về mũi tên Windows ngay lập tức
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
                isReloadingVisual = false;
            }
            else
            {
                // Khi Shop vừa đóng -> Trả về tâm ngắm game
                Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
            }
        }

        // Nếu bảng Shop đang mở, dừng toàn bộ logic nhận chuột bắn/nạp đạn ở dưới
        if (isShopOpenNow) return;

        // =================================================================
        // LOGIC CHUỘT KHI CHƠI GAME (CHỈ CHẠY KHI SHOP ĐANG ĐÓNG VÀ KHÔNG CHẠM UI)
        // =================================================================

        // Nếu chuột không chạm UI, không mở Shop nhưng trước đó bị ép về mũi tên (ví dụ vừa rê chuột ra khỏi nút Shop)
        // thì ta cần trả lại tâm ngắm bình thường nếu nó đang là mũi tên.
        if (!isMouseOverUI && !isShopOpenNow && !isReloadingVisual)
        {
            // Để đảm bảo không gọi SetCursor liên tục mỗi frame, 
            // logic dưới đây của bạn khi click/thả chuột sẽ tự cập nhật tâm ngắm lại.
        }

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

        // 2. Logic bấm giữ chuột trái để bắn
        if (Mouse.current.leftButton.isPressed)
        {
            Cursor.SetCursor(cursorShoot, hotspot, CursorMode.Auto);
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
        }
    }

    // Hàm hỗ trợ kiểm tra trạng thái Shop từ các Script khác (Ví dụ: Script bắn đạn)
    public bool IsShopOpen()
    {
        return shopPanel != null && shopPanel.activeInHierarchy;
    }

    // Hàm này để Nút Shop gọi khi chuột ĐI VÀO nút bằng Event Trigger
    public void SetNormalArrowCursor()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    // Hàm này để Nút Shop gọi khi chuột ĐI RA KHỎI nút bằng Event Trigger
    public void SetInGameCursor()
    {
        if (shopPanel != null && !shopPanel.activeInHierarchy)
        {
            Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
        }
    }
}