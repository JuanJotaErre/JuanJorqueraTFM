using UnityEngine;

public class HealItem : MonoBehaviour
{


    [SerializeField]
    int healStrength = 1;
    


    void OnTriggerEnter2D(Collider2D collider)
    {
        Collide(collider);
    }


    void Collide(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        {
            collider.GetComponent<HealthController>().Heal(healStrength);
            Destroy(gameObject);
        }
    }
}
