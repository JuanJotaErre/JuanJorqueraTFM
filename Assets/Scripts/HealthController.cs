using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthController : MonoBehaviour
{

    [SerializeField]
    public int maxHealth = 10;
    
    public int currentHealth;

    bool invincible = false;

    float lastDamage = -1;
    float lastFlashing = -1;
    float invicibilitySeconds = 1f;
    float flashingSeconds = 0.2f;

    GameObject sprite;

    void Start()
    {
        currentHealth = maxHealth;
        sprite = GetSprite();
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


    public void Damage(int strength, GameObject collider)
    {
        if(!invincible)
        {
            currentHealth -= strength;
            invincible = true;
            lastDamage = Time.time;
            lastFlashing = Time.time;

            CheckHealth();
            
        }
    }

    private void CheckHealth()
    {
        if(currentHealth <= 0)
        {
            if(gameObject.CompareTag("Player"))
            {
                SceneManager.LoadScene("MainScene");
            }
            Destroy(gameObject);
        }
    }

    internal void Heal(int healStrength)
    {
        if(currentHealth != maxHealth)
            currentHealth += healStrength;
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
