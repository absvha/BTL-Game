using UnityEngine;

public class Skeleton : Enemy
{
    [Header("Damage Detection (independent of collision matrix)")]
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float damageRadius = 0.6f;

    private bool wasTouchingPlayer;

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        CheckAndDamagePlayer();
    }

    private void CheckAndDamagePlayer()
    {
        Collider2D playerHit = Physics2D.OverlapCircle(transform.position, damageRadius, playerLayer);
        bool isTouchingPlayer = playerHit != null && playerHit.CompareTag("Player");

        if (isTouchingPlayer && !wasTouchingPlayer && player != null)
            player.TakeDamage(enterDamage);

        if (isTouchingPlayer && player != null)
            player.TakeDamage(stayDamage);

        wasTouchingPlayer = isTouchingPlayer;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, damageRadius    }
}
