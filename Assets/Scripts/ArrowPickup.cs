using UnityEngine;

public class ArrowPickup : MonoBehaviour
{



    void OnTriggerEnter2D(Collider2D collision)
    {
        var inventory = collision.GetComponent<Inventory>();
        if (inventory)
        {
            inventory.AddArrows(2);
            Destroy(gameObject);
        }
    }

}
