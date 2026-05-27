using UnityEngine;
using UnityEngine.InputSystem;

public class GunRotation : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] private Transform firePos;
    [SerializeField] private GameObject bulletPrefabs;
    [SerializeField] private float shotDelay = 0.30f;
    [SerializeField] private int maxAmmo = 20;
  

    public int currentAmmo;
    private float nextShot;

    private void Start()
    {
        currentAmmo = maxAmmo;
    }

    void Update()
    {
        RotateGun();
        Shoot(); 
        Reload();
    }

    void RotateGun()
    {
        if (Mouse.current == null) return;

        // 1. Lấy vị trí chuột trên màn hình
        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();

        // 2. Chuyển sang World Point
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        mouseWorldPosition.z = transform.position.z; // Giữ nguyên trục Z

        // 3. Tính hướng từ súng ra chuột
        Vector3 displacement = mouseWorldPosition - transform.position;

        // 4. Tính góc xoay bằng lượng giác Atan2 (trả về góc -180 đến 180 độ)
        float angle = Mathf.Atan2(displacement.y, displacement.x) * Mathf.Rad2Deg;

        // 5. Luôn xoay súng chĩa theo chuột bất kể bên nào
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // 6. Kiểm tra nếu góc quay nằm ngoài khoảng -90 đến 90 (chuột ở bên trái)
        if (Mathf.Abs(angle) > 90f)
        {
            // Scale X=1 để hướng súng bên trái, Scale Y=-1 để lật ngược súng lên trên (không bị úp)
            transform.localScale = new Vector3(1, -1, 1);
        }
        else
        {
            // Chuột bên phải: Trạng thái bình thường
            transform.localScale = new Vector3(1, 1, 1);
        }
    }

    void Shoot()
    {
        if (Mouse.current == null) return;

        
        bool isLeftMouseClicked = Mouse.current.leftButton.wasPressedThisFrame;

        if (isLeftMouseClicked && currentAmmo > 0 && Time.time > nextShot)
        {
            nextShot = Time.time + shotDelay;


            Instantiate(bulletPrefabs, firePos.position, firePos.rotation);

            currentAmmo--;
        }
    }

    void Reload()
    {
        bool isRightMouseClicked = Mouse.current.rightButton.wasPressedThisFrame;
        if (isRightMouseClicked && currentAmmo < maxAmmo)
        {
            currentAmmo = maxAmmo;
        }
    }
}