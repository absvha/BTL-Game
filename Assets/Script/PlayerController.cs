using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System;
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    [Header("Money Settings")]
    public int totalMoney = 0;

    [Header("UI Elements")]
    public TextMeshProUGUI moneyText; // Kéo Object Text tổng tiền vào đây
    //movement
    public InputAction moveAction;
    private Rigidbody2D rb;
    Vector2 move;
    public float speed = 5.0f;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    //Hp
    [SerializeField] protected float maxHp = 20f;
    protected float currentHp;
    [SerializeField] private Image hpBar;

    [Header("Damage Cooldown")]
    [SerializeField] private float damageCooldownSeconds = 1f;
    private float nextDamageTime = 0f;

    [Header("Sound")]
    [SerializeField] private AudioManager audioManager;

    public InputAction TalkAction;

    private void Awake()
    {
        rb= GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        // Top-down: thường cần tắt gravity + khóa rotation để không bị rung khi va chạm
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        // Singleton pattern để dễ dàng gọi từ các script khác
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    void Start()
    {
        TalkAction.Enable();
        moveAction.Enable();
        currentHp = maxHp;
        UpdateHpBar();
        UpdateMoneyUI();
    }

    
    void Update()
    {
        // RaycastHit2D hit = Physics2D.Raycast(rigidbody2d.position + Vector2.up * 0.2f, moveDirection, 1.5f, LayerMask.GetMask("NPC"));
        // if (hit.collider != null)
        // {
        //     FindFriend(hit);
        // }
        move = moveAction.ReadValue<Vector2>();
        move = Vector2.ClampMagnitude(move, 1f); // tránh đi chéo nhanh hơn
        //set flip cho player
        if (move.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (move.x > 0)
        { 
            spriteRenderer.flipX= false;
        
        }
        //tu dong flip cho player
        if(move != Vector2.zero)
        {
            animator.SetBool("isRun", true);
        }
        else
        {
            animator.SetBool("isRun", false);
        }
    }

    // void FindFriend(RaycastHit2D hit)
    // {
    // if (TalkAction.WasPressedThisFrame())
    //     {
    //         Debug.Log("Raycast has hit the object " + hit.collider.gameObject);
    //     }
    // }

    private void FixedUpdate()
    {
        // FIX: dùng fixedDeltaTime trong FixedUpdate để thời gian vật lý ổn định
        Vector2 position=(Vector2)rb.position + move * speed * Time.fixedDeltaTime;
        rb.MovePosition(position);
    }

    public void TakeDamage(float damage)
    {
        // Cooldown: dính damage xong phải chờ 1s mới dính tiếp
        if (Time.time < nextDamageTime)
            return;
        nextDamageTime = Time.time + damageCooldownSeconds;

        currentHp -= damage;
        currentHp=Mathf.Max(currentHp, 0);
        UpdateHpBar();
        if (currentHp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
    protected void UpdateHpBar()
    {
        if (hpBar != null)
        {
            hpBar.fillAmount = currentHp / maxHp;
        }
    }
    public void AddMoney(int amount)
    {
        totalMoney += amount;
        UpdateMoneyUI();
    }

    // Hàm cập nhật hiển thị thanh bar/chữ
    void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = totalMoney.ToString();
        }
    }

    public void PlayCoinSound()
    {
        audioManager.PlayCoinSound();
    }

    public void StartGame()
    {
        audioManager.PlayDefaultAudio();
    }
}
