using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyController : MonoBehaviour
{


    [SerializeField]
    EnemyType type = EnemyType.RANDOM;
    [SerializeField]
    EnemyState state;
    [SerializeField]
    ActionState actionState;
    [SerializeField]
    int strength = 1;
    [SerializeField]
    float sightDistance = 5f;
    [SerializeField]
    float minPause = .5f;
    [SerializeField]
    float maxPause = 1.5f;
    float pause;
    [SerializeField]
    PlayerController target;
    
    AStarPathFinding pathFinding;

    List<Node> path = new List<Node>();
    Vector3Int lastPathCalculated;

    Movement movement;

    AttackController weapon;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        state = EnemyState.PATROL;
        actionState = ActionState.STANDING;

        pathFinding = AStarPathFinding.instance;
        movement = GetComponent<Movement>();
        movement.push.AddListener(OnPush);

        weapon = GetComponentInChildren<AttackController>();
    }

    // Update is called once per frame
    void Update()
    {

        switch(state)
        {
            case EnemyState.PATROL: 
                Patrol();
                break;
            case EnemyState.CHASE:
                CheckTargetDistanceAndChase();
                break;
            case EnemyState.ATTACK:
                Attack();
                break;
        }

        if(actionState.Equals(ActionState.MOVING))
            movement.MoveToTarget();
    }

    private void Patrol()
    {
        if(type.Equals(EnemyType.CHASER))
            CheckTarget();
        if(!state.Equals(EnemyState.PATROL))
            return;

        switch (actionState)
        {
            case ActionState.STANDING:
                MoveRandom();
                break;
            case ActionState.PAUSE:
                Pause();
                break;
            case ActionState.MOVING:
                break;
        }
    }

    private void MoveRandom()
    {
        movement.Move(VectorUtil.GetRandomDirection2D());
    }

    private void Pause()
    {
        pause = pause - Time.deltaTime;
        if (pause <= 0)
            actionState = ActionState.STANDING;
    }

    private void CheckTarget()
    {
        if (SeesTarget())
        {
            CalculatePath();

            if(path.Count < sightDistance*2)
            {
                state = EnemyState.CHASE;
                actionState = ActionState.STANDING;
            }
        }
    }


    private void CheckTargetDistanceAndChase()
    {
        if(target == null)
            return;

        if (SeesTarget())
        {
            Chase();
        }
        else
        {
            state = EnemyState.PATROL;
        }
    }

    private void Chase()
    {
        if(!actionState.Equals(ActionState.STANDING))
            return;
        
        
        CalculatePath();
        
        if(path == null || path.Count <= 0)
            return;

        if(path.Count == 2 && weapon != null)
        {
            state = EnemyState.ATTACK;
            return;
        }
        
        var moved = movement.MoveTo(path.First().GetPosition());
        if(moved) {
            path.RemoveAt(0);
            actionState = ActionState.MOVING;
        } else
        {
            path.Clear();
        }
        
    }

    private void CalculatePath()
    {
        if(lastPathCalculated != target.lastValidPosition || path.Count == 0)
        {
            path = pathFinding.GeneratePath(Vector3Int.FloorToInt(transform.position), Vector3Int.FloorToInt(target.lastValidPosition));
            lastPathCalculated = target.lastValidPosition;
        }
    }


    private void Attack()
    {
        state = EnemyState.PATROL;
        if(weapon == null)
            return;
        
        movement.LookTowards(target.transform.position);
        weapon.Attack(movement.Facing());

    }


    private bool SeesTarget()
    {
        return Vector3.Distance(target.lastValidPosition, transform.position) <= sightDistance;
    }


    public void OnStop()
    {
        if (state == EnemyState.PATROL)
        {
            actionState = ActionState.PAUSE;
            pause = UnityEngine.Random.Range(minPause, maxPause);
        } else
        {
            actionState = ActionState.STANDING;            
        }

    }

    public void OnMove()
    {
        actionState = ActionState.MOVING;
        if(state.Equals(EnemyState.CHASE) && path.Count > 0)
        {
            path.RemoveAt(0);
        }
    }
    public void OnPush()
    {
        actionState = ActionState.MOVING;
        path.Clear();
    }



    void OnTriggerEnter2D(Collider2D collider)
    {
        Collide(collider);
    }

    void OnTriggerStay2D(Collider2D collider)
    {
        Collide(collider);
    }

    void Collide(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        {
            collider.GetComponent<HealthController>().Damage(strength, gameObject);
            collider.GetComponent<Movement>().PushAwayFrom(gameObject);
        }
    }
}
