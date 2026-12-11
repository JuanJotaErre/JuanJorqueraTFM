using System.Collections.Generic;
using UnityEngine;

public class EnemyChaser : EnemyController
{
    AStarPathFinding pathFinding;
    List<Node> path = new List<Node>();
    Vector3Int lastPathCalculated;
    AttackController weapon;

    protected override void Start()
    {
        base.Start();
        pathFinding = AStarPathFinding.instance;
        weapon = GetComponentInChildren<Sword>();
    }

    protected override void LookForTarget()
    {
        if (!SeesTarget())
            return;

        CalculatePath();

        if (path.Count < sightDistance * 2)
        {
            state = EnemyState.CHASE;
            actionState = ActionState.STANDING;
        }
    }

    protected override void Chase()
    {
        if (!SeesTarget())
        {
            state = EnemyState.PATROL;
            return;
        }

        if (actionState != ActionState.STANDING)
            return;

        CalculatePath();

        if (path.Count == 0)
            return;

        if (path.Count == 2 && weapon != null)
        {
            state = EnemyState.ATTACK;
            return;
        }

        if (movement.MoveTo(path[0].GetPosition()))
        {
            path.RemoveAt(0);
            actionState = ActionState.MOVING;
        }
        else
        {
            path.Clear();
        }
    }

    protected override void Attack()
    {
        state = EnemyState.PATROL;

        if (weapon == null || target == null)
            return;

        movement.LookTowards(target.transform.position);
        weapon.Attack(movement.Facing());
    }

    private void CalculatePath()
    {
        if (path.Count == 0 || lastPathCalculated != target.lastValidPosition)
        {
            path = pathFinding.GeneratePath(
                Vector3Int.FloorToInt(transform.position),
                Vector3Int.FloorToInt(target.lastValidPosition));
            lastPathCalculated = target.lastValidPosition;
        }
    }

    public override void OnMove()
    {
        base.OnMove();
        if (state == EnemyState.CHASE && path.Count > 0)
            path.RemoveAt(0);
    }

    public override void OnPush()
    {
        base.OnPush();
        path.Clear();
    }
}