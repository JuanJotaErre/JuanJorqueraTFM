using UnityEngine;

public class Key : MonoBehaviour
{

    

    public void OnTriggerEnter2D(Collider2D collision)
    {
        print("llave");
        var inventory = collision.GetComponent<Inventory>();
        if (inventory)
        {
            inventory.AddKey();
            Destroy(gameObject);
        }
    }

}
