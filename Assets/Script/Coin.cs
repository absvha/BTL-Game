using UnityEngine;

public class Coin : MonoBehaviour
{
    public int coinValue = 10;



    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra xem đối tượng va chạm (hoặc cha của nó) có PlayerController không
        PlayerController player = other.GetComponentInParent<PlayerController>();
        
        if (player != null)
        {
            // Gọi trực tiếp thông qua instance hoặc biến player vừa tìm được
            PlayerController.Instance.AddMoney(coinValue);

            PlayerController.Instance.PlayCoinSound();
              

            // Hủy viên xu
            Destroy(gameObject);
        }
    }
}