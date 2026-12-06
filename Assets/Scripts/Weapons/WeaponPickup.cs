using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class WeaponPickup : MonoBehaviour
{
    [SerializeField] private WeaponData weapon;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;

        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null && weapon != null) spriteRenderer.color = weapon.color;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        WeaponHolder holder = other.GetComponentInParent<WeaponHolder>();
        if (holder == null) return;

        if (holder.AddWeapon(weapon)) Destroy(gameObject);
    }
}
