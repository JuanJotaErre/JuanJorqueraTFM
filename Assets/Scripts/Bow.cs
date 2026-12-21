using UnityEngine;
using UnityEngine.Tilemaps;

public class Bow : AttackController
{

    [SerializeField]
    float speed = 2f;

    [SerializeField]
    float cooldown = .6f;
    float lastCooldown = 0;

    [SerializeField]
    Arrow arrow;

    bool enemyBow;

    protected override void Start()
    {
        base.Start();

        enemyBow = parent != null && parent.GetComponentInParent<EnemyController>() != null;
        arrow = Instantiate(arrow,transform);
        arrow.gameObject.SetActive(false);
        arrow.speed = speed;
        arrow.strength = strength;
        arrow.parent = parent;
        arrow.firedByEnemy = enemyBow;
        arrow.environment = GameObject.FindGameObjectWithTag("Environment").GetComponent<Tilemap>();
    }

    public override void Attack(Vector2Int direction)
    {
        if(Time.time - lastCooldown > cooldown) {
            var angle = GetAngle(direction);
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            var shot = Instantiate(arrow, sprite.transform.position, transform.rotation);
            shot.gameObject.SetActive(true);
            lastCooldown = Time.time;
            sprite.gameObject.SetActive(true);
            Invoke(nameof(HideSprite), cooldown);
        }
    }

    void HideSprite()
    {
        sprite.gameObject.SetActive(false);
    }

    protected override void Collide(Collider2D collision)
    {
    }


}
