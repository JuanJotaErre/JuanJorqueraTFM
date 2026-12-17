using System.Collections;
using UnityEngine;

public class EnemyBoss : EnemyController
{


    [SerializeField]
    Vector2 roomMin;
    [SerializeField]
    Vector2 roomMax;   

    [Header("Seguimiento")]
    [SerializeField]
    float minTrackDelay = 3f;
    [SerializeField]
    float maxTrackDelay = 6f;
    [SerializeField]
    float alignTolerance = 1f;      
    [SerializeField]
    float alignTimeout = 4f;        

    [Header("Ataque")]
    [SerializeField]
    float meleeRange = 4f; 
    float swordWindup = .5f;   
    [SerializeField]
    int burstCount = 3;
    [SerializeField]
    float burstInterval = .7f;    
    [SerializeField]
    float recoveryTime = 1f; 

    [Header("Cambio de lado")] 
    [SerializeField]
    float behindMargin = 0f;         
    [SerializeField]
    float switchTimeout = 6f;


    const float Epsilon = .01f;

    Vector2Int patrolDirection = Vector2Int.up;
    float homeX;
    float otherX;
    float switchTargetX;
    float switchDeadline;
    bool switching;
    float nextTrackTime;
    float alignDeadline;
    bool attacking;

    AttackController sword;
    AttackController bow;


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
        ScheduleNextTrack();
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

        if (IsTargetBehind())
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
                yield return RangedBurst();
        }

        yield return new WaitForSeconds(recoveryTime);

        attacking = false;
        state = EnemyState.PATROL;
        StartPause();
        ScheduleNextTrack();
    }

    IEnumerator SwordAttack()
    {
        movement.LookTowards(target.transform.position);
        yield return new WaitForSeconds(swordWindup);

        if (target == null || sword == null)
            yield break;

        movement.LookTowards(target.transform.position);
        sword.Attack(movement.Facing());
    }

    IEnumerator RangedBurst()
    {
        for (int i = 0; i < burstCount; i++)
        {
            if (target == null || bow == null)
                yield break;

            movement.LookTowards(target.transform.position);
            bow.Attack(movement.Facing());
            yield return new WaitForSeconds(burstInterval);
        }
    }    
    
    bool IsTargetBehind()
    {
        return (target.lastValidPosition.x - transform.position.x) * Side > behindMargin;
    }

    void StartSideSwitch()
    {
        switching = true;
        switchTargetX = Side > 0 ? otherX : homeX;
        switchDeadline = Time.time + switchTimeout;
        state = EnemyState.CHASE;
        actionState = ActionState.STANDING;
    }    
    
    void SwitchSide()
    {
        if (actionState != ActionState.STANDING)
            return;

        var dx = switchTargetX - transform.position.x;

        if (Mathf.Abs(dx) <= .5f || Time.time > switchDeadline || !TryMove(dx > 0 ? Vector2Int.right : Vector2Int.left))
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

    void ScheduleNextTrack()
    {
        var delay = Random.Range(minTrackDelay, maxTrackDelay);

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