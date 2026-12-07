using System;
using UnityEngine;

public abstract class AttackController : MonoBehaviour
{
    
    [SerializeField]
    protected int strength = 2;
    
    protected GameObject parent;

    protected GameObject sprite;

    public abstract void Attack(Vector2Int direction);

    protected abstract void Collide(Collider2D collision);

    protected virtual void Start()
    {
        parent =  transform.parent.gameObject;
        sprite = GetComponentInChildren<SpriteRenderer>().gameObject;
        sprite.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Collide(collision);
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        Collide(collision);
    }

    protected float GetAngle(Vector2Int direction)
    {
        if(Math.Abs(direction.x) >=  Math.Abs(direction.y))
        {
            direction.y = 0;
        } else
        {
            direction.x = 0;
        }
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

}
