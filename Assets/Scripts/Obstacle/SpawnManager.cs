using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private List<ObjectPooler> objectPoolers;
    [SerializeField] private float spawnAhead = 5f;
    [SerializeField] private float defaultSpawnInterval = 2f;

    private Transform playerTransform;
    private float spawnInterval;
    private float defaultY;
    private List<ObjectPooler> eligiblePools;
    private float coinSpacing = 0.7f;
    private float arcHeight = 2f;
    private GameManager gameManager;

    void Start()
    {
        playerTransform = FindAnyObjectByType<PlayerSwipe>().transform;
        spawnInterval = 0;
        defaultY = playerTransform.position.y;
        gameManager = FindAnyObjectByType<GameManager>();
    }

    void Update()
    {   
        if(spawnInterval > 0)
        {
            spawnInterval -= Time.deltaTime;
        }
        else
        {
            SpawnObstacle();    
            spawnInterval = defaultSpawnInterval * gameManager.InitialSpeed / gameManager.CurrentSpeed;        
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

            eligiblePools = objectPoolers.FindAll(pool =>
                !isSpecialLane || pool.Type != PoolType.People);

            if (eligiblePools.Count == 0) continue;

            float x = (lane - 1) * 1.5f;
            float z = playerTransform.position.z + spawnAhead + spawned * gap;

            Vector3 spawnPosition = new Vector3(x, defaultY, z);
            ObjectPooler selectedPool =
                eligiblePools[Random.Range(0, eligiblePools.Count)];

            if(selectedPool.Type == PoolType.Coin)
            {
                SpawnCoinGroup(spawnPosition, selectedPool);
            } else
            {
                selectedPool.GetPool(spawnPosition);
            }

            spawned++;
        }         
    }

    private void SpawnCoinGroup(Vector3 center, ObjectPooler pooler)
    {
        int count = Random.value < 0.5f ? 3 : 5;
        int coinGroupType = Random.Range(0, 3);
        int middle = count / 2;

        Vector3 spawnPosition;

        for(int i = 0; i < count; i++)
        {
            float t = (float)(i - middle) / middle;
            float height = arcHeight * (1f - t * t);

            if(coinGroupType == 1)
            {
                spawnPosition = center + Vector3.forward * ((i - middle) * coinSpacing);
            } else if (coinGroupType == 2)
            {
                spawnPosition = center + Vector3.up * (i * coinSpacing);
            } else
            {
                spawnPosition = center
                    + Vector3.forward * ((i - middle) * coinSpacing)
                    + Vector3.up * height;
            }

            pooler.GetPool(spawnPosition);
        }
    }
}
