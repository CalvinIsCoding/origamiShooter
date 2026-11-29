using JetBrains.Annotations;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.LowLevelPhysics2D.PhysicsShape;

public class PaperFan : Boss
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public PlayerController playerController;
    public GameObject bigAirBullet;
    public GameObject smallAirBullet;
    public bool setUpForStartOfAttack;
    public float timeSinceLastShot;
    public bool attackOccurring;
    public int attackType;
    public bool preventAttackRepeat;
    public int numberOfAttacks;
    public int lastAttack;
    public Transform firePoint;
    public float airPushBackForce;
    public Vector2 fanDirection;
    public Rigidbody2D playerRb;
    public Vector2 playerDirection;
    public float timeBetweenSlowBullets;
    public float timeBetweenFastBullets;
    public Vector2 destinationPosition;
    public Animator animator;
    public float timeToOpenFan;
    public float timeToCloseFan;

    public GameObject marker;
    public bool reactingToInjury;
    public Collider2D biggerColliderWhenFanIsOpen;
    //  public EnemySpawn enemySpawn;

    public ContactFilter2D contactFilter = new ContactFilter2D();
    public float minimumDistanceFromFire;

    void Start()
    {
        minimumDistanceFromFire = 0.2f;
        biggerColliderWhenFanIsOpen.enabled = false;
        setUpForStartOfAttack = false;
        enemySpawn = FindAnyObjectByType<EnemySpawn>();
        playerController = FindAnyObjectByType<PlayerController>();
        playerRb = playerController.GetComponent<Rigidbody2D>();
        screenEffects = FindAnyObjectByType<ScreenShake>();
        //sweepShootingRate = 2f;

        timeSinceLastShot = 0f;
        health = BossObject.health;
        timeBetweenSlowBullets = 0.6f;
        timeBetweenFastBullets = 0.1f;
        airPushBackForce = 2.0f;
        numberOfAttacks = 3;
        reactingToInjury = false;
        timeToOpenFan = 0.5f;
        timeToCloseFan = 0.5f;

    }

    // Update is called once per frame
    void FixedUpdate()
    {
       // DetectFire();
        playerDirection = playerRb.position - rb.position;
        
        if (!attackOccurring && !reactingToInjury)
        {
            //clockSprite.color = Color.white;

            //This if statement is here to prevent the boss from doing the same attack more than twice in a row. Two times is okay, but more than that is tedious.
            if (preventAttackRepeat)
            {
                
                attackType = (attackType % numberOfAttacks) + 1;
                preventAttackRepeat = false;
            }
            else if (lastAttack != 3)
            {
                attackType = 3;
            }
            else
            {
                attackType = UnityEngine.Random.Range(1, numberOfAttacks + 1);
            }


            //This logic here is to make the bombs spawn more often so the player doesn't get stuck dodging bullets for a few years.


            switch (attackType)
            {
                case 1:
                    
                    Debug.Log("fast gust");
                    StartCoroutine(FastBigGustsAttack());

                    break;

                case 2:
                    // StartCoroutine(SlowShooting());

                    Debug.Log("bslow gust");
                    StartCoroutine(SlowBigGustsAttack());
                    break;

                case 3:
                    Debug.Log("swim");
                    StartCoroutine(Swim());
                    break;

                case 4:
                    Debug.Log("Swim to Center");
                    StartCoroutine(Swim(true));
                    break;



            }

            if (lastAttack == attackType)
            {
                preventAttackRepeat = true;
            }


            lastAttack = attackType;
        }

    }
    public void PickDestination()
    {
        destinationPosition = new Vector2(Random.Range(enemySpawn.xMin + 0.3f, enemySpawn.xMax - 0.3f), Random.Range(enemySpawn.yMin + 0.4f, enemySpawn.yMax - 0.4f));
       // Debug.Log(destinationPosition);
        fanDirection = new Vector2(-(rb.position - destinationPosition).x, (rb.position - destinationPosition).y) ;
      // Instantiate(marker, destinationPosition, this.transform.rotation);

    }
    public void InterruptAttacksAfterGettingHit(bool actuallyHurt = false)
    {
        if(reactingToInjury == false)
        {
            StopCoroutine(Swim());
            StopCoroutine(FastBigGustsAttack());
            StopCoroutine(SlowBigGustsAttack());
            StopCoroutine(FasterBigGustsAttack());
            StopCoroutine(LookTowardsDirection(new Vector2(0f,0f), 0.1f));

            if(actuallyHurt == true)
            {
                StartCoroutine(Swim(true, true));
            }
            else
            {
                StartCoroutine(Swim(true, false));
            }
            
        }
        
    }
   


    public void PushBack(float force)
    {

        //fanDirection = new Vector2(playerPosition.x, playerPosition.y);\
        //fanDirection = new Vector2(firePoint.position.x, firePoint.position.y);
        
        rb.AddForce((-firePoint.position + this.transform.position).normalized * force, ForceMode2D.Impulse);
       // rb.AddForce(-firePoint.localPosition.normalized * force, ForceMode2D.Impulse);

    }

    public void ShootSmallAirBullet()
    {
        Instantiate(smallAirBullet, firePoint.position, firePoint.rotation);
        PushBack(airPushBackForce);
    }
    public void ShootBigAirBullet()
    {
        Instantiate(bigAirBullet, firePoint.position, firePoint.rotation);
        PushBack(airPushBackForce);
    }
    public void ShootBigAirBulletTriple()
    {
        Instantiate(bigAirBullet, firePoint.position, firePoint.rotation);
        PushBack(airPushBackForce/3f);
    }
    public IEnumerator SlowBigGustsAttack()
    {
        //animator.set
        attackOccurring = true;
        animator.SetTrigger("Open");
        biggerColliderWhenFanIsOpen.enabled = true;
        StartCoroutine(LookTowardsDirection(playerDirection, timeToOpenFan));
        yield return new WaitForSeconds(timeToOpenFan);
        for (int i = 0; i < 3; i++)
        {
            animator.SetTrigger("Gust");
            DetermineFirepointDirection(playerDirection);
            yield return new WaitForSeconds(timeBetweenSlowBullets / 2f);
            ShootBigAirBullet();
            yield return new WaitForSeconds(timeBetweenSlowBullets/2f);
            
        }
        animator.SetTrigger("Close");
        StartCoroutine(LookTowardsDirection(-playerDirection, timeToCloseFan));
        yield return new WaitForSeconds(timeToCloseFan / 5f);
        biggerColliderWhenFanIsOpen.enabled = false;
        /// yield return new WaitForSeconds(0.1f);
        attackOccurring = false;


    }

    public IEnumerator FastBigGustsAttack()
    {
        attackOccurring = true;
        animator.SetTrigger("Open");
        biggerColliderWhenFanIsOpen.enabled = true;
        StartCoroutine(LookTowardsDirection(playerDirection, timeToOpenFan));
        yield return new WaitForSeconds(timeToOpenFan);
        //animator.SetTrigger("Gust");
       // yield return new WaitForSeconds(timeBetweenSlowBullets / 2f);
        for (int i = 0; i < 3; i++)
        {
            
            DetermineFirepointDirection(playerDirection);
            animator.SetTrigger("Faster Gust");
            yield return new WaitForSeconds(timeBetweenFastBullets);
            ShootBigAirBulletTriple();
            
        }
        yield return new WaitForSeconds(0.2f);
        
        
        for (int i = 0; i < 3; i++)
        {
            
            DetermineFirepointDirection(playerDirection);
            animator.SetTrigger("Faster Gust");
           
            yield return new WaitForSeconds(timeBetweenFastBullets);
            ShootBigAirBulletTriple();
        }
        animator.SetTrigger("Close");
        //StartCoroutine(LookTowardsPlayer());
        StartCoroutine(LookTowardsDirection(-playerDirection, timeToCloseFan));
        yield return new WaitForSeconds(0.4f);
        biggerColliderWhenFanIsOpen.enabled = false;
        attackOccurring = false;
    }
    public IEnumerator FasterBigGustsAttack()
    {
        attackOccurring = true;
        animator.SetTrigger("Open");
        biggerColliderWhenFanIsOpen.enabled = true;
        StartCoroutine(LookTowardsDirection(playerDirection,timeToOpenFan));
        yield return new WaitForSeconds(timeToOpenFan);
        
        for (int i = 0; i < 4; i++)
        {
            animator.SetTrigger("Gust");
            yield return new WaitForSeconds(timeBetweenSlowBullets / 4f);
            for (int j = 0; j < 3; j++)
            {
               
                DetermineFirepointDirection(playerDirection);
                
                animator.SetTrigger("Faster Gust");
                yield return new WaitForSeconds(timeBetweenFastBullets);
                ShootBigAirBulletTriple();
            }
            yield return new WaitForSeconds(0.12f);
        }
        animator.SetTrigger("Close");
        
        StartCoroutine(LookTowardsDirection(-playerDirection, timeToCloseFan));
        yield return new WaitForSeconds(0.4f);
        biggerColliderWhenFanIsOpen.enabled = false;
        reactingToInjury = false;

        attackOccurring = false;
    }

    public IEnumerator Swim(bool swimToCenter = false, bool swimingFromInjury = false)
    {
        
        attackOccurring = true;
        if(swimToCenter == true)
        {
            destinationPosition = new Vector2 (0, 0);
        }
        else
        {
            PickDestination();
        }
        
        //needs to stop around the location it wants
        animator.SetTrigger("Swim");

        for (int i = 0;i < 10;i++)
        {
            Vector2 distanceFromDestination = rb.position - destinationPosition;
            //DetermineFirepointDirection(distanceFromDestination);
            StartCoroutine(LookTowardsDirection(distanceFromDestination, 0.1f));
            ShootSmallAirBullet();

            if (distanceFromDestination.magnitude < 0.35f && swimToCenter == false)
            {
                i = 10;
                
            }
            else if(distanceFromDestination.magnitude < 0.05f && swimToCenter == true)
            {
                i = 10;
            }
            
            yield return new WaitForSeconds(0.1f);
        }
        if(swimToCenter == true && swimingFromInjury == true)
        {
            StartCoroutine(FasterBigGustsAttack());
        }
        else
        {
            yield return new WaitForSeconds(0.3f);
            attackOccurring = false;
            
           // reactingToInjury = false;
        }
        

    }
    public IEnumerator LookTowardsDirection(Vector2 direction, float duration)
    {
        float elapsedTime = 0;
        //float duration = timeToOpenFan;
        float t;
        int frames = (int) (duration / Time.fixedDeltaTime) - 1;
        for (int i = 0; i < frames; i++)
        {
            float angleOfHandFan = (Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg) - 90;
            t = elapsedTime / duration; 
            this.transform.rotation = Quaternion.Lerp(this.transform.rotation, Quaternion.Euler(0,0,angleOfHandFan),t);
            elapsedTime += Time.fixedDeltaTime;

            yield return new WaitForFixedUpdate();
        }
            
    }
    public void DetermineFirepointDirection(Vector2 direction)
    {
        /*
        float angleOfFirePoint = Mathf.Atan2(direction.y, direction.x);
        firePoint.rotation = Quaternion.Euler(0, 0, angleOfFirePoint * Mathf.Rad2Deg);
        firePoint.transform.localPosition = new Vector2(Mathf.Cos(angleOfFirePoint) * 0.5f, Mathf.Sin(angleOfFirePoint) * 0.5f);
        */
        
        
        float angleOfHandFan = Mathf.Atan2(direction.y, direction.x);
       
        this.transform.rotation = Quaternion.Euler(0, 0, (angleOfHandFan * Mathf.Rad2Deg)-90);
        firePoint.rotation = Quaternion.Euler(0, 0, (angleOfHandFan * Mathf.Rad2Deg));
       
       
        


    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        AirBullet bullet = collision.GetComponent<AirBullet>();
        FirePlace fireplaceCollider = collision.GetComponentInParent<FirePlace>();

        // Debug.Log("collision " + collision);
       

        if (fireplaceCollider != null)
        {
            
            InterruptAttacksAfterGettingHit(true);
            reactingToInjury = true;
        }


    }
    /*
    public void DetectFire()
    {
        Collider2D[] nearEntity = new Collider2D[5];

        int objectsDetected = Physics2D.OverlapCircle(rb.position, minimumDistanceFromFire, contactFilter, nearEntity);

       
        if(objectsDetected >= 1)
        {
            InterruptAttacksAfterGettingHit();
            reactingToInjury = true;
            Debug.Log("fan near fire");
        }
    }
    */
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(rb.position, minimumDistanceFromFire);
    }
    //public override IEnumerator TurnSpriteRed()
    //{
    //    sprite.color = Color.red;
    //    Time.timeScale = timeSlowDown;
    //    isRed = true;
    //    //angryFromHit = true;
    //    Debug.Log("Sprite Red");
    //    yield return new WaitForSeconds(1f);
    //    Time.timeScale = 1f;
    //    isRed = false;
    //    if (sprite == null)
    //    {
    //        //do nothing
    //    }
    //    else
    //    {
    //        sprite.color = Color.white;
    //    }


    //}


}
