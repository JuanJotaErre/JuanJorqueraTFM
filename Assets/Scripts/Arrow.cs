using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

public class Arrow : MonoBehaviour
{

    public float speed = 2f;
    public int strength = 2;
    public float lifetime = 5f;

    public GameObject parent;

    public Tilemap environment;
 
    public bool firedByEnemy;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(parent != null && collision.transform.IsChildOf(parent.transform))
            return;


        if (firedByEnemy && collision.GetComponentInParent<EnemyController>() != null)
            return;

        var health = collision.GetComponent<HealthController>();
        if(health) health.Damage(strength, gameObject);
        var movement = collision.GetComponent<Movement>();
        if(movement) movement.PushTowards(transform.right);


        if (health || movement || collision.gameObject.CompareTag("Environment")) 
            Destroy(gameObject);
    }

}
