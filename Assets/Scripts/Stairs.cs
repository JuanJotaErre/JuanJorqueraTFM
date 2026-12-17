using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

public class Stairs : MonoBehaviour
{
    [SerializeField] Stairs destination;

    private Movement player;

    private Vector3Int stairsPos;
    private Vector3Int destinationPos;

    void Start()
    {
        stairsPos = Vector3Int.FloorToInt(transform.position);
        destinationPos = Vector3Int.FloorToInt(destination.transform.position);
    }

    void OnStop()
    {
        if(!player)
            return;

        var playerPos = Vector3Int.RoundToInt(player.transform.position);
        
        if(playerPos != stairsPos)
            return;

        player.GetComponent<PlayerController>().Teleport(destinationPos);
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.CompareTag("Player"))
            return;
        var player = collision.GetComponent<Movement>();
        if(player)
        {
            this.player = player;
            player.stop.AddListener(OnStop);
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if(!collision.CompareTag("Player"))
            return;
        var player = collision.GetComponent<Movement>();
        if(player)
        {
            this.player = null;
            player.stop.RemoveListener(OnStop);
        }
    }
            
}
