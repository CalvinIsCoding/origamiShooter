using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    //Movement Variables
    private float moveHorizontal;
    private float moveVertical;
    private Vector2 currentVelocity;
    [SerializeField]
    private float movementSpeed = 12f;
    public Rigidbody2D characterRigidBody;

    public float boostForce = -100f;
    private bool isBoost;


    public int lifeCount;
  




    //Shooting Variables
    public Transform firePoint;
    public Transform firePointBack;
    public GameObject airBulletPrefab;
    public GameObject misslePrefab;
    private GameObject bullet;
    public GameObject Player;
    public GameObject parryBox;
    public CapsuleCollider2D parryBoxCollider;
    public CircleCollider2D playerCollider;
    public Rigidbody2D rb;
    public Vector2 fanDirection;
    public float movementThrust;

    public AudioSource FanNoise;
    public AudioSource FanSoundFX;

    public AudioClip fanSlidingNoise;
    public AudioClip fanBlowingNoise;
    public AudioClip injuryNoise;


    public float airPushBackForce;
    private float airPushBackForceDefault;

    //Overheat variables
    public bool overHeating = false;
    public int overHeatCounter;
    //public OverheatBar overheatBar;
    //public float maxOverheat = 5f;
    private float coolDownFactor = 2f;
    private float waitToCoolDownTime = 0.15f; //Time before cooldown actually starts. The purpose is to prevent players from clicking very quickly
    private float timeSinceLastClick = 0f;
    private bool coolDownAllowed = true;
    bool isRed;
   

    //Bullet Variables
    public float currentTimeBetweenBullets;
    public float overHeatTime;
    public float timePerBullet = 0.2f;


    

    public DestroyMode _DestroyMode;
    //Destruction Mode
    /* public bool isDestroyMode;
     private float timeSinceDestroy;
     private float destroyModeTime = 10f;*/

    public Animator animator;

    public PlayerInventory playerInventory;

   

   

    //Push() function purely for bosses or other fan enemies to push the player around.
    Vector2 positionVector;
    private float velocityMagnitude;
    private float positionMagnitude;
    private float blowTime = 0.5f;
    public bool isBlown;
    public Vector2 travelDirection;


    //public PhysicMaterialCombine bounceCombine;

    //for turning the character red for a second when hit by an enemy
    public SpriteRenderer fanSprite;
    public float hitTime = 0.01f;
    public float timeSlowDown = 0.90f;

    public GameSettings gameSettings;
    public Timers timers;


    public bool insideArenaBound;
    public bool enteredPlayingArea;

    public bool playerDead;

    public GameObject airBurstObject;

    //object pools
    public ObjectPool airBulletPool;
    public ObjectPool fireBulletPool;
    public ObjectPool backAirBulletPool;

   public float airBurstCooldownPeriod = 5f;
   public float timeSinceLastAirBurst = 5f;

    public bool timerExhausted;
    public float sapHealthTickTimeElapsed;

    public bool playerInvulnerable;

    public ScreenShake screenEffects;
    public float fanSpriteAlpha;

    public GameObject WASDmovementDirection;
    public SpriteRenderer WASDarrow;
    public float angleWalking;

    public GameObject airMovementDirection;

    public GameObject totalMovementDirection;

    public bool loseBaseMovementTest;
    void Start()
    {
        playerInventory.resetToDefaults();
      

        Time.timeScale = 1f;

        characterRigidBody = GetComponent<Rigidbody2D>();
        parryBoxCollider = parryBox.GetComponent<CapsuleCollider2D>();
        parryBox.SetActive(false);
        lifeCount = playerInventory.lives;
        currentTimeBetweenBullets = 0f;
        isBoost = false;
        airPushBackForceDefault = 0.11f;
        airPushBackForce = airPushBackForceDefault;
        overHeatCounter = 0;
        overHeatTime = 0;
        playerDead = false;

        //overheatBar.SetMaxOverheat(maxOverheat);
        hitTime = 0.1f;
        timeSlowDown = 0.30f;
        isRed = false;
        enteredPlayingArea = false;

        airBurstCooldownPeriod = 5f;
        timeSinceLastAirBurst = 5f;
        playerInvulnerable = false;
        fanSpriteAlpha = 1f;

        //FanSoundFX.clip = fanSlidingNoise;
        //FanSoundFX.Play();


    }
    private void Awake()
    {
        //DontDestroyOnLoad(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        SappingHealth();
        airPushBackForce = airPushBackForceDefault;

        //Movement
        //checking here for if player fpurchased the lose base movement downgrade
        if (!playerInventory.currentShopItems.Any(shopItem => shopItem is loseBaseMovementSO))
        {
            moveHorizontal = Input.GetAxisRaw("Horizontal");
            moveVertical = Input.GetAxisRaw("Vertical");
          
            
        }
        else
        {
            moveHorizontal = 0;
            moveVertical = 0;
        }
        currentVelocity = characterRigidBody.linearVelocity;

        //FanSoundFX.volume = Mathf.Min(Mathf.Pow(currentVelocity.magnitude,3),0.5f);

        //Aiming



        currentTimeBetweenBullets = currentTimeBetweenBullets + Time.deltaTime;

        //puttig this here so the mass isn't constantly being assigned

        if (rb.mass != playerInventory.mass)
        {

            rb.mass = playerInventory.mass;
        }


        /* else if(Input.GetButtonDown("Fire1")  && _DestroyMode.isDestroyMode)
         {

             bullet = Instantiate(misslePrefab, firePoint.position, firePoint.rotation);
             currentTimeBetweenBullets = 0;

         }*/
        //parry

        /*
        timeSinceLastAirBurst += Time.deltaTime;
        if (Input.GetButtonDown("Fire2")  && timeSinceLastAirBurst >= airBurstCooldownPeriod)
        {
            //parryBox =  Instantiate(parryBox, firePoint.position, firePoint.rotation,Player.transform);
            //parryBox.SetActive(true);
            //StartCoroutine(disableParryBox());
            Debug.Log("shift is down");
            Instantiate(airBurstObject, this.transform.position, Quaternion.identity);
            timeSinceLastAirBurst = 0f;
            Boost(parryBoxCollider);
            isBoost = true;
            StartCoroutine(boostIsActive());
        }
        */


        CheckOverHeat();

        FanNoise.volume = gameSettings.sfxVolume;
        FanSoundFX.volume = gameSettings.sfxVolume;

       if ( SceneManager.GetActiveScene().name == "Title Screen Refined")
        {
            if (insideArenaBound == false)
            {
                overHeating = true;
            }
            else if (enteredPlayingArea == false)
            {
                overHeating = false;
                enteredPlayingArea = true;
            }
        }

       if(overHeating ==true)
        {
            animator.SetBool("Overheating", true);
        }
        else
        {
            animator.SetBool("Overheating", false);
        }

        checkIfDirectionsOverlap();

    }

    private void FixedUpdate()
    {
        Vector3 mouseScreen = Input.mousePosition;
       // Debug.Log("Mouse Position" + Input.mousePosition);
        //I set this to 10 manually becuse if it's set to 0 or not set at all, the screen to world point function just returns the camera position for some stuipd reason
        mouseScreen.z = 10;
        Vector3 mouse = Camera.main.ScreenToWorldPoint(mouseScreen);
        
       // Debug.Log("MouseScreen" +  mouse);
        float angleOfShooting = Mathf.Atan2(mouse.y - this.transform.position.y, mouse.x - this.transform.position.x);
        firePoint.transform.rotation = Quaternion.Euler(0, 0, angleOfShooting * Mathf.Rad2Deg);
        firePoint.transform.localPosition = new Vector2(Mathf.Cos(angleOfShooting) * 0.18f, Mathf.Sin(angleOfShooting) * 0.18f);

        //backfire point for major upgrade backstream
        firePointBack.transform.rotation = Quaternion.Euler(0, 0, (angleOfShooting + Mathf.PI) * Mathf.Rad2Deg);
        firePointBack.transform.localPosition = new Vector2(Mathf.Cos(angleOfShooting + Mathf.PI) * 0.18f, Mathf.Sin(angleOfShooting + Mathf.PI) * 0.18f);



        airMovementDirection.transform.rotation = Quaternion.Euler(0, 0, (angleOfShooting + Mathf.PI/2) * Mathf.Rad2Deg);
        airMovementDirection.transform.localPosition = new Vector2(Mathf.Cos(angleOfShooting + Mathf.PI) * 0.5f, Mathf.Sin(angleOfShooting + Mathf.PI) * 0.5f);
        //Animating
        animator.SetFloat("Horizontal", (mouse.x - transform.position.x));
        animator.SetFloat("Vertical", (mouse.y - transform.position.y));

       // Debug.Log("current Vleocity" + currentVelocity.magnitude);
        //FanSoundFX.volume = currentVelocity.magnitude;
        /*
        if (currentVelocity.magnitude > 0 && !FanSoundFX.isPlaying)
        {
            FanSoundFX.Play();
        }
        else
        {
            FanSoundFX.Pause();
        }
        */

        if (!isBoost)
        {


            // aCcounts for diagnoal movement. Makes it the same total velocity
            if (moveHorizontal != 0 && moveVertical != 0)
            {

                // characterRigidBody.velocity = new Vector2(moveHorizontal * movementSpeed * 0.707f, moveVertical * movementSpeed * 0.707f);
                characterRigidBody.AddForce(new Vector2(moveHorizontal * playerInventory.baseSpeed * 0.707f, moveVertical * playerInventory.baseSpeed * 0.707f));
                WASDarrow.enabled = true;
            }
            else if (moveHorizontal == 0 && moveVertical == 0)
            {
                WASDarrow.enabled = false;
            }

            else
            {
                //characterRigidBody.velocity = new Vector2(moveHorizontal * movementSpeed, moveVertical * movementSpeed);
                characterRigidBody.AddForce(new Vector2(moveHorizontal * playerInventory.baseSpeed, moveVertical * playerInventory.baseSpeed));
                WASDarrow.enabled = true;
            }
            determineWASDIndicatorDirection();
        }

        //shooting
        if (Input.GetButton("Fire1") && (currentTimeBetweenBullets - timePerBullet) > 0  && !overHeating)
        {
            
            
                ShootAirBullet();
            
            

            currentTimeBetweenBullets = 0;
            PushBack(mouse);
            animator.SetBool("isBlowing", true);
            if (!FanNoise.isPlaying)
            {
                FanNoise.Play();
               // Debug.Log("playing fan sound");

            }

            // overHeatCounter = overHeatCounter + 1;

            
        }
        else
        {
            animator.SetBool("isBlowing", false);
            FanNoise.Pause();
        }

        



    }

    void CheckOverHeat()
    {

        //Overheating

        if (Input.GetButtonUp("Fire1") || !Input.GetButton("Fire1"))
        {
            timeSinceLastClick = timeSinceLastClick + Time.deltaTime;

        }
        if (Input.GetButtonDown("Fire1"))
        {
            coolDownAllowed = false;
            timeSinceLastClick = 0f;


        }
        if (Input.GetButton("Fire1") && !overHeating)
        {
            overHeatTime = overHeatTime + Time.deltaTime;
            timeSinceLastClick = 0f;

        }

        if ((!Input.GetButton("Fire1") && overHeatTime > 0 && timeSinceLastClick >= waitToCoolDownTime) || overHeating)
        {



            overHeatTime = overHeatTime - (Time.deltaTime * coolDownFactor);




        }


        OverHeat(overHeatTime);
        //overheatBar.SetOverheat(overHeatTime);
        StartCoroutine(SetOverheatSpriteColor(overHeatTime));
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Wall myWall = collision.gameObject.GetComponent<Wall>();
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        EnemyProjectile enemyProjectile = collision.gameObject.GetComponent<EnemyProjectile>();
        if (enemy != null && !enemy.isBlink && !enemy.isTitleLetter && !enemy.isStunned && !playerInvulnerable)
        {
            // enemy.Die(true);
            if (playerInventory.currentShopItems.Any(shopItem => shopItem is SoEnemiesDieFromTouching))
            {
                enemy.Die(true);
                
                PlayerDeath();
            }
            else
            {
                StartCoroutine(enemy.Stun());
                PlayerDeath();
            }


        }
        if (enemyProjectile != null)
        {
            Destroy(enemyProjectile.gameObject);

            PlayerDeath();

        }
        /*if (myWall != null)
        {
           // Boost();
            characterRigidBody.AddForce(new Vector2(),ForceMode2D.Impulse);
        }*/
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        Wall myWall = collision.gameObject.GetComponent<Wall>();
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        EnemyProjectile enemyProjectile = collision.gameObject.GetComponent<EnemyProjectile>();
        if (enemy != null && !enemy.isBlink && !enemy.isTitleLetter && !enemy.isStunned && !playerInvulnerable)
        {
            //enemy.Die(true);
            StartCoroutine(enemy.Stun());
            PlayerDeath();

        }
        if (enemyProjectile != null)
        {
            Destroy(enemyProjectile.gameObject);

            PlayerDeath();

        }
        /*if (myWall != null)
        {
           // Boost();
            characterRigidBody.AddForce(new Vector2(),ForceMode2D.Impulse);
        }*/
    }

    /* void OnTriggerEnter2D(Collider2D collision)
     {
         Enemy enemy = collision.gameObject.GetComponent<Enemy>();

         if (enemy != null)
         {
             Destroy(enemy.gameObject);

             PlayerDeath();

         }
     }*/
    public void PlayerDeath(bool damageFromTimer = false, int damage = 1)
    {
        //putting this check here so that if player death is called from anywhere, it won't happen unless player is vulnerable
        if (!playerInvulnerable && damageFromTimer == false)
        {
            Debug.Log("player took damage");

            playerInventory.lives = playerInventory.lives - damage;
            StartCoroutine(TurnSpriteRed());
            StartCoroutine(screenEffects.ShakeJolt());
           
            StartCoroutine(InvulnerableAfterHit());




        }
        if (damageFromTimer == true)
        {
            playerInventory.lives = playerInventory.lives - damage;
            StartCoroutine(TurnSpriteRed());
            StartCoroutine(screenEffects.ShakeJolt());
            //StartCoroutine(screenEffects.turnScreenBrieflyRed());
        }

        if (playerInventory.lives <= 0)
        {
            //SceneManager.LoadScene("Game End Screen");

            //play death animation
            
            //set some value to true that causes the camera to zoom and tilt to the sticky note
            playerDead = true;

            this.fanSprite.enabled = false;
            this.playerCollider.enabled = false;
            this.enabled = false;

            // this.gameObject.SetActive(false);
        }

    }

    IEnumerator disableParryBox()
    {
        yield return new WaitForSeconds(0.2f);
        parryBox.SetActive(false);
    }
    public void Boost(Collider2D _collision)
    {
       
        characterRigidBody.AddForce((-Player.transform.position + _collision.transform.position) * boostForce, ForceMode2D.Impulse);


    }
    IEnumerator boostIsActive()
    {
        yield return new WaitForSeconds(0.25f);
        isBoost = false;
    }
   
    private void OverHeat(float overHeatCounter)
    {
        
        
        if (overHeatCounter >= playerInventory.timeTillOverheat)
        {
            StartCoroutine(CoolDown());
            overHeating = true;

        }
        
    }
    
    IEnumerator CoolDown()
    {
        yield return new WaitForSeconds(overHeatTime/coolDownFactor);
        overHeating = false;

    }
    private void PushBack(Vector3 mouse)
    {
        mouse.z = 0;
        fanDirection = new Vector2(mouse.x, mouse.y);
        
        characterRigidBody.AddForce( (-fanDirection + this.rb.position).normalized * airPushBackForce, ForceMode2D.Impulse);
        
    }

    public void Push(float knockBack, Rigidbody2D bullet, GameObject _bullet)
    {
        positionVector = new Vector2(_bullet.transform.position.x - Player.transform.position.x, _bullet.transform.position.y - Player.transform.position.y);
        positionMagnitude = Mathf.Sqrt(Mathf.Pow(positionVector.x, 2) + Mathf.Pow(positionVector.y, 2));

        velocityMagnitude = Mathf.Sqrt(Mathf.Pow(bullet.linearVelocity.x, 2) + Mathf.Pow(bullet.linearVelocity.y, 2));
        if (velocityMagnitude == 0)
        {
            velocityMagnitude = 1;
        }





        rb.AddForce(((bullet.linearVelocity / (2 * velocityMagnitude)) + (-positionVector / positionMagnitude)) * knockBack, ForceMode2D.Force);

       /* if (isBlown == false)
        {
            isBlown = true;
            StartCoroutine(Blowing());
        }*/


    }
    IEnumerator Blowing()
    {
        //isBlown = true;


        yield return new WaitForSeconds(blowTime);
        isBlown = false;


    }
    IEnumerator TurnSpriteRed()
    {
        fanSprite.color = new Color(1f,0,0,fanSpriteAlpha);
        Time.timeScale = timeSlowDown;
        isRed = true;
        FanSoundFX.pitch = Random.Range(0.80f, 1.20f);
        
        FanSoundFX.PlayOneShot(injuryNoise,0.5f);
        yield return new WaitForSeconds(hitTime * timeSlowDown);
        Time.timeScale = 1f;
        isRed = false;
        //fanSprite.color = Color.white;
    }
    IEnumerator SetOverheatSpriteColor(float overHeat)
    {
        float colorValue = 1.3f - (overHeat / playerInventory.timeTillOverheat);
        Color fanHue = new Color(1f, colorValue, colorValue,fanSpriteAlpha);
        //Debug.Log(fanHue);
        if (!isRed)
        {
            fanSprite.color = fanHue;
        }
        
        
        yield return new WaitForEndOfFrame();
    }
    public void ShootAirBullet()
    {
        
        if (playerInventory.currentShopItems.Any(shopItem => shopItem is SoFlameThrower))
        {
            bullet = fireBulletPool.GetPooledObject();
        }
        else
        {
            bullet = airBulletPool.GetPooledObject();
        }
        
        

        if (bullet != null)
        {
            bullet.transform.position = firePoint.transform.position;
            bullet.transform.rotation = firePoint.transform.rotation;
            bullet.SetActive(true);
        }
        
        if (playerInventory.currentShopItems.Any(shopItem => shopItem is SoBackStream))
        {

            bullet = backAirBulletPool.GetPooledObject();
            if (bullet != null)
            {
                //bullet.transform.localScale = bullet.transform.localScale * 0.5f;
                bullet.transform.position = firePointBack.transform.position;
                bullet.transform.rotation = firePointBack.transform.rotation;
                
                bullet.SetActive(true);
            }
        }
        
    }
    public void SappingHealth()
    {
        if (timerExhausted == true && sapHealthTickTimeElapsed >= timers.healthSapTickTime)
        {
            this.PlayerDeath(true);
            sapHealthTickTimeElapsed = 0f;
            
        }
        else
        {
            sapHealthTickTimeElapsed += Time.deltaTime;
        }

     

    }
    IEnumerator WaitToCoolDown()
    {
        coolDownAllowed = false;
        yield return new WaitForSeconds(waitToCoolDownTime);
        coolDownAllowed = true;
    }
    IEnumerator InvulnerableAfterHit()
    {
        playerInvulnerable = true;
        fanSpriteAlpha = 0.5f;
        yield return new WaitForSecondsRealtime(timers.playerInvulnerableAfterHit);
        playerInvulnerable = false;
        fanSpriteAlpha = 1f;

    }

    public void determineWASDIndicatorDirection()
    {
       if(moveHorizontal == 0 && moveVertical > 0)
        {
            angleWalking = Mathf.PI/2;
        }
       if(moveHorizontal > 0 && moveVertical == 0 )
        {
            angleWalking = 0;
        }
        if (moveHorizontal == 0 && moveVertical < 0)
        {
            angleWalking = -Mathf.PI / 2;
        }
        if (moveHorizontal < 0 && moveVertical == 0)
        {
            angleWalking = Mathf.PI;

        }

        if(moveHorizontal == 1 && moveVertical == 1)
        {
            angleWalking = Mathf.PI/4;
        }
       if(moveHorizontal == 1 && moveVertical == -1 )
        {
            angleWalking = -Mathf.PI / 4;
        }
        if (moveHorizontal == -1 && moveVertical == -1)
        {
            angleWalking = -3 * Mathf.PI / 4;
        }
        if (moveHorizontal == -1 && moveVertical == 1)
        {
            angleWalking = 3 * Mathf.PI / 4;

        }
        
      
        
       // Debug.Log(moveHorizontal);
        WASDmovementDirection.transform.rotation = Quaternion.Euler(0, 0, angleWalking * Mathf.Rad2Deg - 90f);
        WASDmovementDirection.transform.localPosition = new Vector2(Mathf.Cos(angleWalking) * 0.5f, Mathf.Sin(angleWalking) * 0.5f);
       
           
    }
    public void checkIfDirectionsOverlap()
    {  
        Vector3 distanceBetweenDirectionMarkers;
        distanceBetweenDirectionMarkers = WASDmovementDirection.transform.localPosition - airMovementDirection.transform.localPosition;
       // Debug.Log("distance between Markers" + distanceBetweenDirectionMarkers.magnitude);
        if (distanceBetweenDirectionMarkers.magnitude < 0.2f && WASDarrow.enabled == true)
        {
            totalMovementDirection.gameObject.SetActive(true);
            totalMovementDirection.transform.localPosition = airMovementDirection.transform.localPosition + distanceBetweenDirectionMarkers / 2f;
            totalMovementDirection.transform.localScale = new Vector3(0.35f/((distanceBetweenDirectionMarkers.magnitude * 5f)+ 1f),0.35f / ((distanceBetweenDirectionMarkers.magnitude * 5f) + 1f), 0.25f / (Mathf.Pow(distanceBetweenDirectionMarkers.magnitude,2) + 1f));
            totalMovementDirection.transform.rotation = airMovementDirection.transform.rotation;// + (airMovementDirection.transform.rotation.z - WASDmovementDirection.transform.rotation.z) /2f);
            WASDmovementDirection.gameObject.SetActive(false);
            airMovementDirection.gameObject.SetActive(false);
        }
    
        
        else
        {
            totalMovementDirection.gameObject.SetActive(false);
            WASDmovementDirection.gameObject.SetActive(true);
            airMovementDirection.gameObject.SetActive(true);
        }

    }

}
