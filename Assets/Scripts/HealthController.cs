using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

public class HealthController : MonoBehaviour
{

    [SerializeField]
    public int maxHealth = 10;
    
    public int currentHealth;

    public UnityEvent<int> healthChange = new UnityEvent<int>();
    
    [SerializeField]
    Dictionary<GameObject, float> drops;

    bool invincible = false;

    float lastDamage = -1;
    float lastFlashing = -1;
    [SerializeField] float invicibilitySeconds = 1f;
    float flashingSeconds = 0.2f;

    GameObject sprite;

    HUD hud;


    void Start()
    {
        currentHealth = maxHealth;
        sprite = GetSprite();
        hud = GameObject.FindGameObjectWithTag("HUD").GetComponent<HUD>();
    }

    private GameObject GetSprite()
    {
        foreach (Transform child in transform)
        {
            if(child.CompareTag("Sprite"))
                return child.gameObject;
        }
        return null;
    }

    void Update()
    {
        if(invincible)
        {
            invincible = CheckInvincible();
            Flash();
        }
    }


    public void Damage(int strength)
    {
        if(!invincible)
        {
            currentHealth -= strength;
            invincible = true;
            lastDamage = Time.time;
            lastFlashing = Time.time;

            CheckHealth();

            healthChange.Invoke(currentHealth);
            
        }
    }

    private void CheckHealth()
    {
        if(currentHealth <= 0)
        {
            if(gameObject.CompareTag("Player"))
            {
                gameObject.GetComponent<PlayerController>().TeleportToStartPosition();
                currentHealth = 3;
            } else if(gameObject.CompareTag("Boss")) {
                Drop();
                hud.RollCredits();
                Destroy(gameObject);

            } else {
                Drop();
                Destroy(gameObject);
            }
        }
    }

    private void Drop()
    {
        var r = Random.Range(0f, 1f);
        var current = 0f;
        foreach(var entry in drops)
        {
            current += entry.Value;
            if(current >= r)
            {
                Instantiate(entry.Key, sprite.transform.position, Quaternion.identity, null);
                break;
            }
        }
    }

    internal void Heal(int healStrength)
    {
        if(currentHealth != maxHealth)
            currentHealth += healStrength;
            healthChange.Invoke(currentHealth);
    }

    private void Flash()
    {
        if (Time.time - lastFlashing < flashingSeconds)
        {
            sprite.SetActive(!sprite.activeSelf);
            lastFlashing = Time.time;
        }
        if(!invincible)
        {
            sprite.SetActive(true);
        }
    }

    private bool CheckInvincible()
    {
        return Time.time - lastDamage <= invicibilitySeconds;
    }
}
