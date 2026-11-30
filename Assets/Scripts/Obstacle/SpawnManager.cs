using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private List<ObjectPooler> objectPoolers;
    [SerializeField] private float spawnAhead = 5f;
    [SerializeField] private float defaultSpawnInterval = 1f;

    private Transform playerTransform;
    private float spawnInterval;
    private float defaultY;
    private List<ObjectPooler> eligiblePools;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = FindAnyObjectByType<PlayerSwipe>().transform;
        spawnInterval = 0;
        defaultY = playerTransform.position.y;
    }

    // Update is called once per frame
    void Update()
    {   
        if(spawnInterval > 0)
        {
            spawnInterval -= Time.deltaTime;
        }
        else
        {
            SpawnObstacle();    
            spawnInterval = defaultSpawnInterval;        
        }
    }

    private void SpawnObstacle()
    {
        int specialLane = Random.Range(0, 3);
        int gap = Random.Range(2, 5);

        int spawned = 0;

        for(int lane = 0; lane < 3; lane++)
        {
            bool isSpecialLane = lane == specialLane;

            var eligiblePools = objectPoolers.FindAll(pool =>
                !isSpecialLane || pool.Type != PoolType.People);

            if (eligiblePools.Count == 0) continue;

            float x = (lane - 1) * 1.5f;
            float z = playerTransform.position.z + spawnAhead + spawned * gap;

            Vector3 spawnPosition = new Vector3(x, defaultY, z);
            ObjectPooler selectedPool =
                eligiblePools[Random.Range(0, eligiblePools.Count)];

            selectedPool.GetPool(spawnPosition);

            spawned++;
        }         
    }
}
