using TMPro;
using UnityEngine;

public class GetRidOfTimerDuringBossWave : MonoBehaviour
{
    public EnemySpawn enemySpawn;
    public SpriteRenderer clock;
    public TMP_Text Timer;
    public TMP_Text Timer2;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (enemySpawn.wave[enemySpawn.waveNumber].bossWave == true)
        {
            clock.gameObject.SetActive(false);
            Timer.enabled = false;
            Timer2.enabled = false;
        }
        else
        {
            clock.gameObject.SetActive(true);
            Timer.enabled = true;
            Timer2.enabled = true;
        }
    }
}
