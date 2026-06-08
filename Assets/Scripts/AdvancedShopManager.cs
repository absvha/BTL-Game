using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro; 

public class AdvancedShopManager : MonoBehaviour
{
    [Header("=== GIAO DIỆN UI ===")]
    public GameObject shopPanel;     
    public TextMeshProUGUI notificationText;    

    [Header("=== CẤU HÌNH SÚNG ===")]
    public GameObject[] realGuns;    
    public int[] gunPrices = { 0, 20, 50, 60, 100, 200 }; 
    public bool[] isGunPurchased = { true, false, false, false, false, false }; 

    [Header("=== CÁC NÚT BẤM TRONG SHOP ===")]
    public Button[] actionButtons;   

    private Coroutine clearNoticeCoroutine; 
    
    // Biến lưu vị trí khẩu súng đang được nhân vật cầm trên tay
    private int currentEquippedIndex = 0; 

    void Start()
    {
        // Trang bị khẩu súng đầu tiên (index 0) mặc định khi vào game
        EquipWeapon(0); 

        // Đồng bộ trạng thái giao diện hiển thị nút sau khi đã trang bị
        UpdateShopUI();
        
        if (notificationText != null)
        {
            notificationText.text = "";
        }
    }

    // =========================================================
    // CẬP NHẬT GIAO DIỆN CHỮ THEO ĐÚNG 3 TRẠNG THÁI YÊU CẦU
    // =========================================================
    public void UpdateShopUI()
    {
        for (int i = 0; i < actionButtons.Length; i++)
        {
            if (actionButtons[i] != null)
            {
                // Lấy component TextMeshPro từ nút bấm ra để sửa chữ
                var tmpText = actionButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                if (tmpText == null) continue;

                // TRƯỜNG HỢP 1: Súng đã được mua
                if (isGunPurchased[i])
                {
                    // Nếu là súng đang cầm trên tay
                    if (i == currentEquippedIndex)
                    {
                        tmpText.text = "Đang có";
                    }
                    // Nếu đã mua nhưng đang cất đi (không dùng)
                    else
                    {
                        tmpText.text = "Đổi";
                    }
                }
                // TRƯỜNG HỢP 2: Súng chưa mua
                else
                {
                    tmpText.text = "Mua";
                }
            }
        }
    }

    public void OnClickActionButton(int index)
    {
        if (PlayerController.Instance == null) return;
        int currentCoins = PlayerController.Instance.totalMoney;

        // TRƯỜNG HỢP 1: Súng đã mua rồi
        if (isGunPurchased[index])
        {
            // Nếu bấm đúng khẩu đang dùng thì không cần làm gì cả
            if (index == currentEquippedIndex)
            {
                ShowNotification("Bạn đang dùng súng này rồi!");
                return;
            }

            // Tiến hành đổi súng
            EquipWeapon(index);
            ShowNotification("Đã đổi sang súng mới!");
            Debug.Log("Đã đổi sang súng số: " + index);
        }
        // TRƯỜNG HỢP 2: Súng chưa mua -> Kiểm tra tiền để mua
        else
        {
            if (currentCoins >= gunPrices[index])
            {
                PlayerController.Instance.AddMoney(-gunPrices[index]); 
                isGunPurchased[index] = true;

                // Tự động trang bị luôn sau khi mua thành công
                EquipWeapon(index);

                ShowNotification("Mua thành công súng mới!");
                Debug.Log("Mua thành công súng số: " + index);
            }
            else
            {
                ShowNotification("Không đủ xu!");
            }
        }
    }

    private void EquipWeapon(int index)
    {
        if (realGuns == null || realGuns.Length == 0) return;
        
        // Cập nhật lại vị trí súng đang sử dụng hiện tại
        currentEquippedIndex = index;

        for (int i = 0; i < realGuns.Length; i++)
        {
            if (realGuns[i] != null) 
            {
                realGuns[i].SetActive(i == index); 
            }
        }

        // Cập nhật lại giao diện chữ sau khi súng trên tay thay đổi
        UpdateShopUI();
    }

    public void ToggleShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(!shopPanel.activeSelf);
       
            if (shopPanel.activeSelf)
            {
                UpdateShopUI();
                if (notificationText != null) notificationText.text = ""; 
            }
        }
    }

    public void ShowNotification(string message)
    {
        if (notificationText == null) return;

        if (clearNoticeCoroutine != null)
        {
            StopCoroutine(clearNoticeCoroutine);
        }

        notificationText.text = message;
        clearNoticeCoroutine = StartCoroutine(ClearNotificationAfterDelay(2.5f));
    }

    private IEnumerator ClearNotificationAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (notificationText != null)
        {
            notificationText.text = "";
        }
    }
}