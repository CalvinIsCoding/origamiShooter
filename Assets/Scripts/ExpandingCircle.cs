using DG.Tweening;
using System.Collections;
using UnityEngine;

public class ExpandingCircle : MonoBehaviour
{
    public SpriteRenderer circleSprite;
    public GameObject circleObject;
    public Color circleColor;
    public float scaleDuration = 2.5f;
    public float endScale = 20f;
    public float fadeDuration = 5f;
    public float fadeValue = 0f;
    void Start()
    {
        circleObject.transform.DOScale(endScale, scaleDuration);
        circleSprite.DOFade(fadeValue, fadeDuration);
        
    }

    
    void Update()
    {
        
    }
    public IEnumerator expandCircle()
    {
        for (int i = 0; i < 150; i++)
        {
           

            yield return new WaitForFixedUpdate();
        }
    }


}
