using UnityEngine;

public class BowPickup : MonoBehaviour
{

    [SerializeField] Bow bow;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        var inventory = collision.GetComponent<Inventory>();
        if (inventory)
        {
            var b = Instantiate(bow);
            var icon = GetComponent<SpriteRenderer>();
            inventory.ChangeBow(b, icon.sprite);
            inventory.AddArrows(10);
            Destroy(gameObject);
        }
    }

}
