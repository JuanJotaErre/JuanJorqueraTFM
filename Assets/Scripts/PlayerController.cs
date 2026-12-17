using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    InputAction moveAction;
    InputAction AttackAction;
    InputAction SecondaryAction;
    
    [SerializeField]
    ActionState state;

    Movement movement;

    bool lastMovementAxisX = false;
    public Vector3Int lastValidPosition;

    public Collider2D collider;

    Inventory inventory;

    private Vector3 startPosition;


    void Start()
    {
        state = ActionState.STANDING;
        moveAction = InputSystem.actions.FindAction("Move");
        AttackAction = InputSystem.actions.FindAction("Attack");
        SecondaryAction = InputSystem.actions.FindAction("Secondary");
        transform.position = Vector3Int.FloorToInt(transform.position);
        startPosition = transform.position;
        lastValidPosition = Vector3Int.FloorToInt(transform.position);
        movement = GetComponent<Movement>();
        inventory = GetComponentInChildren<Inventory>();
        movement.move.AddListener(OnMove);
        movement.stop.AddListener(OnStop);
        movement.push.AddListener(OnMove);
    }

    // Update is called once per frame
    void Update()
    {
        if(state.Equals(ActionState.STANDING) && moveAction.IsPressed())
        {
            var moveValue = GetMoveValue();
            if (moveValue.magnitude > 0) {
                movement.Move(moveValue);
            }
        } else if(state.Equals(ActionState.MOVING))
        {
            movement.MoveToTarget();
        }
        CheckAttack();
    }

    private void CheckAttack()
    {
        if(AttackAction.WasPressedThisFrame())
        {
            inventory.AttackSword(movement.Facing());
        }
        if(SecondaryAction.WasPressedThisFrame())
        {
            inventory.AttackBow(movement.Facing());
        }
    }

    private Vector2Int GetMoveValue()
    {
        var rawValue = moveAction.ReadValue<Vector2>();
        
        var x = rawValue.x;
        var y = rawValue.y;
        var vector = new Vector2();
        if(Math.Abs(x) == Math.Abs(y))
        {
            if(lastMovementAxisX)
            {
                vector.y = y;
            } else
            {
                vector.x = x;
            }
        }
        else if(Math.Abs(x) > Math.Abs(y))
        {
            vector.x = x;
            lastMovementAxisX = true;
        } else
        {
            vector.y = y;
            lastMovementAxisX = false;
        }
        return Vector2Int.FloorToInt(vector.normalized);
    }

    public void OnStop()
    {
        state = ActionState.STANDING;

        lastValidPosition = Vector3Int.FloorToInt(transform.position);
    }

    public void OnMove()
    {
        state = ActionState.MOVING;
    }

    public ActionState GetState()
    {
        return state;
    }


    internal void TeleportToStartPosition()
    {
        Teleport(Vector3Int.FloorToInt(startPosition));
    }

    internal void Teleport(Vector3Int destination)
    {
        transform.position = destination;
        lastValidPosition = destination;
    }
}
