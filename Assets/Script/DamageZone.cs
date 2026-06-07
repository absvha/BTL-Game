using UnityEngine;


public class DamageZone : MonoBehaviour
{
    [SerializeField] private float damage = 1f;

    private void OnTriggerStay2D(Collider2D other)
    {
        PlayerController controller = other.GetComponent<PlayerController>();

        if (controller != null)
        {
            controller.TakeDamage(damage);
        }
    }
}
