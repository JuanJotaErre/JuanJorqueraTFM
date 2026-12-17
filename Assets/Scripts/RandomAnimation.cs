using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomAnimation : MonoBehaviour
{

    [SerializeField] float minTime;
    [SerializeField] float variability;
    [SerializeField] List<Sprite> sprites;

    private int idx;

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();


        StartCoroutine(Animate());
    }

    IEnumerator Animate()
    {
        yield return  new WaitForSeconds(GetRandomTime());

        while(true)
        {
            sr.sprite = sprites[idx];

            idx = (idx + 1) % sprites.Count;

            yield return new WaitForSeconds(GetRandomTime());
        }
    }

    float GetRandomTime()
    {
        return UnityEngine.Random.Range(0f, variability) + minTime;
    }

}
