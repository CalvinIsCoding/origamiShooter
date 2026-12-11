using DG.Tweening;
using System.Collections;
using UnityEngine;

public class ExpandingCircle : MonoBehaviour
{
    public SpriteRenderer circleSprite;
    public GameObject circleObject;
    public Color circleColor;
    void Start()
    {
        circleObject.transform.DOScale(20f, 2.5f);
        circleSprite.DOFade(0f, 5f);
        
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
