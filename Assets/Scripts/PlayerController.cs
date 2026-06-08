using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class PlayerController : MonoBehaviour
{
    // Singleton pattern giúp các script khác (như Coin, Quái) dễ dàng gọi PlayerController.Instance
    public static PlayerController Instance { get; private set; }

    [Header("MOVEMENT SETTINGS ")]
    public InputAction moveAction;
    [SerializeField] private float speed = 5.0f;

    private Rigidbody2D rb;
    private Vector2 move;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    [Header("HP UI & STATS ")]
    [SerializeField] private float maxHp = 20f;
    private float currentHp;
    [SerializeField] private Image hpBar;

    [Header("DAMAGE COOLDOWN")]
    [SerializeField] private float damageCooldownSeconds = 1f;
    private float nextDamageTime = 0f;

    [Header("MONEY SETTINGS ")]
    [SerializeField] public int totalMoney = 0;
    [SerializeField] private TextMeshProUGUI moneyText; 

    [Header("AUDIO SETTINGS ")]
    [SerializeField] private AudioManager audioManager; 
    [Header("INTERACTION SETTINGS ")]
    public InputAction TalkAction;

    public int TotalMoney => totalMoney; 

    private void Awake()
    {
        // Thiết lập Singleton Pattern Chống trùng lặp Object Player khi chuyển Scene
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        // Cấu hình tối ưu hệ thống vật lý Top-down chống rung, giật hình khi va chạm tường/quái
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
    }

    private void Start()
    {
        // Kích hoạt các Input Action mới
        moveAction.Enable();
        TalkAction.Enable();

        // Khởi tạo các chỉ số cơ bản
        currentHp = maxHp;
        UpdateHpBar();
        UpdateMoneyUI();
    }

    private void Update()
    {
        // Đọc giá trị di chuyển từ bàn phím/gamepad
        move = moveAction.ReadValue<Vector2>();
        move = Vector2.ClampMagnitude(move, 1f); // Tránh hiện tượng đi chéo nhanh hơn đi thẳng

        HandleFlipAndAnimation();
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        // Di chuyển nhân vật dựa theo thời gian cố định ổn định của hệ thống vật lý FixedUpdate
        Vector2 position = (Vector2)rb.position + move * speed * Time.fixedDeltaTime;
        rb.MovePosition(position);
    }

    private void HandleFlipAndAnimation()
    {
        if (spriteRenderer == null) return;

        // Xử lý quay mặt (Flip) dựa trên hướng trục X di chuyển
        if (move.x < 0) spriteRenderer.flipX = true;
        else if (move.x > 0) spriteRenderer.flipX = false;

        // Kích hoạt trạng thái chuyển cảnh Animation Run chính xác
        if (animator != null)
        {
            animator.SetBool("isRun", move != Vector2.zero);
        }
    }

    // Hàm nhận sát thương trực tiếp từ bên ngoài (Đạn quái, Thân quái, Bẫy...)
    public void TakeDamage(float damage)
    {
        if (Time.time < nextDamageTime) return; // Khung thời gian bất tử nhấp nháy gánh sát thương

        nextDamageTime = Time.time + damageCooldownSeconds;
        currentHp = Mathf.Max(currentHp - damage, 0);
        UpdateHpBar();

        if (currentHp <= 0) Die();
    }

    private void Die()
    {
        Debug.Log("[Player] Đã tử trận!");
        Destroy(gameObject);
    }

    protected void UpdateHpBar()
    {
        if (hpBar != null)
        {
            hpBar.fillAmount = currentHp / maxHp;
        }
    }

    // --- HỆ THỐNG TIỀN TỆ (MONEY LOGIC) ---
    public void AddMoney(int amount)
    {
        totalMoney += amount;
        UpdateMoneyUI();
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = totalMoney.ToString();
        }
    }

    // --- HỆ THỐNG PHÁT ÂM THANH (AUDIO LOGIC) ---
    public void PlayCoinSound()
    {
        if (audioManager != null)
        {
            audioManager.PlayCoinSound();
        }
    }

    public void StartGame()
    {
        if (audioManager != null)
        {
            audioManager.PlayDefaultAudio();
        }
    }
}