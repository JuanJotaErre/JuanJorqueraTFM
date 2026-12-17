
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AdaptivePerformance.Provider;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{

    [SerializeField] HealthController player;

    [SerializeField] GameObject healthPrefab;

    [SerializeField] float healthSpacing = 100;

    [SerializeField] bool shaderActive = true;
    [SerializeField] ScriptableRendererData rendererData;
    [SerializeField] PixelPerfectCamera shaderCamera;

    List<GameObject> hearts = new List<GameObject>();
    
    InputAction ShaderAction;

    ScriptableRendererFeature shader;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FillHealthBar();
        ShaderAction = InputSystem.actions.FindAction("ToggleShader");
        GetShader();
        player.healthChange.AddListener(OnHealthChange);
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

    private void FillHealthBar()
    {
        var health = player.maxHealth;
        for(int i = 0; i < health; i++)
        {
            var position2 = new Vector3(i*healthSpacing, 0, 0);
            var obj2 = Instantiate(healthPrefab, transform);
            obj2.transform.localPosition = position2;
            obj2.GetComponent<Image>().color = Color.black;
            
            var position = new Vector3(i*healthSpacing, 0, 1);
            var obj = Instantiate(healthPrefab, transform);
            obj.transform.localPosition = position;
            hearts.Add(obj);
        }
    }

    // Update is called once per frame
    void Update()
    {

        if(ShaderAction.WasPressedThisFrame())
        {
            ToggleShaders();
        }

    }

    void OnHealthChange(int health)
    {
        for(int i = 0; i < hearts.Count; i++)
        {
            var heart = hearts[i];
            if (i < health)
            {
                heart.SetActive(true);
            } else
            {
                heart.SetActive(false);
            }
        }
    }

    private void ToggleShaders()
    {
        shader.SetActive(!shader.isActive);
        shaderCamera.enabled = shader.isActive;
    }
}
