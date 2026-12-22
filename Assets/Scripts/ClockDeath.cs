using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ClockDeath : MonoBehaviour
{
    //public Animation deathAnimation;
    public GameObject whiteDeathCircle;
    public GameObject blackDeathCircle;
    public CinemachineVirtualCamera clockCamera;
    public float delay = 0.2f;
    public float animationTime;
    public GameObject clock;
    public SpriteRenderer clockSprite;
    public FireActivator fireActivator;
    public PlayerInventory playerInventory;
    public ScreenShake cameraShake;
    public GameObject victoryMenu;
    public FindObjectsInactive findObjectsInactive;


    void Start()
    {
        animationTime = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length;

        clock = GameObject.FindGameObjectWithTag("Clock");
        clockSprite = clock.GetComponent<SpriteRenderer>();
        fireActivator = GameObject.FindAnyObjectByType<FireActivator>();
        StartCoroutine(SpawnCircleAfterDelay());
        Destroy(gameObject, animationTime);
        clockCamera = GameObject.Find("Clock Camera").GetComponent<CinemachineVirtualCamera>();
        cameraShake = GameObject.Find("Clock Camera").GetComponent<ScreenShake>();
        victoryMenu = FindAnyObjectByType<VictoryScreen>(findObjectsInactive).gameObject;
        clockCamera.Priority = 100;
        clockCamera.Follow = this.transform;
        //Instantiate(deathCircle);
    }

    // Update is called once per frame
    void Update()
    {
        cameraShake.ShakeRampUp();
    }
    public IEnumerator SpawnCircleAfterDelay()
    {
        yield return new WaitForSeconds(animationTime - delay);

        Instantiate(whiteDeathCircle,this.transform.position,this.transform.rotation);
        Instantiate(blackDeathCircle, this.transform.position, this.transform.rotation);
        cameraShake.ShakeRampDown();
        if (playerInventory.currentShopItems.Any(shopItem => shopItem is SoFlameThrower))
        {

            playerInventory.currentShopItems.RemoveAll(shopItem => shopItem is SoFlameThrower);
        }
        clockCamera.Priority = 0;
        clockSprite.enabled = true;
        clockSprite.GetComponentInChildren<SpriteRenderer>().enabled = true;
        victoryMenu.SetActive(true);
        yield return new WaitForSecondsRealtime(1f);
      
        fireActivator.transform.position = new Vector2(0, 0);


    }
}
