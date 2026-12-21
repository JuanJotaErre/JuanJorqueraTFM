using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] HealthController player;
    [SerializeField] Image heartPrefab;         
    [SerializeField] Transform heartsContainer; 

    [SerializeField] Image swordIcon;
    [SerializeField] Image bowIcon;

    [SerializeField] TMP_Text arrows;
    [SerializeField] TMP_Text keys;



    [SerializeField] bool shaderActive = false;
    [SerializeField] ScriptableRendererData rendererData;
    [SerializeField] PixelPerfectCamera shaderCamera;


    [SerializeField] GameObject credits;
    
    InputAction ShaderAction;
    InputAction CloseAction;

    ScriptableRendererFeature shader;

    readonly List<Image> hearts = new();

    void Start()
    {
        for (int i = 0; i < player.maxHealth; i++)
        {
            var h = Instantiate(heartPrefab, heartsContainer);
            hearts.Add(h);
        }
        OnHealthChange(player.maxHealth);
        player.healthChange.AddListener(OnHealthChange);
        ShaderAction = InputSystem.actions.FindAction("ToggleShader");
        CloseAction = InputSystem.actions.FindAction("Close");
        GetShader();
        credits.SetActive(false);
    }    
    
    void Update()
    {

        if(ShaderAction.WasPressedThisFrame())
        {
            ToggleShaders();
        } else if(CloseAction.WasPressedThisFrame())
        {
            print("Closing");
            Application.Quit();
        }


    }

    void OnHealthChange(int health)
    {
        for (int i = 0; i < hearts.Count; i++)
            hearts[i].color = i < health ? Color.white : Color.black;
    }

    public void SetSword(Sprite sprite) => SetIcon(swordIcon, sprite);
    public void SetBow(Sprite sprite)   => SetIcon(bowIcon, sprite);
    public void SetArrows(int n)        => arrows.text = n.ToString();
    public void SetKeys(int n)          => keys.text = n.ToString();

    static void SetIcon(Image img, Sprite s)
    {
        img.enabled = s != null; 
        img.sprite = s;
    }
    
    private void GetShader()
    {
        foreach(var f in rendererData.rendererFeatures)
        {
            if(f is FullScreenPassRendererFeature)
            {
                shader = f;
                break;
            }
        }
        shader.SetActive(shaderActive);
        shaderCamera.enabled = shaderActive;
    }

    private void ToggleShaders()
    {
        shader.SetActive(!shader.isActive);
        shaderCamera.enabled = shader.isActive;
    }

    internal void RollCredits()
    {
        StartCoroutine(EnableCredits());
    }

    IEnumerator EnableCredits()
    {
        yield return new WaitForSeconds(2);
        credits.SetActive(true);
    }
}