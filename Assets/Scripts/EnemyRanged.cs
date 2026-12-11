using UnityEngine;

public class EnemyRanged : EnemyController
{

    [SerializeField]
    float minShotDelay = 2f;
    [SerializeField]
    float maxShotDelay = 5f;
    [SerializeField]
    float closeShotDelay = 1.5f;

    float nextShotTime;
    float nextCloseShotTime;
    AttackController weapon;

    protected override void Start()
    {
        base.Start();
        weapon = GetComponentInChildren<Bow>();
        NextShot();
    }

    protected override void LookForTarget()
    {
        if (weapon == null || actionState == ActionState.MOVING || Time.time < nextShotTime || !SeesTarget())
            return;

        if (Time.time >= (IsTargetClose() ? nextCloseShotTime : nextShotTime))
            state = EnemyState.ATTACK;
    }

    protected override void Attack()
    {
        state = EnemyState.PATROL;

        if (weapon == null || target == null)
            return;

        
        if (IsTargetClose())
        {
            movement.LookTowards(target.transform.position);
            weapon.Attack(movement.Facing());
        }
        else
        {
            var direction = VectorUtil.GetRandomDirection2D();
            movement.LookTowards(transform.position + (Vector3)(Vector2)direction);
            weapon.Attack(direction);
        }

        NextShot();
        StartPause();
    }

    private void NextShot()
    {
        nextShotTime = Time.time + Random.Range(minShotDelay, maxShotDelay);
        nextCloseShotTime = Time.time + closeShotDelay;
    }

    protected bool IsTargetClose()
    {
        return target != null
            && Vector3.Distance(target.lastValidPosition, transform.position) <= sightDistance/3f;
    }
}
