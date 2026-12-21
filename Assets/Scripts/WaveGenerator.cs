using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assemblies;

public class WaveGenerator : MonoBehaviour
{
    public List<Wave> randomWaves = new List<Wave>();
    public GameObject waveSet;
    public List<float> totalDifficulty = new List<float>();
    public float enemyDifficulty;
    public float timeDifficulty;
    public EnemySpawn enemySpawn;
    public int waveNumber;
    public float baseTime = 2f;
    public float currentWaveTime;
    public float baseWaveValue;
    public Wave defaultWave;
    public GameObject[] enemies = new GameObject[5];
    public GameObject fanBoss;
    public List<GameObject> bosses = new List<GameObject>();
    public GameObject waveSetObject;
    public bool spawnBoss;
    void Start()
    {
        spawnBoss = false;
        for (int i = 0; i < 10; i++)
        {
            if(i%3  == 2)
            {
                spawnBoss = true;
            }
            else
            {
                spawnBoss = false;
            }
            fillWave(1, spawnBoss, 1.5f / (i + 1f), createGameObjectWithWave(waveSetObject, i));

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public GameObject createGameObjectWithWave(GameObject placeToPutWave, int waveNumber)
    {
        GameObject waveContainer = new GameObject("Epilogue Wave " + waveNumber);
        waveContainer.AddComponent<Wave>();
        
        if (placeToPutWave != null)
        {
            waveContainer.transform.parent = placeToPutWave.transform;
        }
        return waveContainer;
    }
    public float calcTimeDifficulty(float startTime, float currentTime)
    {
        float difficulty = Mathf.Pow(startTime, (startTime - currentTime) / startTime);
        return difficulty;
    }
   
    public float calcProjectedTotalDifficulty(float waveNumber, float baseWaveValue)
    {
        float difficulty = (waveNumber % 10) * (Mathf.Pow(3, waveNumber / 25) + baseWaveValue);
        return difficulty;

    }
    public Wave fillWave(float enemyDifficulty, bool addBoss, float spawnRate, GameObject waveContainer)
    {
        //Wave wave = new Wave();
        Wave wave = waveContainer.GetComponent<Wave>();
        int chanceLeft = 100;
        int chance = 0;
       
        if (wave != null) 
        {
            for(int i = 0; i < enemies.Length; i++)
            {
                chance = Random.Range(1, 200 / enemies.Length);
                Debug.Log("chance" + chance);
                Debug.Log("chanceLeft" + chanceLeft);
                wave.enemy[i] = enemies[Random.Range(0,enemies.Length)];
                
                if(chanceLeft >= chance)
                {
                    wave.enemyTypeSpawnChances[i] = chance;
                    chanceLeft = chanceLeft - chance;
                }
                else
                {
                    wave.enemyTypeSpawnChances[i] = chanceLeft;
                    chanceLeft = 0;
                   // break;
                }
                
               
            }
            
            wave.spawnEventChances[0] = 0;
            wave.spawnEventChances[1] = 0;
            wave.spawnEventChances[2] = 0;
            wave.spawnEventChances[3] = 0;
            wave.spawnEventChances[4] = 100;
            wave.spawnRate = spawnRate;

            if (addBoss)
            {
                wave.enemyGroups.Add(bosses[Random.Range(0, bosses.Count)]);
                wave.enemyGroupSpawnLocation.Add(new Vector2 (0, 0));
                wave.enemyGroupSpawnTiming.Add(Random.Range(0.5f, 2.5f)); 

            }
            return wave;
        }
        else
        {
            return null;
        }
        

    }
    
    public void addWavesToWaveSet(GameObject waveContainer, GameObject waveSetContainer)
    {
        
    }


}
