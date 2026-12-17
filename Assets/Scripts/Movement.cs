using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

public class Movement : MonoBehaviour
{

    [SerializeField]
    float speed = 5f;
    float actualSpeed = 5f;
    [SerializeField]
    int pushForce = 2;
    Vector3Int targetPosition;



    public UnityEvent stop;

    public UnityEvent move;
    public UnityEvent push;
    Vector2Int facing;

    static Tilemap tilemap;


    void Start()
    {
        actualSpeed = speed;
        if (!tilemap)
            tilemap = GameObject.FindGameObjectWithTag("Environment").GetComponent<Tilemap>();
    }



    public void Move(Vector2Int movement)
    {
        facing = movement;
        
        var nextPosition = Vector3Int.FloorToInt(transform.position + BuildVector(movement));
        
        if(IsFree(nextPosition))
        {
            targetPosition = nextPosition;
            move.Invoke();
        }
    }  

    private bool IsFree(Vector3Int nextPosition)
    {
        return !tilemap.HasTile(nextPosition);
    }

    public void MoveToTarget()
    {
        var currentPosition = transform.position;

        transform.position = Vector3.MoveTowards(currentPosition, targetPosition, Time.deltaTime * actualSpeed);
        if (transform.position == targetPosition)
        {
            actualSpeed = speed;
            stop.Invoke();
        }
    }

    Vector3Int BuildVector(Vector2Int vector)
    {
        return new Vector3Int(vector.x, vector.y, 0);
    }

    public void PushAwayFrom(GameObject pusher)
    {
        var direction = transform.position - pusher.transform.position;
        if(direction.sqrMagnitude < 0.1f)
        {
            direction = VectorUtil.GetRandomDirection();
        }
        PushTowards(direction);
    }

    public void PushTowards(Vector2 direction)
    {

        Vector3Int finalDirection;
        if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
        {
            finalDirection = new Vector3Int((int)Mathf.Sign(direction.x), 0, 0);
        }
        else
        {
            finalDirection = new Vector3Int(0, (int)Mathf.Sign(direction.y), 0);
        }

        Push(finalDirection);

    }

    private void Push(Vector3Int direction)
    {

        if (direction == Vector3Int.zero)
            return;

        var selectedDirection = direction;

        var current = Vector3Int.RoundToInt(transform.position);

        if (!IsFree(current + direction))
        {
            var perpendicular1 = new Vector3Int(-direction.y, direction.x, 0);

            var perpendicular2 = new Vector3Int(direction.y, -direction.x, 0);

            if (IsFree(current + perpendicular1))
            {
                selectedDirection = perpendicular1;
            }
            else if (IsFree(current + perpendicular2))
            {
                selectedDirection = perpendicular2;
            }
            else
            {
                return;
            }
        }

        facing = (Vector2Int)(-selectedDirection);

        Vector3Int destination = current;

        for (int i = 0; i < pushForce; i++)
        {
            Vector3Int next = destination + selectedDirection;

            if (!IsFree(next))
                break;

            destination = next;
        }

        if (destination == targetPosition)
            return;

        targetPosition = destination;
        actualSpeed = speed * 3;
        push.Invoke();
    }

    public bool MoveTo(Vector3Int destination)
    {
        if (!IsFree(destination))
            return false;

        targetPosition = destination;
        return true;
    }

    public void LookTowards(Vector3 position)
    {
        var direction = position - transform.position;
        var x = direction.x;
        var y = direction.y;

        if (x == 0 && y == 0)
            return;
            
        if(math.abs(x) >= math.abs(y))
        {
            facing = new Vector2Int((int)Math.Floor(x/Math.Abs(x)), 0);
        } else
        {
            facing = new Vector2Int(0, (int)Math.Floor(y/Math.Abs(y)));
        }
    }

    public Vector2Int Facing()
    {
        return facing;
    }
}
