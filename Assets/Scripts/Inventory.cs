using UnityEngine;

public class Inventory : MonoBehaviour
{

    [SerializeField] private int keys;

    [SerializeField] private int arrows;

    [SerializeField] private Sword sword;

    [SerializeField] private Bow bow;

    private HUD hud;
    


    void Start()
    {
        hud = GameObject.FindGameObjectWithTag("HUD").GetComponent<HUD>();
        var s = GetComponentInChildren<Sword>();
        ChangeSword(s, s ? s.GetSprite().sprite : null);
        var b = GetComponentInChildren<Bow>();
        ChangeBow(b, b ? b.GetSprite().sprite : null);
        hud.SetKeys(keys);
        hud.SetArrows(arrows);
    }

    public void AddKey()
    {
        keys += 1;
        hud.SetKeys(keys);
    }

    public bool UseKey()
    {
        if (keys <= 0)
            return false;
        keys -= 1;
        hud.SetKeys(keys);
        return true;
    }

    public void AddArrows(int n)
    {
        arrows += n;
        hud.SetArrows(arrows);
    }

    public bool UseArrow()
    {
        if (arrows <= 0)
            return false;
        arrows -= 1;
        hud.SetArrows(arrows);
        return true;
    }

    public int GetKeys()
    {
        return keys;
    }

    public void ChangeSword(Sword sword, Sprite icon)
    {
        if(!sword) {
            hud.SetSword(null);
            return;
        }
        if(this.sword)
            Destroy(this.sword.gameObject);
        this.sword = sword;
        sword.transform.SetParent(transform);
        sword.transform.localPosition = new Vector3(0.5f,0.5f,0);
        hud.SetSword(icon);
    }

    public void AttackSword(Vector2Int direction)
    {
        if(sword)
            sword.Attack(direction);
    }

    public void ChangeBow(Bow bow, Sprite icon)
    {
        if(!bow){
            hud.SetBow(null);
            return;
        }
        if(this.bow)
            Destroy(this.bow.gameObject);
        this.bow = bow;
        bow.transform.SetParent(transform);
        bow.transform.localPosition = new Vector3(0.5f,0.5f,0);
        hud.SetBow(icon);
    }

    public void AttackBow(Vector2Int direction)
    {
        if(bow && UseArrow())
            bow.Attack(direction);
    }

}
