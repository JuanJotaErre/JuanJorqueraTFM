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
            inventory.ChangeSword(s);
            Destroy(gameObject);
        }
    }

}
