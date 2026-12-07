using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{

    [SerializeField] private int keys;

    [SerializeField] private Sword sword;

    [SerializeField] private Bow bow;
    


    void Start()
    {
        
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

    public int GetKeys()
    {
        return keys;
    }

    public void ChangeSword(Sword sword)
    {
        this.sword = sword;
    }

    public Sword GetSword()
    {
        return sword;
    }

    public void ChangeBow(Bow bow)
    {
        this.bow = bow;
    }

    public Bow GetBow()
    {
        return bow;
    }

}
