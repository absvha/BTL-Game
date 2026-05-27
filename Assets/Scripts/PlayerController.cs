using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class PlayerController : MonoBehaviour
{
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
    }
    void Start()
    {
        moveAction.Enable();
        currentHp = maxHp;
        UpdateHpBar();
    }

    
    void Update()
    {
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
}
