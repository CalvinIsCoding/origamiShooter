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
    public GameObject why;
    public GameObject fanBoss;
    public GameObject waveSetObject;
    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            fillWave(1, false, 1, createGameObjectWithWave(waveSetObject,i));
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
       
        if (wave != null) 
        {
            wave.enemy[0] = why;
            wave.enemyTypeSpawnChances[0] = 100;
            wave.spawnEventChances[0] = 0;
            wave.spawnEventChances[1] = 0;
            wave.spawnEventChances[2] = 0;
            wave.spawnEventChances[3] = 0;
            wave.spawnEventChances[4] = 100;
            wave.spawnRate = spawnRate;

            if (addBoss)
            {
                wave.enemyGroups[0] = fanBoss;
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
