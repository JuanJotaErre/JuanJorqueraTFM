using System;
using System.Data;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{

    [SerializeField] private int keys;

    [SerializeField] private int arrows;

    [SerializeField] private Sword sword;

    [SerializeField] private Bow bow;
    


    void Start()
    {
        ChangeSword(GetComponentInChildren<Sword>());
        ChangeBow(GetComponentInChildren<Bow>());
    }

    public void AddKey()
    {
        keys += 1;
    }

    public bool UseKey()
    {
        if (keys <= 0)
            return false;
        keys -= 1;
        return true;
    }

    public void AddArrows(int n)
    {
        arrows += n;
    }

    public bool UseArrow()
    {
        if (arrows <= 0)
            return false;
        arrows -= 1;
        return true;
    }

    public int GetKeys()
    {
        return keys;
    }

    public void ChangeSword(Sword sword)
    {
        if(!sword)
            return;
        if(this.sword)
            Destroy(this.sword.gameObject);
        this.sword = sword;
        sword.transform.SetParent(transform);
        sword.transform.localPosition = new Vector3(0.5f,0.5f,0);
    }

    public void AttackSword(Vector2Int direction)
    {
        if(sword)
            sword.Attack(direction);
    }

    public void ChangeBow(Bow bow)
    {
        if(!bow)
            return;
        if(this.bow)
            Destroy(this.bow.gameObject);
        this.bow = bow;
        bow.transform.SetParent(transform);
        bow.transform.localPosition = new Vector3(0.5f,0.5f,0);
    }

    public void AttackBow(Vector2Int direction)
    {
        if(bow && UseArrow())
            bow.Attack(direction);
    }

}
