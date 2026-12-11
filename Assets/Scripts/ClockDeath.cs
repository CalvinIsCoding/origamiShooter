using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClockDeath : MonoBehaviour
{
    //public Animation deathAnimation;
    public GameObject deathCircle;
    public float delay = 0.2f;
    public float animationTime;
    void Start()
    {
        animationTime = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length;
        StartCoroutine(SpawnCircleAfterDelay());
        Destroy(gameObject, animationTime);
        //Instantiate(deathCircle);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public IEnumerator SpawnCircleAfterDelay()
    {
        yield return new WaitForSeconds(animationTime - delay);
        Instantiate(deathCircle,this.transform.position,this.transform.rotation);
    }
}
