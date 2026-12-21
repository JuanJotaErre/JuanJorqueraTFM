using UnityEngine;

public class SwordPickup : MonoBehaviour
{

    [SerializeField] Sword sword;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        var inventory = collision.GetComponent<Inventory>();
        if (inventory)
        {
            var s = Instantiate(sword);
            var icon = GetComponent<SpriteRenderer>();
            inventory.ChangeSword(s, icon.sprite);
            Destroy(gameObject);
        }
    }

}
