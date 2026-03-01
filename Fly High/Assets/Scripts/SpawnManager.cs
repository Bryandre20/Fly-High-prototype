using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private List<BoosterSpawnConfig> boosterConfigs;
    [SerializeField] private float spawnRangeX = 850f;
    [SerializeField] private float spawnPosZ = 1200f;
    [SerializeField] private float spawnPlayerOffset = 65f;

    private float[] spawnTimers;
    private PlayerController playerControllerScript;

    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();

        spawnTimers = new float[boosterConfigs.Count];
        for (int i = 0; i < boosterConfigs.Count; i++)
        {
            spawnTimers[i] = boosterConfigs[i].spawnInterval;
        }
    }

    void Update()
    {
        for (int i = 0; i < boosterConfigs.Count; i++)
        {
            spawnTimers[i] -= Time.deltaTime;
            if (spawnTimers[i] <= 0f /* && !playerControllerScript.gameOver */)
            {
                SpawnBooster(boosterConfigs[i]);
                spawnTimers[i] = boosterConfigs[i].spawnInterval;
            }
        }
    }

    void SpawnBooster(BoosterSpawnConfig config)
    {
        float playerYPos = GameObject.Find("Player").transform.position.y;
        float spawnPosY = playerYPos - spawnPlayerOffset;
        Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), spawnPosY, spawnPosZ);
        Instantiate(config.boosterPrefab, spawnPos, config.boosterPrefab.transform.rotation);
    }

    [System.Serializable]
    public class BoosterSpawnConfig
    {
        public GameObject boosterPrefab;
        public float spawnInterval;
    }
}