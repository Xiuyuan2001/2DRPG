using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityFX : MonoBehaviour
{
    [SerializeField] private Material flashMat;
    private Material originMat;
    [SerializeField] private float flashDuration;
    
    private SpriteRenderer sr;

    [Header("Magic State Colors")]
    public Color chillColor;
    public Color[] igniteColor;
    public Color[] shockColor;


    private void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        originMat = sr.material;
    }

    private IEnumerator FlashFX()
    {
        sr.material = flashMat;
        yield return new WaitForSeconds(flashDuration);
        sr.material = originMat;
    }

    private void RedWhiteBlink()
    {
        if(sr.color != Color.white)
            sr.color = Color.white;
        else
            sr.color= Color.red;
    }

    private void CancelColorChange()
    {
        CancelInvoke();
        sr.color = Color.white;
    }

    public void IgniteColorFor(float _seconds)
    {
        InvokeRepeating("IgniteColorFx", 0, 0.3f);
        Invoke("CancelColorChange", _seconds);
    }

    public void ChillColorFor(float _seconds)
    {
        ChillColorFx();
        Invoke("CancelColorChange", _seconds);
    }

    public void ShockColorFor(float _seconds)
    {
        InvokeRepeating("ShockColorFx", 0, 0.3f);
        Invoke("CancelColorChange", _seconds);
    }    

    private void IgniteColorFx()
    {
        if(sr.color != igniteColor[0])
            sr.color = igniteColor[0];
        else
            sr.color= igniteColor[1];
    }

    private void ChillColorFx()
    {
        sr.color = chillColor;
    }

    private void ShockColorFx()
    {
        if (sr.color != shockColor[0])
            sr.color = shockColor[0];
        else
            sr.color = shockColor[1];
    }
}

