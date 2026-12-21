using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.U2D;
using UnityEngine.UIElements;

public class Clock : MonoBehaviour
{
    public GameObject RomanNumeral;
    public float dashSpeed;
    public int numberOfDashes;
    public GameObject player;
    public Rigidbody2D clockRb;
    public Rigidbody2D playerRb;
    public float angle;
    public Vector2 direction;
    public int attackType;
    public bool attackOccurring;
    public SpriteRenderer clockSprite;
    public Vector3 clockSpawnArea;
    public GameObject timerUI;
    public List<Vector2> cornerCoordinates = new List<Vector2>(4);
    public GameObject romanNumeral;
    public GameObject firePoint;
    public FireMode fireMode;
    public bool enemyMode;
    public Light2D RedEyeLight;
    public BossObject clockBossObject;
    public int health;
    public bool isRed;

    public GameObject deathAnimation;


    void Start()
    {
        timerUI = GameObject.FindWithTag("timerUI");
        //Debug.Log("corner Coordinate array size" + cornerCoordinates.Count);
        cornerCoordinates[0] = new Vector2(-1.5f, -0.7f);
        cornerCoordinates[1] = new Vector3(-1.5f, 0.5f, 0f);
        cornerCoordinates[2] = new Vector3(1.5f, -0.7f, 0f);
        cornerCoordinates[3] = new Vector3(1.5f, 0.5f, 0f);
        fireMode = GameObject.FindAnyObjectByType<FireMode>();
        health = clockBossObject.health;
        isRed = false;
        clockBossObject.bossIsDead = false;
    }
    void OnEnable()
    {
        timerUI = GameObject.FindWithTag("timerUI");
        clockSpawnArea = Camera.main.ScreenToWorldPoint(timerUI.transform.position);
        this.transform.position = new Vector3(clockSpawnArea.x - 1.5f, clockSpawnArea.y + 0.8f, 0f);
        
       // Debug.Log("Clock Spawn" + clockSpawnArea);
        player = GameObject.FindWithTag("Player");
        playerRb = player.GetComponent<Rigidbody2D>();
        attackOccurring = false;
        
    }
    

   
    void Update()
    {
        if (!attackOccurring && enemyMode == true)
        {
            clockSprite.color = Color.white;

            RedEyeLight.enabled = true;
            switch (attackType)
            {
                case 1:
                    StartCoroutine(DashAttack());
                    break;

                case 2:
                    StartCoroutine(ShootNumeralsAttack());
                    break;

            }
            attackType = UnityEngine.Random.Range(1, 3);
        }

        if(fireMode.moneyMultiplier > 0 || enemyMode == false)
        {
            this.transform.position = new Vector3(-0.944f, 1.139f, 0);
            RedEyeLight.enabled = false;
            attackType = 1; //I do this here because I want Dash attack to always be the first attack type
         
        }



    }
    public void Dash()
    {
        
        clockRb.AddForce(direction.normalized * dashSpeed,ForceMode2D.Impulse);
    }
    public void ShootRomanNumerals(float angleShooting)
    {
        float realAngleShooting = angleShooting -( 20f * Mathf.PI/  180f);
        for (int i = 0; i < 3; i++)
        {
            firePoint.transform.rotation = Quaternion.Euler(0, 0, (realAngleShooting * Mathf.Rad2Deg) - 90);
            firePoint.transform.localPosition = new Vector2(Mathf.Cos(realAngleShooting) * 1f, Mathf.Sin(realAngleShooting) * 1f);
            Instantiate(romanNumeral, firePoint.transform.position, firePoint.transform.rotation);
            realAngleShooting += (20f * Mathf.PI / 180f);
        }

    }
    
    public void BlowAir()
    {

    }
    public void FireActivated()
    {

    }
    public void TimesUpClockAttacks()
    {

    }
    public void Orient()
    {
        direction = playerRb.position - clockRb.position;
        angle = Mathf.Atan2(direction.y, direction.x);

        
    }
    IEnumerator ShootNumeralsAttack()
    {
        attackOccurring = true;
        for (int i = 0; i < 4; i++)
        {
            int randomCorner = UnityEngine.Random.Range(0, 4);

            float angleShooting;
            clockSprite.color = Color.clear;
            this.transform.position = cornerCoordinates[randomCorner];
            yield return new WaitForSeconds(0.2f);

            angleShooting = Mathf.Atan2(-cornerCoordinates[randomCorner].y - 0.1f, -cornerCoordinates[randomCorner].x);
           
            clockSprite.color = Color.white;
            ShootRomanNumerals(angleShooting);
            yield return new WaitForSeconds(1f);
           
        }
        //clockSprite.color = Color.green;
        yield return new WaitForSeconds(1f);
        attackOccurring = false;

    }
    IEnumerator DashAttack()
    {
        attackOccurring = true;
        for (int i = 0; i < numberOfDashes; i++)
        {
           
            Orient();
            yield return new WaitForSeconds(0.15f);
            Dash();
            yield return new WaitForSeconds(0.7f);
            clockRb.linearVelocity = Vector3.zero;
            


        }
        Rest();
        yield return new WaitForSeconds(1f);
        attackOccurring = false;
    }
    void Rest()
    {
        //clockSprite.color = Color.blue;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController playerController = collision.GetComponent<PlayerController>();
        FireBullet fireBullet = collision.GetComponent<FireBullet>();

        if (playerController != null)
        {
            playerController.PlayerDeath(false,5);
                
        }
        if (fireBullet != null)
        {
            clockSprite.color = Color.red;
        }
        
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
       
        FireBullet fireBullet = collision.GetComponent<FireBullet>();

         
        if (fireBullet != null)
        {
            clockSprite.color = Color.white;
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController playerController = collision.gameObject.GetComponent<PlayerController>();

        if (playerController != null)
        {
            playerController.PlayerDeath(false,5);

        }

    }
    public void TakeDamage(int damage)
    {
        health -= damage;
        // otherSoundBoxFanAudioSource.PlayOneShot(injuryBoxFanAudio);


        if (health <= 0 && clockBossObject.bossIsDead == false)
        {

            Die();
        }
        else
        {
          //  StartCoroutine(TurnSpriteRed());
          
        }
        
    }
    
    public IEnumerator TurnSpriteRed()
    {
        clockSprite.color = Color.red;
        //Time.timeScale = 0.8f;
       // Time.timeScale = timeSlowDown;
        isRed = true;
        //soundSource.pitch = Random.Range(0.80f, 1.20f);

        //soundSource.PlayOneShot(injuryBoxFanAudio, 0.5f);
        //StartCoroutine(screenEffects.ShakeJolt());
        //angryFromHit = true;
        yield return new WaitForEndOfFrame();
        //Time.timeScale = 1f;
        isRed = false;
        if (clockSprite != null)
        {
            clockSprite.color = new Color(1f, 1f, 1f, 1f);
        }
        


    }
    

    public void Die()
    {
        clockBossObject.bossIsDead = true;
        // playerInventory.coinsBeforeMultiplier = playerInventory.coinsBeforeMultiplier + wavesSaved + 1;
        Instantiate(deathAnimation,this.transform.position,this.transform.rotation);

        // Destroy(this.gameObject, 0.1f); //timer is here so that when turnspritered() is called, the timescale doesn't get stuck on 0.5f
        enemyMode = false;
       this.clockSprite.enabled = false;
        this.GetComponentInChildren<SpriteRenderer>().enabled = false;
    }




}
