using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

public class Stairs : MonoBehaviour
{
    [SerializeField] Vector3Int destination;


    void OnTriggerStay2D(Collider2D collision)
    {
        if(!collision.CompareTag("Player"))
            return;
        var player = collision.GetComponent<PlayerController>();
        if(player && player.GetState().Equals(ActionState.STANDING)) 
            player.transform.position = destination;
    }

}
