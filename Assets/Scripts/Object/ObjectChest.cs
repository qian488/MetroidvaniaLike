using UnityEngine;

public class ObjectChest : MonoBehaviour, IDamageable
{
    private Rigidbody2D rb => GetComponentInChildren<Rigidbody2D>();

    private Animator anim => GetComponentInChildren<Animator>();

    private EntityVFX fx => GetComponent<EntityVFX>();

    [Header("Open details")]
    [SerializeField] private Vector2 knockback;

    public bool TakeDamage(float damage, float elementalDamage,ElementType elementType, Transform damageDealer)
    {
        fx.PlayOnDamageVFX();
        anim.SetBool("Open", true);
        rb.linearVelocity = knockback;
        rb.angularVelocity = Random.Range(-200f, 200f);

        return true;
    }

    // ToDo: 宝箱分为可破坏与不可破坏。
}
