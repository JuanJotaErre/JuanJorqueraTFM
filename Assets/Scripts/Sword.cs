using UnityEngine;

public class Sword : AttackController
{

    [SerializeField]
    float attackTime = .4f;

    [SerializeField]
    float cooldown = .3f;

    float lastAttack = 0;
    float lastCooldown = 0;

    protected override void Start()
    {
        base.Start();

    }

    void Update()
    {
        if(sprite.activeSelf && Time.time - lastAttack > attackTime)
        {
            sprite.SetActive(false);
            lastCooldown = Time.time;
        }
    }


    public override void Attack(Vector2Int direction)
    {
        if(!sprite.activeSelf && Time.time - lastCooldown > cooldown) {
            float angle = GetAngle(direction);

            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            sprite.SetActive(true);
            lastAttack = Time.time;
        }
    }

    protected override void Collide(Collider2D collision)
    {
        if(sprite.activeSelf && collision.gameObject != parent)
        {
            var health = collision.GetComponent<HealthController>();
            if(health) health.Damage(strength, gameObject);
            var movement = collision.GetComponent<Movement>();
            if(movement) movement.PushAwayFrom(parent.gameObject);
        }
    }


}
