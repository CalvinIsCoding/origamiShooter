using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FirePlace : MonoBehaviour
{
    //public GameObject firePlace;
    public int bulletDamage = 101;
    public int radius = 10;
    private float timeTillFire;
    public float fireModeTime;
    public FireMode fireMode;
    public CapsuleCollider2D fireCollider;
    public SpriteRenderer fireHitBox;

    public EnemySpawn enemySpawn;
    public GameObject flameAnimations;

    public AudioSource flameAudio;
    public AudioClip[] flameErupt = new AudioClip[4];
    private int soundSelect;
    private float timeSinceLastSound;
    private float soundWaitTime;
    public GameStatsScript gameStats;
    SpriteRenderer[] flameAnimationSprites;
    GameObject[] flameAnimationObjects;
    public bool flameLighting;

    public GameSettings gameSettings;

    public ShopItemSO brokenBurners;
    public PlayerInventory playerInventory;

    public SpriteRenderer[] bottomLeftCorner = new SpriteRenderer[4];
    public SpriteRenderer[] bottomRightCorner = new SpriteRenderer[4];
    public SpriteRenderer[] topLeftCorner = new SpriteRenderer[4];
    public SpriteRenderer[] topRightCorner = new SpriteRenderer[4];


    public SpriteRenderer[][] flameCorners = new SpriteRenderer[4][];

    public bool cornerLit;
    public Animation[] flameFrameAnimations;


    // public PlayerInventory playerInventory;

    void Start()
    {
        //Destroy(firePlace, explosionTime);
        //Border.instance.DestroyBorder(transform.position, radius);
        cornerLit = false;
        flameCorners[0] = topRightCorner;
        flameCorners[1] = bottomLeftCorner;
        flameCorners[2] = bottomRightCorner;
        flameCorners[3] = topLeftCorner;
        

        fireCollider.enabled = true;
        flameAnimations.SetActive(true);
        soundWaitTime = 0.01f;
        flameAnimationSprites = flameAnimations.GetComponentsInChildren<SpriteRenderer>(true);
        //flameAnimationObjects = flameAnimations.GetComponentsInChildren<Transform>(true);
        flameLighting = false;

        //fireCollider = GetComponentsInChildren<CapsuleCollider2D>();

        foreach (SpriteRenderer flameAnimation in flameAnimationSprites)
        {
            flameAnimation.gameObject.SetActive(false);

            
        }
        


        //StartCoroutine(EnableFireMode());
    }
    private void Update()
    {
        if(fireMode.isFireMode == true && flameLighting == false)
        {
            //fireHitBox.color = Color.red;
            //flameAnimations.SetActive(true);
            StartCoroutine(LightFlames());
            flameLighting = true;
        }
        else if (fireMode.isFireMode == false && flameLighting == true)
        {
            StartCoroutine(UnlightFlames());
            flameLighting = false;
        }
       
        if (enemySpawn.wave[enemySpawn.waveNumber].bossWave == true && fireMode.waveHasStarted == true && flameLighting == true)
        {
            int i = 0;
            foreach (SpriteRenderer child in flameAnimationSprites)
            {
                
                flameAnimationSprites[i].color = new Color(0.8f, 0.02f, 0.27f,1f);
                i++;
            }
            
        }
        else
        {
            int i = 0;
            foreach (SpriteRenderer child in flameAnimationSprites)
            {

                flameAnimationSprites[i].color = new Color(1f, 1f, 1f, 1f);
                i++;
            }
        }
       
        
        timeSinceLastSound = timeSinceLastSound + Time.deltaTime;

        flameAudio.volume = gameSettings.sfxVolume;

    }


    void OnTriggerEnter2D(Collider2D collision)
    {

        Enemy enemy = collision.GetComponent<Enemy>();
        PlayerController player = collision.GetComponent<PlayerController>();
        BoxFan boxfan = collision.GetComponent<BoxFan>();
        Boss boss = collision.GetComponent<Boss>();
        PaperFan paperFan = collision.GetComponent<PaperFan>();

        // Border border = collision.GetComponent<Border>();
        // Tilemap tilemap = GetComponent<Tilemap>();


        if (enemy != null && !playerInventory.currentShopItems.Any(shopitem => shopitem is SoEnemiesMustDieFromTouching))
        {

            //enemy.Die();

            //For Now just for testing purposes


            //Debug.Log("enemy touching fireplace");
            processSound();
            enemy.TakeDamage(10);

        }
        if(boss != null && boss.isInvulnerable == false )
        {

            boss.TakeDamage(10);
            StartCoroutine(boss.bossBecomesVulnerable());
            //if (boss.health > 0)
            //{
            //    StartCoroutine(boss.TurnSpriteRed());
            //}
            
        }
       

        if(player!= null)
        {
            player.PlayerDeath();
           // player.Boost(collision);
        }
       

        /*if (border != null)
        {
            Border.instance.DestroyBorder(transform.position, radius);
        }*/


    }
    


   private void OnTriggerStay2D(Collider2D collision)
    {

        Enemy enemy = collision.GetComponent<Enemy>();
        BoxFan boxfan = collision.GetComponent<BoxFan>();
        if (enemy != null && fireMode.isFireMode && !playerInventory.currentShopItems.Any(shopitem => shopitem is SoEnemiesMustDieFromTouching))
        {
            //processSound();
            enemy.TakeDamage(10);


        }
        if ( boxfan != null)
        {
            //StartCoroutine(boxfan.TurnSpriteRed());
        }
    }
    private void processSound()
    {

        

        if (timeSinceLastSound >= soundWaitTime)
        {
            soundSelect = Random.Range(0, flameErupt.Length - 1);
            flameAudio.volume = 3f;
            
            flameAudio.PlayOneShot(flameErupt[soundSelect]);


            flameAudio.pitch = (((float)gameStats.enemiesKilledThisWave + 1f) / ((float)gameStats.enemiesSpawnedThisWave + 0.1f)) + 0.7f;

            //Debug.Log("enemies killed this wave" + gameStats.enemiesKilledThisWave + " Enemies spawned this wave" + gameStats.enemiesSpawnedThisWave);
           // Debug.Log("pitch" + flameAudio.pitch);

            timeSinceLastSound = 0f;

        }
    }
    public IEnumerator LightFlames()
    {
        foreach(SpriteRenderer flameAnimation in flameAnimationSprites)
        {
            if ( playerInventory.currentShopItems.Any(shopItem => shopItem is SoBrokenBurners)&& Random.Range(0,2) == 1)
            {
                flameAnimation.gameObject.SetActive(false);
                yield return new WaitForSeconds(0.045f);
            }
            else
            {
                flameAnimation.gameObject.SetActive(true);
                yield return new WaitForSeconds(0.045f);
            }
            
        }
    }
    public IEnumerator UnlightFlames()
    {
        foreach (SpriteRenderer flameAnimation in flameAnimationSprites)
        {
            flameAnimation.gameObject.SetActive(false);
            yield return new WaitForSeconds(0.045f);
        }
    }

    public IEnumerator LightCorner()
    {
        Debug.Log("corner lit");
        cornerLit = true;
        int corner = Random.Range(0, 4);
        foreach (SpriteRenderer flameAnimation in flameCorners[corner])
        {
            flameAnimation.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.045f);
        }
        yield return new WaitForSeconds(3f);
        foreach (SpriteRenderer flameAnimation in flameCorners[corner])
        {
            flameAnimation.gameObject.SetActive(false);
            yield return new WaitForSeconds(0.045f);
        }
        yield return new WaitForSeconds(3f);
        cornerLit = false;

    }


}
