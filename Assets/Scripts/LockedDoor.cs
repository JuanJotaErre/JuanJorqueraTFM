using UnityEngine;
using UnityEngine.Tilemaps;

public class LockedDoor : MonoBehaviour
{
    Tilemap tilemap;

    void Start()
    {
        tilemap = GameObject.FindGameObjectWithTag("Environment").GetComponent<Tilemap>();
        var matrix = tilemap.GetTransformMatrix(Vector3Int.FloorToInt(transform.position));

        transform.rotation = matrix.rotation;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        print("toque");
        var inventory = collision.GetComponent<Inventory>();
        var used = inventory ? inventory.UseKey() : false;
        if(used)
        {
            print(transform.position);
            print(transform.up);

            tilemap.SetTile(Vector3Int.FloorToInt(transform.position), null);
            tilemap.SetTile(Vector3Int.FloorToInt(transform.position + transform.up), null);
        }
    }
}
