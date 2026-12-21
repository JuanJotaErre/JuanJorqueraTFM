using System.Collections;
using UnityEngine;

public class EnemyBoss : EnemyController
{


    [SerializeField] Vector2 roomMin;
    [SerializeField] Vector2 roomMax;   

    
    [SerializeField] float minChaseDelay = 3f;
    [SerializeField] float maxChaseDelay = 6f;
    [SerializeField] float alignTolerance = 1f;      
    [SerializeField] float alignTimeout = 4f;        

    
    
    [SerializeField] float meleeRange = 4f; 
    [SerializeField] float preattackTime = .5f;   
    [SerializeField] int projectileCount = 3;
    [SerializeField] float projectileTime = .7f;    
    [SerializeField] float recoveryTime = 1f; 

    
    [SerializeField] float behindMargin = 0f;


    const float Epsilon = .01f;

    Vector2Int patrolDirection = Vector2Int.up;
    float homeX;
    float otherX;
    float switchTargetX;
    bool switching;
    float nextTrackTime;
    float alignDeadline;
    bool attacking;

    Sword sword;
    Bow bow;
    SpriteRenderer sr;
    bool currentFlip = false;
    BoxCollider2D[] colliders;
    BoxCollider2D swordCollider;

    [SerializeField] Sprite chargingSprite;
    [SerializeField] Sprite attackingSprite;
    [SerializeField] Sprite shootingSprite;
    Sprite regularSprite;

    float attackDuration;


    float MinX => roomMin.x + 2;
    float MaxX => roomMax.x - 2;
    float MinY => roomMin.y + 2;
    float MaxY => roomMax.y - 2;

    int Side => transform.position.x > (homeX + otherX) / 2f ? 1 : -1;

    protected override void Start()
    {
        base.Start();

        homeX = Mathf.Clamp(transform.position.x, MinX, MaxX);
        otherX = Mathf.Clamp(roomMin.x + roomMax.x - homeX, MinX, MaxX);   // lado simétrico

        sword = GetComponentInChildren<Sword>();
        bow = GetComponentInChildren<Bow>();
        sr = GetComponentInChildren<SpriteRenderer>();
        regularSprite = sr.sprite;
        attackDuration = sword.attackTime;

        colliders = GetComponents<BoxCollider2D>();
        swordCollider = sword.GetComponent<BoxCollider2D>();
        NextChase();
    }

    protected override void Update()
    {
        base.Update();
        LookAtTarget();
    }

    private void LookAtTarget()
    {
        if(target == null)
            return;

        var diffX = target.lastValidPosition.x - transform.position.x;

        Flip(diffX > 0);
    }

    private void Flip(bool flip)
    {
        if (currentFlip == flip)
            return;

        currentFlip = flip;

        sr.flipX = flip;
        sword.GetSprite().flipY = !flip;

        foreach(var collider in colliders)
        {
            collider.offset = new Vector2(-collider.offset.x, collider.offset.y);
        }
        swordCollider.offset = new Vector2(swordCollider.offset.x, -swordCollider.offset.y);
    }

    protected override void PatrolMove()
    {
        if (!TryMove(patrolDirection))
            patrolDirection = patrolDirection == Vector2Int.up ? Vector2Int.down : Vector2Int.up;
    }


    protected override void LookForTarget()
    {
        if (target == null || actionState == ActionState.MOVING)
            return;

        if (IsTargetBehind() && transform.position.y > MinY)
        {
            StartSideSwitch();
            return;
        }

        if (Time.time < nextTrackTime)
            return;

        state = EnemyState.CHASE;
        actionState = ActionState.STANDING;
        alignDeadline = Time.time + alignTimeout;
    }



    protected override void Chase()
    {
        if (target == null)
        {
            state = EnemyState.PATROL;
            return;
        }

        if (switching)
        {
            SwitchSide();
            return;
        }

        if (actionState != ActionState.STANDING)
            return;

        var targetY = Mathf.Clamp(target.lastValidPosition.y, MinY, MaxY);
        var dy = targetY - transform.position.y;

        if (Mathf.Abs(dy) <= alignTolerance || Time.time > alignDeadline || !TryMove(dy > 0 ? Vector2Int.up : Vector2Int.down))
        {
            state = EnemyState.ATTACK;
            return;
        }

        movement.Move(dy > 0 ? Vector2Int.up : Vector2Int.down);
    }



    protected override void Attack()
    {
        if (attacking)
            return;

        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        attacking = true;

        if (target != null)
        {
            if (IsTargetClose())
                yield return SwordAttack();
            else
                yield return BowAttack();
        }

        yield return new WaitForSeconds(recoveryTime);

        attacking = false;
        state = EnemyState.PATROL;
        StartPause();
        NextChase();
    }

    IEnumerator SwordAttack()
    {
        sr.sprite = chargingSprite;
        yield return new WaitForSeconds(preattackTime);

        if (target != null && sword != null) {
            sr.sprite = attackingSprite;
            sword.Attack(VectorToTarget());
            yield return new WaitForSeconds(attackDuration);
        }
        sr.sprite = regularSprite;
    }

    IEnumerator BowAttack()
    {
        sr.sprite = shootingSprite;
        yield return new WaitForSeconds(preattackTime);
        for (int i = 0; i < projectileCount; i++)
        {
            if (target == null || bow == null)
                break;

            bow.Attack(VectorToTarget());
            yield return new WaitForSeconds(projectileTime);
        }
        sr.sprite = regularSprite;
        yield break;
    }   

    Vector2Int VectorToTarget()
    {
        return target.lastValidPosition.x > transform.position.x ? Vector2Int.right : Vector2Int.left;
    } 
    
    bool IsTargetBehind()
    {
        return (target.lastValidPosition.x - transform.position.x) * Side > behindMargin;
    }

    void StartSideSwitch()
    {
        switching = true;
        switchTargetX = Side > 0 ? otherX : homeX;
        state = EnemyState.CHASE;
        actionState = ActionState.STANDING;
    }    
    
    void SwitchSide()
    {
        if (actionState != ActionState.STANDING)
            return;

        var dx = switchTargetX - transform.position.x;

        if (Mathf.Abs(dx) <= .5f || !TryMove(dx > 0 ? Vector2Int.right : Vector2Int.left))
        {
            switching = false;
            state = EnemyState.PATROL;
            StartPause();
            nextTrackTime = Time.time + .5f;
            return;
        }
    }

    bool IsTargetClose()
    {
        return Mathf.Abs(target.lastValidPosition.x - transform.position.x) <= meleeRange;
    }

    void NextChase()
    {
        var delay = Random.Range(minChaseDelay, maxChaseDelay);

        if (target != null && IsTargetClose())
            delay *= .5f;

        nextTrackTime = Time.time + delay;
    }


    bool CanMove(Vector2Int direction)
    {
        var p = (Vector2)transform.position + direction;   // un paso = 1 casilla
        return p.x >= MinX - Epsilon && p.x <= MaxX + Epsilon
            && p.y >= MinY - Epsilon && p.y <= MaxY + Epsilon;
    }

    bool TryMove(Vector2Int direction)
    {
        if (!CanMove(direction))
            return false;

        movement.Move(direction);
        return true;
    }
}