using UnityEngine;

public abstract class EnemyController : MonoBehaviour
{
    [SerializeField]
    protected EnemyState state;
    [SerializeField]
    protected ActionState actionState;
    [SerializeField]
    protected int strength = 1;
    [SerializeField]
    protected float sightDistance = 5f;
    [SerializeField]
    protected float minPause = .5f;
    [SerializeField]
    protected float maxPause = 1.5f;

    float pause;

    protected PlayerController target;
    protected Movement movement;

    protected virtual void Start()
    {
        state = EnemyState.PATROL;
        actionState = ActionState.STANDING;

        target = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();

        movement = GetComponent<Movement>();
        movement.move.AddListener(OnMove);
        movement.stop.AddListener(OnStop);
        movement.push.AddListener(OnPush);
    }

    protected virtual void Update()
    {
        switch (state)
        {
            case EnemyState.PATROL:
                Patrol();
                break;
            case EnemyState.CHASE:
                Chase();
                break;
            case EnemyState.ATTACK:
                Attack();
                break;
        }

        if (actionState == ActionState.MOVING)
            movement.MoveToTarget();
    }


    protected abstract void LookForTarget();


    protected virtual void Chase()
    {
        state = EnemyState.PATROL;
    }

    protected virtual void Attack()
    {
        state = EnemyState.PATROL;
    }

    private void Patrol()
    {
        LookForTarget();
        if (state != EnemyState.PATROL)
            return;

        switch (actionState)
        {
            case ActionState.STANDING:
                PatrolMove();
                break;
            case ActionState.PAUSE:
                Pause();
                break;
        }
    }

    protected virtual void PatrolMove()
    {
        movement.Move(VectorUtil.GetRandomDirection2D());
    }

    private void Pause()
    {
        pause -= Time.deltaTime;
        if (pause <= 0)
            actionState = ActionState.STANDING;
    }

    protected void StartPause()
    {
        actionState = ActionState.PAUSE;
        pause = Random.Range(minPause, maxPause);
    }

    protected bool SeesTarget()
    {
        return target != null
            && Vector3.Distance(target.lastValidPosition, transform.position) <= sightDistance;
    }

    public virtual void OnStop()
    {
        if (state == EnemyState.PATROL)
            StartPause();
        else
            actionState = ActionState.STANDING;
    }

    public virtual void OnMove()
    {
        actionState = ActionState.MOVING;
    }

    public virtual void OnPush()
    {
        actionState = ActionState.MOVING;
    }

    protected virtual void OnTriggerEnter2D(Collider2D collider)
    {
        Collide(collider);
    }

    protected virtual void OnTriggerStay2D(Collider2D collider)
    {
        Collide(collider);
    }

    private void Collide(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            collider.GetComponent<HealthController>().Damage(strength, gameObject);
            collider.GetComponent<Movement>().PushAwayFrom(gameObject);
        }
    }
}
