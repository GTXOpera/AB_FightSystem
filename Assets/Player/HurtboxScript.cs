using UnityEngine;

public class Hurtbox : MonoBehaviour
{
    private PlayerController owner;
    private Animator triggerDamage;

    private void Awake()
    {
        owner = GetComponentInParent<PlayerController>();
        triggerDamage = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Hitbox hitbox = other.GetComponent<Hitbox>();
        if (hitbox == null) return;

        hitbox.TryHit(owner);
        triggerDamage.SetTrigger("Damage");

    }
}